using System;

namespace ECommerce.Application.Responses;

//Örnek bir dto
//Soru: Mapping konfigürasyonuna ne zaman ihtiyaç duyarım?
//Eğer Stok değeri 10'dan az ise Level RED, değilse GREEN olsun.
public record ProductStockLevel(int Id, string Name, string StockLevel);
