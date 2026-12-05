using SortReviewApi.Dtos;

namespace SortReviewApi.Services;

public interface IFallbackLogImporter
{
    Task<ImportResultDto> ImportAsync(CancellationToken cancellationToken = default);
}
