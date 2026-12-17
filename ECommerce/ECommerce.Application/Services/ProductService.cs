using System;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

/*
  Eğer bu sınıf Controller'a doğrudan gönderilirse o halde dependency ilişkisi
  tightly coupled (sıkı bağ) ile bağlıdır.
*/
public class ProductService(IProductRepository repository) : IProductService
{
  
    public async Task<List<Product>> GetProductsAsync()
    {
        
        return (await repository.ListProductsAsync()).ToList();
    }
}
