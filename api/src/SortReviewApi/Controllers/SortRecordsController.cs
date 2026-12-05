using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SortReviewApi.Data;
using SortReviewApi.Dtos;
using SortReviewApi.Services;
using System.Globalization;

namespace SortReviewApi.Controllers;

/// <summary>
/// The review queue for logs/fallback_log.csv: every time the local model
/// wasn't confident enough and the Claude fallback had to answer, a row
/// lands here. A human reviews it, corrects the category if the fallback
/// got it wrong, and the exported, reviewed set becomes the next batch of
/// labeled training data (see README.md's "Retraining" section).
/// </summary>
[ApiController]
[Route("api/sort-records")]
public class SortRecordsController(SortReviewDbContext db, IFallbackLogImporter importer) : ControllerBase
{
    private const int MaxPageSize = 100;

    [HttpGet]
    public async Task<ActionResult<PagedResult<SortRecordDto>>> GetAll(
        [FromQuery] bool? reviewed,
        [FromQuery] bool? isNewCategory,
        [FromQuery] string? bin,
        [FromQuery] string? category,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = db.SortRecords.AsNoTracking().AsQueryable();

        if (reviewed is not null) query = query.Where(r => r.Reviewed == reviewed);
        if (isNewCategory is not null) query = query.Where(r => r.IsNewCategory == isNewCategory);
        if (!string.IsNullOrWhiteSpace(bin)) query = query.Where(r => r.Bin == bin);
        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(r => r.PredictedCategory == category || r.CorrectedCategory == category);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(r => r.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => SortRecordDto.FromEntity(r))
            .ToListAsync(cancellationToken);

        return Ok(new PagedResult<SortRecordDto>(items, page, pageSize, totalCount));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SortRecordDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var record = await db.SortRecords.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (record is null)
        {
            return Problem($"No sort record with id {id}.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(SortRecordDto.FromEntity(record));
    }

    [HttpPost("import")]
    public async Task<ActionResult<ImportResultDto>> Import(CancellationToken cancellationToken)
    {
        var result = await importer.ImportAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id:int}/review")]
    public async Task<ActionResult<SortRecordDto>> Review(
        int id, [FromBody] ReviewSortRecordRequest request, CancellationToken cancellationToken)
    {
        var record = await db.SortRecords.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (record is null)
        {
            return Problem($"No sort record with id {id}.", statusCode: StatusCodes.Status404NotFound);
        }

        record.CorrectedCategory = request.CorrectedCategory;
        record.ReviewedBy = request.ReviewedBy;
        record.Reviewed = true;
        record.ReviewedAtUtc = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return Ok(SortRecordDto.FromEntity(record));
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] bool reviewedOnly = true, CancellationToken cancellationToken = default)
    {
        var query = db.SortRecords.AsNoTracking().AsQueryable();
        if (reviewedOnly) query = query.Where(r => r.Reviewed);

        var records = await query.OrderBy(r => r.Timestamp).ToListAsync(cancellationToken);

        using var memoryStream = new MemoryStream();
        await using (var writer = new StreamWriter(memoryStream, leaveOpen: true))
        await using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)))
        {
            csv.WriteField("image_id");
            csv.WriteField("predicted_category");
            csv.WriteField("corrected_category");
            csv.WriteField("bin");
            csv.WriteField("confidence");
            csv.WriteField("is_new_category");
            csv.WriteField("reasoning");
            csv.WriteField("reviewed_at");
            await csv.NextRecordAsync();

            foreach (var r in records)
            {
                csv.WriteField(r.ImageId);
                csv.WriteField(r.PredictedCategory);
                csv.WriteField(r.CorrectedCategory ?? r.PredictedCategory);
                csv.WriteField(r.Bin);
                csv.WriteField(r.Confidence);
                csv.WriteField(r.IsNewCategory);
                csv.WriteField(r.Reasoning ?? "");
                csv.WriteField(r.ReviewedAtUtc?.ToString("O") ?? "");
                await csv.NextRecordAsync();
            }
        }

        return File(memoryStream.ToArray(), "text/csv", "sort_records_export.csv");
    }
}
