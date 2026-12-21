using System;
using System.ComponentModel.DataAnnotations;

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
public record CreateProductRequest([Required(ErrorMessage ="Ürün adı zounludur")]string Name, string Sku, decimal Price, int Stock, int CategoryId);

