using System;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using Mapster;

namespace ECommerce.Application.Features.Products.Commands.CreateProductCommand;

public class CreateProductCommandHandler(IUnitOfWork uow)
{
    public async Task<ProductCommandResponse> Handle(CreateProductRequest request)
    {
        var product = request.Adapt<Product>();
        await uow.ProductRepository.AddAsync(product);
        await uow.SaveChangesAsync();

        return product.Adapt<ProductCommandResponse>();
    }
}
