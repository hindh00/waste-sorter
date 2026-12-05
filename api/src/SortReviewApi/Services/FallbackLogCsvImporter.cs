using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SortReviewApi.Data;
using SortReviewApi.Dtos;
using SortReviewApi.Models;
using SortReviewApi.Options;
using System.Globalization;

namespace SortReviewApi.Services;

/// <summary>
/// Reads waste_sorter/fallback_logger.py's logs/fallback_log.csv and upserts
/// new rows into SortRecords. Re-running this is safe: rows already present
/// (matched on timestamp + image_id) are skipped, so the Python app can keep
/// appending to the CSV and this can be re-run any time without duplicating
/// the review queue.
/// </summary>
public class FallbackLogCsvImporter(
    SortReviewDbContext db,
    IOptions<RepoPathsOptions> options,
    IHostEnvironment env) : IFallbackLogImporter
{
    public async Task<ImportResultDto> ImportAsync(CancellationToken cancellationToken = default)
    {
        var path = Path.GetFullPath(Path.Combine(env.ContentRootPath, options.Value.FallbackLogCsvPath));
        if (!File.Exists(path))
        {
            // Nothing has triggered a fallback yet — that's a valid, empty state,
            // not an error.
            return new ImportResultDto(RowsRead: 0, Imported: 0, SkippedDuplicates: 0);
        }

        var rows = ReadRows(path);

        var existingKeys = await db.SortRecords
            .Select(r => new { r.Timestamp, r.ImageId })
            .ToListAsync(cancellationToken);
        var seen = existingKeys.Select(k => (k.Timestamp, k.ImageId)).ToHashSet();

        var imported = 0;
        var skipped = 0;
        foreach (var row in rows)
        {
            if (!seen.Add((row.Timestamp, row.ImageId)))
            {
                skipped++;
                continue;
            }

            db.SortRecords.Add(new SortRecord
            {
                Timestamp = row.Timestamp,
                ImageId = row.ImageId,
                PredictedCategory = row.PredictedCategory,
                Confidence = row.Confidence,
                Bin = row.Bin,
                Source = row.Source,
                IsNewCategory = row.IsNewCategory,
                Reasoning = row.Reasoning,
            });
            imported++;
        }

        await db.SaveChangesAsync(cancellationToken);
        return new ImportResultDto(RowsRead: rows.Count, Imported: imported, SkippedDuplicates: skipped);
    }

    private static List<FallbackLogRow> ReadRows(string path)
    {
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture));
        return csv.GetRecords<FallbackLogRow>().ToList();
    }
}
