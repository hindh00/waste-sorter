namespace SortReviewApi.Dtos;

public record RuleDto(string Category, string Bin, IReadOnlyList<string> Steps);
