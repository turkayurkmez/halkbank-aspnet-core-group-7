using System;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Contracts;

public interface IRepository<T> where T: class, IEntity, new()
{
    Task<IReadOnlyList<T>> ListProductsAsync();
    Task<T?> GetById(int id);
    Task AddAsync(T entity);

    void Update(T entity);
    void Delete(T entity);
}
