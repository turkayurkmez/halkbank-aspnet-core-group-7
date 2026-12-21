using System;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;

namespace ECommerce.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext db) : IUnitOfWork, IDisposable
{

    //Repository'ler lazy initialization ile oluşsun. Kullanılmayanın maliyeti olmasın.

    private IProductRepository productRepository;
    private Repository<Category> categoryRepository;
    private Repository<Customer> customerRepository;
    public IProductRepository ProductRepository => productRepository ??= new ProductRepository(db);
    public IRepository<Category> CategoryRepository => categoryRepository ??= new Repository<Category>(db);
    public IRepository<Customer> CustomerRepository => customerRepository ??= new Repository<Customer>(db);

    public void Dispose()
    {
        db.Dispose();
    }

    public async Task<int> SaveChangesAsync()
    {
       return await db.SaveChangesAsync();
    }
}
