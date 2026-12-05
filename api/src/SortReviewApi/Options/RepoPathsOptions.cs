namespace SortReviewApi.Options;

/// <summary>
/// Paths into the Python project this API sits beside, resolved relative to
/// this project's content root (api/src/SortReviewApi). Kept as config, not
/// constants, so a differently-laid-out checkout can override them in
/// appsettings.Development.json or an environment variable without a
/// code change.
/// </summary>
public class RepoPathsOptions
{
    public required string RulesYamlPath { get; set; }
    public required string FallbackLogCsvPath { get; set; }
}
