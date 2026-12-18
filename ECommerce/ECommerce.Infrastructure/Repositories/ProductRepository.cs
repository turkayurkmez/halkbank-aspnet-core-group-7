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

    public async Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId)
    {
       //Include: Eager Loading Pattern'idir. Yani, join ile hangi navigation property değerinin alınacağını geliştirici belirler. 
       //Alternatif; Lazy Loading: Geliştiricinin bir şey yazmasına gerek kalmadan tüm navigation property'leri join'e dahil eder. Bu da N + 1
       //problemi denen iç içe döngü problemine sebep olur. Bu nedenle tercih edilmez.
       return await db.Products.AsNoTracking().Include(p=>p.Category).Where(p=>p.CategoryId==categoryId).ToListAsync();

       

    //Lazy loading: 
    //    Category category = new Category();
    //    int value = category.Products.Count;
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
