using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SortReviewApi.Tests;

/// <summary>
/// One of these per test gives that test its own temp SQLite file and its
/// own tiny rules.yaml / fallback_log.csv, so tests never touch the real
/// repo files and never see another test's data.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _tempDir = Directory.CreateTempSubdirectory("sortreviewapi-tests-").FullName;
    private readonly string _dbPath;

    public string RulesYamlPath { get; }
    public string FallbackLogCsvPath { get; }

    public CustomWebApplicationFactory()
    {
        _dbPath = Path.Combine(_tempDir, "test.db");

        RulesYamlPath = Path.Combine(_tempDir, "rules.yaml");
        File.WriteAllText(RulesYamlPath, TestFixtures.RulesYaml);

        FallbackLogCsvPath = Path.Combine(_tempDir, "fallback_log.csv");
        File.WriteAllText(FallbackLogCsvPath, TestFixtures.FallbackLogCsv);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:SortReviewDb", $"Data Source={_dbPath}");
        builder.UseSetting("RepoPaths:RulesYamlPath", RulesYamlPath);
        builder.UseSetting("RepoPaths:FallbackLogCsvPath", FallbackLogCsvPath);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            try { Directory.Delete(_tempDir, recursive: true); } catch (IOException) { /* best effort */ }
        }
    }
}
