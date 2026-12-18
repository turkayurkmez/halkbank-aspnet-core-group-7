using System;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class Product : IEntity
{
   public int Id { get; set; }
   [Required(ErrorMessage ="Ürün adı boş olamaz")]
   public string Name { get; set; } = string.Empty;
   public string Sku { get; set; } = string.Empty;
   [Required(ErrorMessage = "Fiyat boş olamaz")]
   public decimal Price { get; set; }
   public int Stock { get; set; }
   public int CategoryId { get; set; }

   public Category? Category { get; set; }

   //ANALİZ: Gerçekten Product nesnesinden OrderItems'a gitmeniz gerekir mi?
   //Product p = new Product();
   //p.OrderItems.Foreach(i=>{.....});
   //GEREKSİZ BULDUK:
   //public ICollection<OrderItem> OrderItems { get; set; } = [];
}
