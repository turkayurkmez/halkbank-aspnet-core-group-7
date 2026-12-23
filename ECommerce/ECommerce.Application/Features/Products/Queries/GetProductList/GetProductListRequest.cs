using System;
using ECommerce.Application.Features.Products.Queries.GetProduct;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetProductList;

public record GetProductListRequest(int Page =1, int PageSize = 5) : IRequest<PagedResult<ProductResponse>>;

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount); 

