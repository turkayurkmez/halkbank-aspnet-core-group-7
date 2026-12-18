using System;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class OrderRepository(AppDbContext db)
{

    //Bu fonksiyon hiç bir yerden çağrılmayacak. Amacı Eager Loading'in bir senaryosunu göstermek:
    public async Task<List<Order>> GetOrderDetail(int id)
    {
        return await db.Orders
                              .Include(o=>o.Customer)
                              .Include(o=>o.OrderItems)            
                              .ThenInclude(i => i.Product)
                              .ThenInclude(p=>p.Category)
                              .ToListAsync();
    } 
}
