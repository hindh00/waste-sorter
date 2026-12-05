namespace SortReviewApi.Dtos;

public record ImportResultDto(int RowsRead, int Imported, int SkippedDuplicates);
