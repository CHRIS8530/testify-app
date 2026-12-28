using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Testify.Api.Tests;

public class PostgresPaginationTests : IClassFixture<PostgresApiFactory>
{
    private readonly PostgresApiFactory _factory;

    public PostgresPaginationTests(PostgresApiFactory factory)
    {
        _factory = factory;
    }

    // The in-memory database accepts a negative offset. PostgreSQL rejects OFFSET -5, so the API crashed with a 500.
    // A bad query value is the caller's mistake, so the API should answer 400.
    [SkippableTheory]
    [InlineData("offset=-5")]
    [InlineData("limit=-1")]
    public async Task GetTestCases_WithANegativePagingValue_ReturnsBadRequest(string query)
    {
        Skip.IfNot(_factory.DockerAvailable, "Docker is not available on this machine. This test runs in CI.");

        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await ApiTestHelpers.CreateProjectAsync(alice);

        var response = await alice.Client.GetAsync($"/api/v1/projects/{projectId}/test-cases?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [SkippableFact]
    public async Task GetRunResults_WithLimitAndOffset_ReturnsSeparatePages()
    {
        Skip.IfNot(_factory.DockerAvailable, "Docker is not available on this machine. This test runs in CI.");

        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await ApiTestHelpers.CreateProjectAsync(alice);
        var testCaseIds = new[]
        {
            await CreateTestCaseAsync(alice, projectId),
            await CreateTestCaseAsync(alice, projectId),
            await CreateTestCaseAsync(alice, projectId)
        };
        var runResponse = await alice.Client.PostAsync($"/api/v1/projects/{projectId}/test-runs", null);
        Assert.Equal(HttpStatusCode.Created, runResponse.StatusCode);
        var runId = (await runResponse.Content.ReadFromJsonAsync<JsonElement>())
            .GetProperty("id")
            .GetGuid();
        var createResults = await alice.Client.PostAsJsonAsync(
            ResultsUrl(projectId, runId),
            new { testCaseIds });
        Assert.Equal(HttpStatusCode.Created, createResults.StatusCode);

        var firstResponse = await alice.Client.GetAsync(ResultsUrl(projectId, runId) + "?limit=2&offset=0");
        var secondResponse = await alice.Client.GetAsync(ResultsUrl(projectId, runId) + "?limit=2&offset=2");

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);
        var firstPage = (await firstResponse.Content.ReadFromJsonAsync<JsonElement>())
            .EnumerateArray()
            .ToList();
        var secondPage = (await secondResponse.Content.ReadFromJsonAsync<JsonElement>())
            .EnumerateArray()
            .ToList();
        Assert.Equal(2, firstPage.Count);
        Assert.Single(secondPage);
        Assert.Equal(3, firstPage.Concat(secondPage)
            .Select(result => result.GetProperty("testCaseId").GetGuid())
            .Distinct()
            .Count());
    }

    private static string ResultsUrl(Guid projectId, Guid runId) =>
        $"/api/v1/projects/{projectId}/test-runs/{runId}/results";

    private static async Task<Guid> CreateTestCaseAsync(TestUser user, Guid projectId)
    {
        var response = await ApiTestHelpers.PostTestCaseAsync(user, projectId);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("id").GetGuid();
    }
}