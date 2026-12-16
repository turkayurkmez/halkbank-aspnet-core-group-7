using System;

namespace ECommerce.Domain.Entities;

public class Product
{
   public int Id { get; set; }
   public string Name { get; set; } = string.Empty;
   public string Sku { get; set; } = string.Empty;
   public decimal Price { get; set; }
   public int Stock { get; set; }
   public int CategoryId { get; set; }

   public Category? Category { get; set; }

   //Gerçekten Product nesnesinden OrderItems'a gitmeniz gerekir mi?
   //Product p = new Product();
   //p.OrderItems[0].CreatetAt ---> İhtiyacınız olur mu?
   public ICollection<OrderItem> OrderItems { get; set; }
}
