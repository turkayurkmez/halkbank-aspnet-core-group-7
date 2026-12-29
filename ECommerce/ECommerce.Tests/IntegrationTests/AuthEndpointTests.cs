using System.Net;
using System.Net.Http.Json;
using ECommerce.Application.Features.Auth.Login;
using ECommerce.Application.Features.Auth.Register;
using ECommerce.Tests.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ECommerce.Tests.IntegrationTests;

public class AuthEndpointTests : IntegrationTestBase
{
    private static readonly DateOnly AdultBirthDate = new(1990, 1, 1);

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsJwtWithUserClaims()
    {
        var auth = await LoginAsync(TestData.AdminEmail, TestData.Password);

        var token = new JsonWebToken(auth.Token);
        token.GetClaim("email").Value.Should().Be(TestData.AdminEmail);
        token.GetClaim("role").Value.Should().Be("Admin");
        token.ValidTo.Should().BeAfter(DateTime.UtcNow);
    }

    [Theory]
    [InlineData(TestData.AdminEmail, "yanlis-sifre")]
    [InlineData("yok@local.shop", TestData.Password)]
    public async Task Login_WithWrongCredentials_ReturnsInternalServerError(string email, string password)
    {
        var response = await Client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));

        //ŞÜPHELİ: Beklenen 401. Handler ArgumentException fırlattığı için middleware 500 dönüyor.
        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Login_WithEmptyBody_ReturnsBadRequest()
    {
        var response = await Client.PostAsJsonAsync("/api/auth/login", new { });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_ReturnsCreatedAndUserCanLogin()
    {
        var auth = await RegisterAsync("yeni@local.shop", AdultBirthDate);

        new JsonWebToken(auth.Token).GetClaim("role").Value.Should().Be("Customer");
        await LoginAsync("yeni@local.shop", TestData.Password);
    }

    [Fact]
    public async Task Register_WithExistingEmail_StillReturnsCreated()
    {
        var request = new RegisterRequest(TestData.AdminEmail, TestData.Password, "Kopya", AdultBirthDate);

        var response = await Client.PostAsJsonAsync("/api/auth/register", request);

        //ŞÜPHELİ: Aynı e-posta ile ikinci kayıt engellenmiyor (beklenen 409 veya 400).
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Register_WithEmptyBody_ReturnsBadRequest()
    {
        var response = await Client.PostAsJsonAsync("/api/auth/register", new { });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
