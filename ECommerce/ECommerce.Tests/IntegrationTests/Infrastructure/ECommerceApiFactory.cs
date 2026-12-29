using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace ECommerce.Tests.IntegrationTests.Infrastructure;

/// <summary>
/// API'yi bellekte ayağa kaldırır: SQLite yerine EF Core InMemory kullanılır, Seq ve dosya log'u kapalıdır.
/// </summary>
public class ECommerceApiFactory : WebApplicationFactory<Program>
{
    //Lambda'nın DIŞINDA üretilmeli. Aksi halde her istek boş bir veritabanı görür.
    private readonly string _databaseName = $"ecommerce-tests-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        //Development olmadığı için DbSeeder (ve InMemory'de çalışmayan MigrateAsync) devreye girmez.
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            //İkisi birden kaldırılmazsa EF Core "iki farklı provider" hatası verir.
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();

            services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(_databaseName));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        //Program.cs'deki Serilog yapılandırmasının yerine hiçbir yere yazmayan bir logger koyulur.
        builder.UseSerilog((_, logger) => logger.MinimumLevel.Fatal(), preserveStaticLogger: true);

        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        Seed(scope.ServiceProvider.GetRequiredService<AppDbContext>());

        return host;
    }

    private static void Seed(AppDbContext db)
    {
        db.Categories.AddRange(
            new Category { Id = TestData.ToyCategoryId, Name = "Oyuncak" },
            new Category { Id = TestData.ComputerCategoryId, Name = "Bilgisayar" },
            new Category { Id = TestData.EmptyCategoryId, Name = "Kitap" });

        db.Products.AddRange(
            new Product { Id = TestData.ToyProductId, Name = "mBot araba", Sku = "OYN-001", Price = 5000, Stock = 50, CategoryId = TestData.ToyCategoryId },
            new Product { Id = TestData.ComputerProductId, Name = "dell xps", Sku = "BIL-001", Price = 150000, Stock = 50, CategoryId = TestData.ComputerCategoryId });

        db.SaveChanges();
    }
}
