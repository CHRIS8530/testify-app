using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Testify.Api.Tests;

public class AuditLogDateFilterTests : IClassFixture<TestifyApiFactory>
{
    private readonly TestifyApiFactory _factory;

    public AuditLogDateFilterTests(TestifyApiFactory factory)
    {
        _factory = factory;
    }

    private static async Task<int> CountAsync(TestUser user, string query)
    {
        var response = await user.Client.GetAsync($"/api/v1/admin/logs?{query}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("total").GetInt32();
    }

    // Passes before and after on purpose. It guards the filter behaviour while the dates are normalised.
    [Fact]
    public async Task StartDateInTheFuture_ExcludesEverything_AndAnEarlyOneIncludesIt()
    {
        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        await ApiTestHelpers.CreateProjectAsync(alice);

        Assert.True(await CountAsync(alice, "startDate=2000-01-01") > 0);
        Assert.Equal(0, await CountAsync(alice, "startDate=2099-01-01"));
    }

    [Fact]
    public async Task EndDateInThePast_ExcludesEverything_AndALateOneIncludesIt()
    {
        var alice = await ApiTestHelpers.CreateUserAsync(_factory);
        await ApiTestHelpers.CreateProjectAsync(alice);

        Assert.Equal(0, await CountAsync(alice, "endDate=2000-01-01"));
        Assert.True(await CountAsync(alice, "endDate=2099-01-01") > 0);
    }
}