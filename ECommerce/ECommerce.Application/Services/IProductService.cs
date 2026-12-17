using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

public interface IProductService
{
    Task<List<Product>> GetProductsAsync();
}
