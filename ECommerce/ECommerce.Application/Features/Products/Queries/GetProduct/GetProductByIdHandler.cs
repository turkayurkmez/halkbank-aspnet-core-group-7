using System;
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
            throw new ArgumentException($"{request.Id} id'li ürün bulunamadı"); 
        }
        return product.Adapt<ProductResponse>();

    }
}
