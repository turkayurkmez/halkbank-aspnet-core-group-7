using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerce.Tests.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Tests.IntegrationTests;

public class ShopEndpointTests : IntegrationTestBase
{
    [Fact]
    public async Task Info_ReturnsShopSettingsFromConfiguration()
    {
        var response = await Client.GetAsync("/api/shop/info");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("currency").GetString().Should().Be("TRY");
        body.GetProperty("maxOrderItems").GetInt32().Should().Be(50);
    }

    [Fact]
    public async Task Hata_ReturnsProblemDetailsWithoutExceptionDetail()
    {
        var response = await Client.GetAsync("/api/shop/hata");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem!.Title.Should().Be("Beklenmeyen hata meydana geldi");
        problem.Instance.Should().Be("/api/shop/hata");
        problem.Extensions.Should().ContainKey("traceId");
        //Development dışında exception mesajı dışarı sızmamalı.
        problem.Detail.Should().BeNull();
    }
}
