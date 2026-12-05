using SortReviewApi.Models;

namespace SortReviewApi.Dtos;

/// <summary>What the API exposes for a SortRecord — never the EF entity itself.</summary>
public record SortRecordDto(
    int Id,
    DateTimeOffset Timestamp,
    string ImageId,
    string PredictedCategory,
    double Confidence,
    string Bin,
    string Source,
    bool IsNewCategory,
    string? Reasoning,
    bool Reviewed,
    string? CorrectedCategory,
    DateTimeOffset? ReviewedAtUtc,
    string? ReviewedBy)
{
    public static SortRecordDto FromEntity(SortRecord r) => new(
        r.Id, r.Timestamp, r.ImageId, r.PredictedCategory, r.Confidence, r.Bin, r.Source,
        r.IsNewCategory, r.Reasoning, r.Reviewed, r.CorrectedCategory, r.ReviewedAtUtc, r.ReviewedBy);
}
