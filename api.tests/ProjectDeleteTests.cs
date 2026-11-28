using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testify.Api.Data;
using Xunit;

namespace Testify.Api.Tests;

public class ProjectDeleteTests : IClassFixture<TestifyApiFactory>
{
    private readonly TestifyApiFactory _factory;

    public ProjectDeleteTests(TestifyApiFactory factory)
    {
        _factory = factory;
    }

    // A project with one case, one run and one result. With a defect, the result is Fail and a defect is raised from it.
    private async Task<(Guid ProjectId, Guid? DefectId)> NewProjectAsync(TestUser owner, bool withDefect)
    {
        var projectId = await ApiTestHelpers.CreateProjectAsync(owner);
        var (caseId, resultId) = await SeedData.AddResultAsync(_factory, projectId, withDefect ? "Fail" : "Pass");
        if (!withDefect)
            return (projectId, null);

        var created = await owner.Client.PostAsJsonAsync($"/api/v1/projects/{projectId}/defects", new { testCaseId = caseId, testRunResultId = resultId, title = "Login button does nothing", description = "", severity = "High" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var defectId = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        return (projectId, defectId);
    }

    [Fact]
    public async Task DeleteProject_ThatHasDefects_ReturnsConflict()
    {
        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var (projectId, _) = await NewProjectAsync(alice, withDefect: true);

        var response = await alice.Client.DeleteAsync($"/api/v1/projects/{projectId}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("PROJECT_HAS_DEFECTS", body.GetProperty("error").GetProperty("code").GetString());
        Assert.Contains("force=true", body.GetProperty("error").GetProperty("message").GetString());
    }

    [Fact]
    public async Task DeleteProject_ThatHasDefects_KeepsTheProject()
    {
        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var (projectId, _) = await NewProjectAsync(alice, withDefect: true);

        await alice.Client.DeleteAsync($"/api/v1/projects/{projectId}");

        var read = await alice.Client.GetAsync($"/api/v1/projects/{projectId}");
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
    }

    [Fact]
    public async Task DeleteProject_WithForce_RemovesDefectsRunsCasesAndTheProject()
    {
        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var (projectId, defectId) = await NewProjectAsync(alice, withDefect: true);

        var response = await alice.Client.DeleteAsync($"/api/v1/projects/{projectId}?force=true");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TestifyDbContext>();
        Assert.False(await db.Projects.AnyAsync(p => p.Id == projectId));
        Assert.False(await db.Defects.AnyAsync(d => d.Id == defectId));
        Assert.False(await db.TestRuns.AnyAsync(r => r.ProjectId == projectId));
        Assert.False(await db.TestCases.AnyAsync(c => c.ProjectId == projectId));
    }

    // Passes before and after on purpose. It proves a project with runs and no defects still deletes without force.
    [Fact]
    public async Task DeleteProject_WithRunsButNoDefects_StillWorks()
    {
        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var (projectId, _) = await NewProjectAsync(alice, withDefect: false);

        var response = await alice.Client.DeleteAsync($"/api/v1/projects/{projectId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    // Passes before and after on purpose. Force must never let a non-owner delete someone else's project.
    [Fact]
    public async Task DeleteProject_WithForce_ByANonOwner_ReturnsForbiddenAndKeepsTheProject()
    {
        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var bob = await ApiTestHelpers.CreateUserAsync(_factory);
        var (projectId, _) = await NewProjectAsync(alice, withDefect: true);

        var response = await bob.Client.DeleteAsync($"/api/v1/projects/{projectId}?force=true");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var read = await alice.Client.GetAsync($"/api/v1/projects/{projectId}");
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
    }

    // Passes before and after on purpose.
    [Fact]
    public async Task DeleteProject_ThatDoesNotExist_ReturnsNotFound()
    {
        var alice = await ApiTestHelpers.CreateUserAsync(_factory);

        var response = await alice.Client.DeleteAsync($"/api/v1/projects/{Guid.NewGuid()}?force=true");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}