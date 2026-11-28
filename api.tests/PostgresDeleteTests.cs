using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Testify.Api.Tests;

public class PostgresDeleteTests : IClassFixture<PostgresApiFactory>
{
    private readonly PostgresApiFactory _factory;

    public PostgresDeleteTests(PostgresApiFactory factory)
    {
        _factory = factory;
    }

    // The in-memory database does not enforce foreign keys. On PostgreSQL the result row points at the test case
    // with ON DELETE RESTRICT, so the delete used to fail with a constraint violation and an unhandled exception.
    [SkippableFact]
    public async Task OnARealPostgres_DeletingATestCaseThatIsInARun_ReturnsConflict()
    {
        Skip.IfNot(_factory.DockerAvailable, "Docker is not available on this machine. This test runs in CI.");

        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await ApiTestHelpers.CreateProjectAsync(alice);

        var created = await ApiTestHelpers.PostTestCaseAsync(alice, projectId);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var caseId = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        var run = await alice.Client.PostAsync($"/api/v1/projects/{projectId}/test-runs", null);
        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        var runId = (await run.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        var added = await alice.Client.PostAsJsonAsync($"/api/v1/projects/{projectId}/test-runs/{runId}/results", new { testCaseIds = new[] { caseId } });
        Assert.Equal(HttpStatusCode.Created, added.StatusCode);

        var response = await alice.Client.DeleteAsync($"/api/v1/projects/{projectId}/test-cases/{caseId}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // The defect points at the result with ON DELETE RESTRICT, and deleting the run cascades to its results.
    [SkippableFact]
    public async Task OnARealPostgres_DeletingATestRunThatHasADefect_ReturnsConflict()
    {
        Skip.IfNot(_factory.DockerAvailable, "Docker is not available on this machine. This test runs in CI.");

        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await ApiTestHelpers.CreateProjectAsync(alice);

        var created = await ApiTestHelpers.PostTestCaseAsync(alice, projectId);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var caseId = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        var run = await alice.Client.PostAsync($"/api/v1/projects/{projectId}/test-runs", null);
        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        var runId = (await run.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        var added = await alice.Client.PostAsJsonAsync($"/api/v1/projects/{projectId}/test-runs/{runId}/results", new { testCaseIds = new[] { caseId } });
        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        var resultId = (await added.Content.ReadFromJsonAsync<JsonElement>()).EnumerateArray().First().GetProperty("id").GetGuid();

        var marked = await alice.Client.PatchAsJsonAsync($"/api/v1/projects/{projectId}/test-runs/{runId}/results/{resultId}", new { result = "Fail", notes = "" });
        Assert.Equal(HttpStatusCode.OK, marked.StatusCode);

        var defect = await alice.Client.PostAsJsonAsync($"/api/v1/projects/{projectId}/defects", new { testCaseId = caseId, testRunResultId = resultId, title = "Login button does nothing", description = "", severity = "High" });
        Assert.Equal(HttpStatusCode.Created, defect.StatusCode);

        var response = await alice.Client.DeleteAsync($"/api/v1/projects/{projectId}/test-runs/{runId}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // A project with one case, one run and one result. With a defect, the result is Fail and a defect is raised from it.
    private static async Task<Guid> NewProjectWithRunAsync(TestUser user, bool withDefect)
    {
        var projectId = await ApiTestHelpers.CreateProjectAsync(user);

        var created = await ApiTestHelpers.PostTestCaseAsync(user, projectId);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var caseId = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        var run = await user.Client.PostAsync($"/api/v1/projects/{projectId}/test-runs", null);
        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        var runId = (await run.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        var added = await user.Client.PostAsJsonAsync($"/api/v1/projects/{projectId}/test-runs/{runId}/results", new { testCaseIds = new[] { caseId } });
        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        var resultId = (await added.Content.ReadFromJsonAsync<JsonElement>()).EnumerateArray().First().GetProperty("id").GetGuid();

        var marked = await user.Client.PatchAsJsonAsync($"/api/v1/projects/{projectId}/test-runs/{runId}/results/{resultId}", new { result = withDefect ? "Fail" : "Pass", notes = "" });
        Assert.Equal(HttpStatusCode.OK, marked.StatusCode);

        if (withDefect)
        {
            var defect = await user.Client.PostAsJsonAsync($"/api/v1/projects/{projectId}/defects", new { testCaseId = caseId, testRunResultId = resultId, title = "Login button does nothing", description = "", severity = "High" });
            Assert.Equal(HttpStatusCode.Created, defect.StatusCode);
        }

        return projectId;
    }

    // The restrict rules (result to case, defect to result) are only enforced by a real database.
    [SkippableFact]
    public async Task OnARealPostgres_DeletingAProjectThatHasDefects_ReturnsConflict()
    {
        Skip.IfNot(_factory.DockerAvailable, "Docker is not available on this machine. This test runs in CI.");

        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await NewProjectWithRunAsync(alice, withDefect: true);

        var response = await alice.Client.DeleteAsync($"/api/v1/projects/{projectId}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [SkippableFact]
    public async Task OnARealPostgres_DeletingAProjectWithForce_RemovesEverything()
    {
        Skip.IfNot(_factory.DockerAvailable, "Docker is not available on this machine. This test runs in CI.");

        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await NewProjectWithRunAsync(alice, withDefect: true);

        var response = await alice.Client.DeleteAsync($"/api/v1/projects/{projectId}?force=true");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var read = await alice.Client.GetAsync($"/api/v1/projects/{projectId}");
        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
    }

    // The result points at the case with ON DELETE RESTRICT, and deleting a project cascades to both.
    // I do not know yet whether this fails today, so a pass here is information too.
    [SkippableFact]
    public async Task OnARealPostgres_DeletingAProjectWithRunsButNoDefects_ReturnsNoContent()
    {
        Skip.IfNot(_factory.DockerAvailable, "Docker is not available on this machine. This test runs in CI.");

        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await NewProjectWithRunAsync(alice, withDefect: false);

        var response = await alice.Client.DeleteAsync($"/api/v1/projects/{projectId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    // The audit row used to point at the deleted project, which a real database rejects, and the service swallows
    // that error, so the row was silently lost. The project id and name now live in the details.
    [SkippableFact]
    public async Task OnARealPostgres_DeleteProjectAuditEntry_IsSavedWithTheProjectIdInItsDetails()
    {
        Skip.IfNot(_factory.DockerAvailable, "Docker is not available on this machine. This test runs in CI.");

        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await NewProjectWithRunAsync(alice, withDefect: true);

        var response = await alice.Client.DeleteAsync($"/api/v1/projects/{projectId}?force=true");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var logs = await alice.Client.GetAsync("/api/v1/admin/logs?action=delete_project");
        Assert.Equal(HttpStatusCode.OK, logs.StatusCode);
        var entries = (await logs.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("logs").EnumerateArray().ToList();
        var entry = Assert.Single(entries, e => (e.GetProperty("details").GetString() ?? "").Contains(projectId.ToString()));
        Assert.Equal(JsonValueKind.Null, entry.GetProperty("projectId").ValueKind);
        Assert.Contains("\"force\":true", entry.GetProperty("details").GetString());
    }
}