using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ECommerce.Application.Features.Auth.Login;
using ECommerce.Application.Features.Auth.Register;
using FluentAssertions;

namespace ECommerce.Tests.IntegrationTests.Infrastructure;

/// <summary>
/// Program.cs statik Log.Logger kullandığı için host'lar paralel ayağa kaldırılmamalı.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public class IntegrationTestCollection
{
    public const string Name = "Integration";
}

/// <summary>
/// xUnit her test için yeni bir instance oluşturur: her test temiz veritabanı ve kullanıcı listesiyle başlar.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public abstract class IntegrationTestBase : IDisposable
{
    protected ECommerceApiFactory Factory { get; } = new();
    protected HttpClient Client { get; }

    protected IntegrationTestBase() => Client = Factory.CreateClient();

    protected async Task<AuthResponse> LoginAsync(string email, string password)
    {
        var response = await Client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    protected async Task<AuthResponse> RegisterAsync(string email, DateOnly birthDate)
    {
        var request = new RegisterRequest(email, TestData.Password, "Test Kullanıcısı", birthDate);
        var response = await Client.PostAsJsonAsync("/api/auth/register", request);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    protected void UseToken(string token) =>
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
    }
}
