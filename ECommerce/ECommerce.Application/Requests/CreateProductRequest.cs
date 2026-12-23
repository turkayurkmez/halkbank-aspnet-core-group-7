using System;
using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Responses;
using MediatR;

namespace ECommerce.Application.Requests;

/*
{  
  "name": "",
  "sku": "",
  "price": 1,
  "stock": 1,
  "categoryId": 1 
}
*/
public record CreateProductRequest(string Name, string Sku, decimal Price, int Stock, int CategoryId) : IRequest<ProductCommandResponse>;

