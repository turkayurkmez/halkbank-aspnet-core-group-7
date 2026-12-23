using System;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Contracts;

public interface IProductRepository : IRepository<Product>
{
   Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId);
   Task<(IReadOnlyList<Product> products, int TotalCount)> ListPagedAsync(int page, int pageSize);
   Task<IReadOnlyList<Product>> Search(string name);

   
}
