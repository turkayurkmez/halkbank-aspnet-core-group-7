using System;
using ECommerce.Application.Exceptions;
using ECommerce.Domain.Contracts;
using Mapster;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetProduct;

public class GetProductByIdHandler(IUnitOfWork uow) : IRequestHandler<GetProductByIdRequest, ProductResponse>
{
    public async Task<ProductResponse> Handle(GetProductByIdRequest request, CancellationToken cancellationToken)
    {
        var product = await uow.ProductRepository.GetById(request.Id);
        if (product is null)
        {
            throw new EntityNotFoundException($"id'si {request.Id} olan ürün bulunamadı"); 
        }
        return product.Adapt<ProductResponse>();

    }
}
