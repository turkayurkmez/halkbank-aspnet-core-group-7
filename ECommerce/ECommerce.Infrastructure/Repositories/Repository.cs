using System;
using System.Linq.Expressions;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class Repository<T>(AppDbContext db) : IRepository<T> where T : class, IEntity, new()
{

    protected AppDbContext Db { get; } = db;
    protected DbSet<T> Set =>  Db.Set<T>();
    public async Task AddAsync(T entity)
    {
        await Set.AddAsync(entity);
       // await Db.SaveChangesAsync();
    }

    public void Delete(T entity)
    {
        Set.Remove(entity);
       // Db.SaveChanges();
    }

    public async Task<T?> GetById(int id)
    {
       return await  Set.FindAsync(id);
       
    }

    public async Task<bool> IsExistsAsync(int id)
    {
        return await Set.AnyAsync(x=>x.Id == id);
    }

    public async Task<IReadOnlyList<T>> ListProductsAsync(Expression<Func<T,bool>> predicate =null)
    {
       var query = Set.AsNoTracking();
       if (predicate is not null)
       {
          query = query.Where(predicate);
       }

       return await query.ToListAsync();
    }

    public void Update(T entity)
    {
      Set.Update(entity);
     // Db.SaveChanges();
    }
}
