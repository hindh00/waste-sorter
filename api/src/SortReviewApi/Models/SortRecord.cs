namespace SortReviewApi.Models;

/// <summary>
/// One row of waste_sorter/fallback_logger.py's logs/fallback_log.csv, plus the
/// review fields this API adds on top. The Python app only ever appends to that
/// CSV; this table is where a human actually closes the loop on each row.
/// </summary>
public class SortRecord
{
    public int Id { get; set; }

    public DateTimeOffset Timestamp { get; set; }
    public required string ImageId { get; set; }
    public required string PredictedCategory { get; set; }
    public double Confidence { get; set; }
    public required string Bin { get; set; }
    public required string Source { get; set; }
    public bool IsNewCategory { get; set; }
    public string? Reasoning { get; set; }

    public bool Reviewed { get; set; }
    public string? CorrectedCategory { get; set; }
    public DateTimeOffset? ReviewedAtUtc { get; set; }
    public string? ReviewedBy { get; set; }
}
