using System;
using System.Diagnostics.Tracing;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using Mapster;

namespace ECommerce.Application.Services;

/*
  Eğer bu sınıf Controller'a doğrudan gönderilirse o halde dependency ilişkisi
  tightly coupled (sıkı bağ) ile bağlıdır.
*/
public class ProductService(IUnitOfWork uow) : IProductService
{
    public async Task<ProductCommandResponse> CreateAsync(CreateProductRequest request)
    {

        // var product = new Product
        // {
        //      Name = request.Name,
        //      CategoryId = request.CategoryId,
        //      Price = request.Price,
        //      Sku = request.Sku,
        //      Stock = request.Stock  
        // };

        var product = request.Adapt<Product>();


        await uow.ProductRepository.AddAsync(product);
        await uow.SaveChangesAsync();
        return product.Adapt<ProductCommandResponse>();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existedProduct = await uow.ProductRepository.GetById(id);
        if (existedProduct is null)
        {
            return false;
        }
        uow.ProductRepository.Delete(existedProduct);
        await uow.SaveChangesAsync();
        return true;

    }

    public async Task<Product?> GetProductAsync(int id)
    {
        var product = await  uow.ProductRepository.GetById(id);
        if (product is null)
        {
            throw new EntityNotFoundException($"{id} id'li ürün bulunamadı");
        }
        return product;
    }

    public async Task<List<Product>> GetProductsAsync()
    {

        return (await uow.ProductRepository.ListProductsAsync()).ToList();
    }

    public async Task<IReadOnlyList<ProductDetailsResponse>> GetProductsWihCategoryAsync(int categoryId)
    {

        var products = await uow.ProductRepository.GetProductsByCategoryAsync(categoryId);
        // var response = products.Select(p=> new ProductDetailsResponse(Id: p.Id,
        //                                                                     Name: p.Name,
        //                                                                     Sku:p.Sku,
        //                                                                     Price:p.Price,
        //                                                                     Stock:p.Stock,
        //                                                                     CategoryName:p.Category?.Name ?? ""));



        /*
          Normal şartlar altında kaynak tipten hedef tipe sadece aynı isimdeki ve aynı tipteki özelliklerin değerleri
          aktarılması yeterliyse ekstra konfigürasyona gerek yoktur. Adapt yeter.

          Ama eğer özel bir yapılandırma ihtiyacı varsa o zaman yapılandırma nesnesi oluşturulur (IRegister).
        */

        var response = products.Adapt<IReadOnlyList<ProductDetailsResponse>>();
        return response;
    }

    public async Task<ProductCommandResponse?> UpdateAsync(UpdateProductRequest request)
    {
        var isExisting = await uow.ProductRepository.IsExistsAsync(request.Id);
        if (!isExisting)
        {
            return null;
        }

        //change tracking sayesinde bunu yapabiliyorsunuz:
        //  existedProduct.Name = product.Name;
        //  existedProduct.Price = product.Price;
        //  existedProduct.CategoryId = product.CategoryId;
        //  existedProduct.Sku = product.Sku;
        //  existedProduct.Stock = product.Stock;
        var product = request.Adapt<Product>();
        uow.ProductRepository.Update(product);
        await uow.SaveChangesAsync();
        return product.Adapt<ProductCommandResponse>();



    }
}
