using System;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Contracts;

public interface IRepository<T> where T: class, new()
{
    Task<IReadOnlyList<T>> ListProductsAsync();
    Task<T?> GetById();
    Task AddAsync(T entity);

    void Update(T entity);
    void Delete(T entity);
}
