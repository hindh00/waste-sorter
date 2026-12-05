using CsvHelper.Configuration.Attributes;

namespace SortReviewApi.Models;

/// <summary>
/// Maps 1:1 to the FIELDS list in waste_sorter/fallback_logger.py. Column
/// names use the CSV's exact snake_case headers so CsvHelper can bind them
/// without a custom ClassMap.
/// </summary>
public class FallbackLogRow
{
    [Name("timestamp")]
    public DateTimeOffset Timestamp { get; set; }

    [Name("image_id")]
    public required string ImageId { get; set; }

    [Name("predicted_category")]
    public required string PredictedCategory { get; set; }

    [Name("confidence")]
    public double Confidence { get; set; }

    [Name("bin")]
    public required string Bin { get; set; }

    [Name("source")]
    public required string Source { get; set; }

    [Name("is_new_category")]
    public bool IsNewCategory { get; set; }

    [Name("reasoning")]
    public string? Reasoning { get; set; }
}
