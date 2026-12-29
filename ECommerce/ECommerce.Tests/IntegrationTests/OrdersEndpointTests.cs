using System.Net;
using ECommerce.Tests.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace ECommerce.Tests.IntegrationTests;

public class OrdersEndpointTests : IntegrationTestBase
{
    //Tarihler bugüne göre hesaplanır; sabit tarih kullanılırsa test ileride kırılır.
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

    [Fact]
    public async Task Create_WithoutToken_ReturnsUnauthorized()
    {
        var response = await Client.PostAsync("/api/orders", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Create_WithInvalidToken_ReturnsUnauthorized()
    {
        UseToken("gecersiz.bir.token");

        var response = await Client.PostAsync("/api/orders", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Create_WhenUserIsOneDayShortOf18_ReturnsForbidden()
    {
        var auth = await RegisterAsync("genc@local.shop", Today.AddYears(-18).AddDays(1));
        UseToken(auth.Token);

        var response = await Client.PostAsync("/api/orders", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Create_WhenUserTurns18Today_ReturnsOk()
    {
        var auth = await RegisterAsync("yetiskin@local.shop", Today.AddYears(-18));
        UseToken(auth.Token);

        var response = await Client.PostAsync("/api/orders", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
