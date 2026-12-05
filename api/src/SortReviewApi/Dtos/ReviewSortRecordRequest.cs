using System.ComponentModel.DataAnnotations;

namespace SortReviewApi.Dtos;

public class ReviewSortRecordRequest
{
    [Required]
    [MinLength(1)]
    public required string CorrectedCategory { get; set; }

    [MaxLength(128)]
    public string? ReviewedBy { get; set; }
}
