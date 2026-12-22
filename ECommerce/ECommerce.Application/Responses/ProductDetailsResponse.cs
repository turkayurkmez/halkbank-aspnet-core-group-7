using System;

namespace ECommerce.Application.Responses;


/*
İstediğimiz yanıt:
  {
    "id": 1,
    "name": "mBot araba",
    "sku": "OYN-001",
    "price": 5000,
    "stock": 50,
    "categoryName":"Oyuncak"
  }
*/
public record ProductDetailsResponse(int Id, string Name, string Sku, decimal Price, int Stock, string CategoryName);

  

