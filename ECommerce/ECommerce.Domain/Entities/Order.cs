using System;

namespace ECommerce.Domain.Entities;
 
public class Order : IEntity
{
     public int Id { get; set; }
     public int CustomerId { get; set; }

     public DateTime CreatedAt { get; set; }

     public Customer? Customer { get; set; }

     public ICollection<OrderItem> OrderItems { get; set; } 

     public decimal CalculateTotal()
     {
          var totalQuantity = OrderItems.Sum(p=>p.Quantity);
          var total = OrderItems.Sum(p=>p.Quantity * p.Price);
          var discount = 0.05m;


          return totalQuantity >= 10 ? total * (1-discount) : total;          
     }

    

}
