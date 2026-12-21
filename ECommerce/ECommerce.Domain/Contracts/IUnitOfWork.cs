using System;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Contracts;

/*
  Db'de gerçekleşecek tüm değişiklikleri TEK seferde ve sadece Tek transaction'da kaydetmek istiyorsak
  Unit of Work desenini kullanıyoruz.

  Yani tüm repository nesneleri burada yönetiliyor
*/
public interface IUnitOfWork
{
    IProductRepository ProductRepository { get;  }
    IRepository<Category> CategoryRepository { get;  }
    IRepository<Customer> CustomerRepository { get; }

    Task<int> SaveChangesAsync();
}

