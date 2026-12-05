using System.Net;
using System.Net.Http.Json;
using SortReviewApi.Dtos;

namespace SortReviewApi.Tests;

public class SortRecordsControllerTests
{
    [Fact]
    public async Task Import_ThenList_ReturnsBothFixtureRows()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var importResult = await PostAsync<ImportResultDto>(client, "/api/sort-records/import");
        Assert.Equal(2, importResult.RowsRead);
        Assert.Equal(2, importResult.Imported);
        Assert.Equal(0, importResult.SkippedDuplicates);

        var page = await client.GetFromJsonAsync<PagedResult<SortRecordDto>>("/api/sort-records");
        Assert.Equal(2, page!.TotalCount);
        // Newest first.
        Assert.Equal("img2.jpg", page.Items[0].ImageId);
    }

    [Fact]
    public async Task Import_RunTwice_SkipsAlreadyImportedRows()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        await PostAsync<ImportResultDto>(client, "/api/sort-records/import");
        var second = await PostAsync<ImportResultDto>(client, "/api/sort-records/import");

        Assert.Equal(0, second.Imported);
        Assert.Equal(2, second.SkippedDuplicates);
    }

    [Fact]
    public async Task List_FilteredByIsNewCategory_ReturnsOnlyThatRow()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        await PostAsync<ImportResultDto>(client, "/api/sort-records/import");

        var page = await client.GetFromJsonAsync<PagedResult<SortRecordDto>>("/api/sort-records?isNewCategory=true");

        Assert.Equal(1, page!.TotalCount);
        Assert.Equal("mystery_item", page.Items[0].PredictedCategory);
    }

    [Fact]
    public async Task GetById_UnknownId_Returns404()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/sort-records/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Review_MissingCorrectedCategory_Returns400()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        await PostAsync<ImportResultDto>(client, "/api/sort-records/import");

        var response = await client.PostAsJsonAsync("/api/sort-records/1/review", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Review_ValidRequest_MarksRecordReviewedWithCorrection()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        await PostAsync<ImportResultDto>(client, "/api/sort-records/import");

        var response = await client.PostAsJsonAsync("/api/sort-records/1/review",
            new ReviewSortRecordRequest { CorrectedCategory = "bottle_plastic", ReviewedBy = "test-user" });

        response.EnsureSuccessStatusCode();
        var updated = await response.Content.ReadFromJsonAsync<SortRecordDto>();

        Assert.True(updated!.Reviewed);
        Assert.Equal("bottle_plastic", updated.CorrectedCategory);
        Assert.Equal("test-user", updated.ReviewedBy);
        Assert.NotNull(updated.ReviewedAtUtc);
    }

    [Fact]
    public async Task Export_DefaultsToReviewedOnly_ExcludesUnreviewedRows()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        await PostAsync<ImportResultDto>(client, "/api/sort-records/import");
        await client.PostAsJsonAsync("/api/sort-records/1/review",
            new ReviewSortRecordRequest { CorrectedCategory = "can" });

        var csv = await client.GetStringAsync("/api/sort-records/export");
        var lines = csv.Trim().Split('\n');

        Assert.Equal(2, lines.Length); // header + the one reviewed row
        Assert.Contains("img1.jpg", lines[1]);
        Assert.DoesNotContain("img2.jpg", csv);
    }

    private static async Task<T> PostAsync<T>(HttpClient client, string url)
    {
        var response = await client.PostAsync(url, content: null);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }
}
