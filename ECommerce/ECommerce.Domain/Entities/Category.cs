using System;

namespace ECommerce.Domain.Entities;

public class Category : IEntity
{
   public int Id { get; set; }
   public string Name { get; set; } = string.Empty;

   //1 Kategorinin çok ürünü var.
   //Navigation Property
   public ICollection<Product> Products { get; set; }
}
