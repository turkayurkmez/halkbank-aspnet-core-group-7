using System;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class ProductRepository(AppDbContext db) : IProductRepository
{
    public async Task AddAsync(Product entity)
    {
      await db.Products.AddAsync(entity);
      await db.SaveChangesAsync();
    }

    public void Delete(Product entity)
    {
        throw new NotImplementedException();
    }

    public async Task<Product?> GetById(int id)
    {
       return await db.Products.AsNoTracking().FirstOrDefaultAsync(p=>p.Id == id);  

       
    }

    public Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<Product>> ListProductsAsync()
    {
         return await db.Products.AsNoTracking().ToListAsync();
    }

    public Task<IReadOnlyList<Product>> Search(string name)
    {
        throw new NotImplementedException();
    }

    public void Update(Product entity)
    {
        throw new NotImplementedException();
    }
}
