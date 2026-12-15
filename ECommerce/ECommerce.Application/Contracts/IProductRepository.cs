using System;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Contracts;

public interface IProductRepository : IRepository<Product>
{
   Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId);
   Task<IReadOnlyList<Product>> Search(string name);
}
