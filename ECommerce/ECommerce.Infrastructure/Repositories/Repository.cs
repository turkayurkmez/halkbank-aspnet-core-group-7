using System;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;

namespace ECommerce.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class, IEntity, new()
{
    public Task AddAsync(T entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(T entity)
    {
        throw new NotImplementedException();
    }

    public Task<T?> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<T>> ListProductsAsync()
    {
        throw new NotImplementedException();
    }

    public void Update(T entity)
    {
        throw new NotImplementedException();
    }
}
