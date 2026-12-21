using System;

namespace ECommerce.Domain.Entities;

public interface IEntity
{
   //Bu interface'in tek mamacı, sınıfları işaretlemektir. Böylece generic kısıtlaması olarak kullanılacak.
    int Id { get; set; }
}
