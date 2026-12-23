using System;
using System.Security.Cryptography.X509Certificates;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetProduct;

public record GetProductByIdRequest(int Id): IRequest<ProductResponse>;

public record ProductResponse(int Id, string Name, string Sku, decimal Price, int Stock, int CategoryId);

