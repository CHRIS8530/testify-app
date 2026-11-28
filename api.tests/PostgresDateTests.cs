using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Testify.Api.Tests;

public class PostgresDateTests : IClassFixture<PostgresApiFactory>
{
    private readonly PostgresApiFactory _factory;

    public PostgresDateTests(PostgresApiFactory factory)
    {
        _factory = factory;
    }

    // ProjectMember.CreatedAt was never set, so it was 0001-01-01 with an Unspecified kind.
    // I believe Npgsql rejects that for timestamptz. A pass here would mean the suspicion was wrong.
    [SkippableFact]
    public async Task OnARealPostgres_InvitingAMember_ReturnsCreated()
    {
        Skip.IfNot(_factory.DockerAvailable, "Docker is not available on this machine. This test runs in CI.");

        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        var bob = await ApiTestHelpers.CreateUserAsync(_factory);
        var projectId = await ApiTestHelpers.CreateProjectAsync(alice);

        var response = await alice.Client.PostAsJsonAsync($"/api/v1/projects/{projectId}/members/invite", new { email = bob.Email, role = "editor" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    // A date with no time zone binds as an Unspecified DateTime, which I believe Npgsql rejects as a timestamptz parameter.
    [SkippableTheory]
    [InlineData("startDate=2026-01-01")]
    [InlineData("endDate=2099-01-01T00:00:00Z")]
    [InlineData("startDate=2026-01-01T00:00:00&endDate=2099-01-01T00:00:00")]
    public async Task OnARealPostgres_AuditLogDateFilters_ReturnOk(string query)
    {
        Skip.IfNot(_factory.DockerAvailable, "Docker is not available on this machine. This test runs in CI.");

        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        await ApiTestHelpers.CreateProjectAsync(alice);

        var response = await alice.Client.GetAsync($"/api/v1/admin/logs?{query}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}