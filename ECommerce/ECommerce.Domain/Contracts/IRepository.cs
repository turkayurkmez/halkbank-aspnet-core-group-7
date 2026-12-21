using System;
using System.Linq.Expressions;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Contracts;

public interface IRepository<T> where T: class, IEntity, new()
{
    Task<IReadOnlyList<T>> ListProductsAsync(Expression<Func<T,bool>> predicate = null);
    Task<T?> GetById(int id);
    Task AddAsync(T entity);

    void Update(T entity);
    void Delete(T entity);

    Task<bool> IsExistsAsync(int id);
}
