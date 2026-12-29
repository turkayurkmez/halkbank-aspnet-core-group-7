using System;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using Mapster;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands.CreateProductCommand;

public class CreateProductCommandHandler(IUnitOfWork uow) : IRequestHandler<CreateProductRequest, ProductCommandResponse>
{
    // Bu fonksiyonu Mediator pattern'ini kullanmadan ve MediatR paketini eklemeden önce yazmıştık:

    // public async Task<ProductCommandResponse> Handle(CreateProductRequest request)
    // {
    //     var product = request.Adapt<Product>();
    //     await uow.ProductRepository.AddAsync(product);
    //     await uow.SaveChangesAsync();

    //     return product.Adapt<ProductCommandResponse>();
    // }

    public async Task<ProductCommandResponse> Handle(CreateProductRequest request, CancellationToken cancellationToken)
    {

        if (uow.CategoryRepository.GetById(request.CategoryId) is null)
        {
            throw new EntityNotFoundException($"id'si {request.CategoryId} olan kategori bulunamadı");
        }

        var product = request.Adapt<Product>();
        await uow.ProductRepository.AddAsync(product);
        await uow.SaveChangesAsync();

        return product.Adapt<ProductCommandResponse>();
    }
}
