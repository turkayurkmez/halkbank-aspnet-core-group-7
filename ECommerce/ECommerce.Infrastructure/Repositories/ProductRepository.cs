using System;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class ProductRepository(AppDbContext db) : Repository<Product>(db), IProductRepository
{

    public async Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        //Include: Eager Loading Pattern'idir. Yani, join ile hangi navigation property değerinin alınacağını geliştirici belirler. 
        //Alternatif; Lazy Loading: Geliştiricinin bir şey yazmasına gerek kalmadan tüm navigation property'leri join'e dahil eder. Bu da N + 1
        //problemi denen iç içe döngü problemine sebep olur. Bu nedenle tercih edilmez.
        return await Db.Products.AsNoTracking().Include(p => p.Category).Where(p => p.CategoryId == categoryId).ToListAsync();



        //Lazy loading: 
        //    Category category = new Category();
        //    int value = category.Products.Count;
    }

    public async Task<(IReadOnlyList<Product> products, int TotalCount)> ListPagedAsync(int page, int pageSize)
    {
        var total = await Set.CountAsync();

        var skip = (long)(page - 1) * pageSize;
        if (skip >= total)
        {
            return ([], total);
        }

        var items = await Set.AsNoTracking()
                             .Include(p => p.Category)
                             .OrderBy(p => p.Id)
                             .Skip((int)skip)
                             .Take(pageSize)
                             .ToListAsync();

        return (items, total);

    }

    public async Task<IReadOnlyList<Product>> Search(string name)
    {
        return await ListProductsAsync(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
    }

  
}
