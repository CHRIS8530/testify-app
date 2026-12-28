using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Testify.Api.Tests;

public class TestRunResultPagingTests : IClassFixture<TestifyApiFactory>
{
    private readonly TestifyApiFactory _factory;

    public TestRunResultPagingTests(TestifyApiFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("offset=-5")]
    [InlineData("limit=-1")]
    [InlineData("limit=0")]
    [InlineData("limit=201")]
    public async Task GetResults_WithAnInvalidPagingValue_ReturnsBadRequest(string query)
    {
        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await ApiTestHelpers.CreateProjectAsync(alice);
        var runId = await CreateRunAsync(alice, projectId);

        var response = await alice.Client.GetAsync(ResultsUrl(projectId, runId) + $"?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetResults_WithTheMaximumLimit_ReturnsOk()
    {
        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await ApiTestHelpers.CreateProjectAsync(alice);
        var runId = await CreateRunAsync(alice, projectId);

        var response = await alice.Client.GetAsync(ResultsUrl(projectId, runId) + "?limit=200&offset=0");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetResults_ReturnsRequestedPagesWithoutMissingOrRepeatingResults()
    {
        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await ApiTestHelpers.CreateProjectAsync(alice);
        var testCaseIds = new[]
        {
            await CreateTestCaseAsync(alice, projectId),
            await CreateTestCaseAsync(alice, projectId),
            await CreateTestCaseAsync(alice, projectId)
        };
        var runId = await CreateRunAsync(alice, projectId);
        var created = await alice.Client.PostAsJsonAsync(
            ResultsUrl(projectId, runId),
            new { testCaseIds });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var firstResponse = await alice.Client.GetAsync(ResultsUrl(projectId, runId) + "?limit=2&offset=0");
        var secondResponse = await alice.Client.GetAsync(ResultsUrl(projectId, runId) + "?limit=2&offset=2");

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);
        var firstPage = (await firstResponse.Content.ReadFromJsonAsync<JsonElement>()).EnumerateArray().ToList();
        var secondPage = (await secondResponse.Content.ReadFromJsonAsync<JsonElement>()).EnumerateArray().ToList();
        Assert.Equal(2, firstPage.Count);
        Assert.Single(secondPage);
        var allResultIds = firstPage.Concat(secondPage)
            .Select(result => result.GetProperty("id").GetGuid())
            .ToList();
        Assert.Equal(3, allResultIds.Distinct().Count());
        Assert.Equal(3, allResultIds.Count);
        Assert.Equal(testCaseIds.Order().ToArray(),
            firstPage.Concat(secondPage)
                .Select(result => result.GetProperty("testCaseId").GetGuid())
                .Order()
                .ToArray());
    }

    private static string ResultsUrl(Guid projectId, Guid runId) =>
        $"/api/v1/projects/{projectId}/test-runs/{runId}/results";

    private static async Task<Guid> CreateRunAsync(TestUser user, Guid projectId)
    {
        var response = await user.Client.PostAsync($"/api/v1/projects/{projectId}/test-runs", null);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("id").GetGuid();
    }

    private static async Task<Guid> CreateTestCaseAsync(TestUser user, Guid projectId)
    {
        var response = await ApiTestHelpers.PostTestCaseAsync(user, projectId);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("id").GetGuid();
    }
}
