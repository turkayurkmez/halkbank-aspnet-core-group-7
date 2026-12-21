using System;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
   public DbSet<Product> Products => Set<Product>();
   public DbSet<Category> Categories => Set<Category>();
   public DbSet<Customer> Customers => Set<Customer>();
   public DbSet<Order> Orders => Set<Order>();
   public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /*
       1. Db nerede?: Constructor'dan gönderirim (Program.cs'de .AddDbContext()....) 
     
    */

    //Bağlantı cümlesi (kritik veri içerdiği için) kodda olmamalı.
    // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // {
    //     optionsBuilder.UseSqlite("db bağlantı cümlesi");
    //     base.OnConfiguring(optionsBuilder);
    // }

    //  2. Tabloların tasarım kuralları ve ilişkileri nasıl olacak?
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().Property(c=>c.Name).IsRequired()
                                                           .HasMaxLength(200);

        modelBuilder.Entity<Product>().Property(p=>p.Sku).IsRequired()
                                                         .HasMaxLength(50);

        modelBuilder.Entity<Product>().Property(p=>p.Price).IsRequired().HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Product>().HasIndex(p=>p.Sku).IsUnique();     


        //Dikkat: aşağıdaki bağlantılar Navigation Property'ler aracılığı ile yapılmadı! ilişki sadece
        //burada kuruldu!
        // modelBuilder.Entity<OrderItem>().HasOne<Product>()
        //                                 .WithMany()
        //                                 .HasForeignKey(i=>i.ProductId)
        //                                 .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>().HasMany(o=>o.OrderItems)
                                    .WithOne()
                                    .HasForeignKey(i=>i.OrderId)
                                    .OnDelete(DeleteBehavior.Cascade);


        



        base.OnModelCreating(modelBuilder);
    }



}
