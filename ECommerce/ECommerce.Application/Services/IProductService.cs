using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

public interface IProductService
{
    Task<List<Product>> GetProductsAsync();
    Task<Product> CreateAsync(CreateProductRequest request);
    Task<Product> GetProductAsync(int id);

    Task<IReadOnlyList<ProductDetailsResponse>> GetProductsWihCategoryAsync(int categoryId);

    Task<Product> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
}
