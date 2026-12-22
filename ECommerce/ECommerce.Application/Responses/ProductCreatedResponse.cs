using System;

namespace ECommerce.Application.Responses;

public record ProductCommandResponse(int Id, string Name, string Sku, decimal Price, int Stock, string CategoryName);

