using System;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data;

/// <summary>
/// Uygulama her çalıştığında db'yi kontrol eder ve yoksa oluşturur. Ayrıca tabloları bazı örnek veriler ekler
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Categories.AnyAsync())
        {
            var toys = new Category { Name = "Oyuncak" };
            var computers = new Category { Name = "Bilgisayar" };
            var books = new Category { Name = "Kitap" };

            db.Categories.AddRange(toys, computers, books);
            await db.SaveChangesAsync();

            db.Products.AddRange(
                new Product { Name = "mBot araba", CategoryId = toys.Id, Price = 5000, Sku = "OYN-001", Stock = 50 },
                new Product { Name = "dell xps", CategoryId = computers.Id, Price = 150000, Sku = "BIL-001", Stock = 50 },
                new Product { Name = "ASP.NET Core", CategoryId = books.Id, Price = 750, Sku = "KTP-001", Stock = 50 }
            );

            db.Customers.AddRange(
          new Customer { FullName = "Özlem Yıldız", Email = "ozlem@sample.com" },
          new Customer { FullName = "Yakup Tatlı", Email = "yakup@sample.com" },
          new Customer { FullName = "Nisa Aydın", Email = "nisa@sample.com" }
       );
        }





        await db.SaveChangesAsync();

    }
}
