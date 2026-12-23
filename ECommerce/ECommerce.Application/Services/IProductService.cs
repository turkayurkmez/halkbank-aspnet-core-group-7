using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

//Şu an kullanılan paradigma formülü:
//Her yeni feature = bu interface'e bir fonksiyon....
//Yeni paradigma:

//Her yeni feature = yeni bir sınıf kombinasyonu.
             //Vertical Slice   
public interface IProductService
{
    Task<List<Product>> GetProductsAsync();
    Task<ProductCommandResponse> CreateAsync(CreateProductRequest request);
    Task<Product> GetProductAsync(int id);
    Task<IReadOnlyList<ProductDetailsResponse>> GetProductsWihCategoryAsync(int categoryId);
    Task<ProductCommandResponse> UpdateAsync(UpdateProductRequest request);
    Task<bool> DeleteAsync(int id);

}
