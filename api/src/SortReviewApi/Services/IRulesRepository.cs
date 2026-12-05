using SortReviewApi.Models;

namespace SortReviewApi.Services;

public interface IRulesRepository
{
    RulesFile GetRules();
}
