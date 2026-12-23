using System;
using ECommerce.Application.Features.Products.Queries.GetProduct;
using ECommerce.Domain.Contracts;
using Mapster;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetProductList;

public class GetProductListQueryHandler(IUnitOfWork uow) : IRequestHandler<GetProductListRequest, PagedResult<ProductResponse>>
{
    public const int MaxPageSize = 100;
    public async Task<PagedResult<ProductResponse>> Handle(GetProductListRequest request, CancellationToken cancellationToken)
    {
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize,1, MaxPageSize);

        var (products, totalCount) = await uow.ProductRepository.ListPagedAsync(page, pageSize);

        return new PagedResult<ProductResponse>(products.Adapt<List<ProductResponse>>(),page,pageSize,totalCount);


    }
}
