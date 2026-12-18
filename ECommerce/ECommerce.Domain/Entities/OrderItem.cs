using System;

namespace ECommerce.Domain.Entities;

public class OrderItem : IEntity
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }


    public int Quantity { get; set; }
    public decimal Price { get; set; } //satın alındığı andaki fiyat!!!


  //Analiz ettik ve gerksiz bulduk: Order nesnesinden buraya koleksiyon olarak gelebilir.
     public Product? Product { get; set; }
    // public Order? Order { get; set; }
}
