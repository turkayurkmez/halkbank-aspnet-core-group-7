using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerce.Tests.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace ECommerce.Tests.IntegrationTests;

public class PingEndpointTests : IntegrationTestBase
{
    [Fact]
    public async Task Ping_ReturnsOkWithMessage()
    {
        var response = await Client.GetAsync("/ping");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("message").GetString().Should().StartWith("Uygulama çalışıyor");
    }
}
