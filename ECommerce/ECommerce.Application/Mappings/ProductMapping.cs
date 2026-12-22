using System;
using ECommerce.Application.Responses;
using ECommerce.Domain.Entities;
using Mapster;

namespace ECommerce.Application.Mappings;

public class ProductMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
       config.NewConfig<Product, ProductStockLevel>()
             .Map(dest=> dest.StockLevel, src=>src.Stock > 15 ? "GREEN" : "RED");
    }
}
