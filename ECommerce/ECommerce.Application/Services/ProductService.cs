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
    public async Task<Product> CreateAsync(Product product)
    {
        await repository.AddAsync(product);
        return product;
    }

    public async Task<Product?> GetProductAsync(int id)
    {
       return await repository.GetById(id);
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        
        return (await repository.ListProductsAsync()).ToList();
    }

    public async Task<IReadOnlyList<Product>> GetProductsWihCategoryAsync(int categoryId)
    {
        return await repository.GetProductsByCategoryAsync(categoryId);
    }
}
