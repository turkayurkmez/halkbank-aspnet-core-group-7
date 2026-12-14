using System;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

public class ProductService
{
    private List<Product> products = [
        new Product{ Id=1, Name="Ürün A", Price=100, Sku="TST-001", CategoryId=1, Stock=20 },
        new Product{ Id=2, Name="Ürün B", Price=100, Sku="TST-002", CategoryId=8, Stock=20 },
        new Product{ Id=3, Name="Ürün C", Price=100, Sku="TST-003", CategoryId=9, Stock=20 }

    ];
    public List<Product> GetProducts()
    {
          return products;
    }
}
