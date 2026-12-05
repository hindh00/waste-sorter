using System.Net;
using System.Net.Http.Json;
using SortReviewApi.Dtos;

namespace SortReviewApi.Tests;

public class RulesControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsRulesFromYaml()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var rules = await client.GetFromJsonAsync<List<RuleDto>>("/api/rules");

        Assert.NotNull(rules);
        Assert.Contains(rules!, r => r.Category == "can" && r.Bin == "Blue Bin (Recycling)");
    }

    [Fact]
    public async Task GetByCategory_UnknownCategory_Returns404()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/rules/not_a_real_category");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetByCategory_KnownCategory_ReturnsItsSteps()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var rule = await client.GetFromJsonAsync<RuleDto>("/api/rules/can");

        Assert.NotNull(rule);
        Assert.Equal("Blue Bin (Recycling)", rule!.Bin);
        Assert.Single(rule.Steps);
    }

    [Fact]
    public async Task GetConfidenceThreshold_ReturnsValueFromYaml()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var threshold = await client.GetFromJsonAsync<double>("/api/rules/confidence-threshold");

        Assert.Equal(0.65, threshold);
    }
}
