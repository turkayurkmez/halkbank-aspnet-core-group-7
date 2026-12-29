using System;
using ECommerce.Domain.Entities;
using FluentAssertions;

namespace ECommerce.Tests.Domain;

public class OrderTests
{
    [Fact]
    //Dikkat: Metod adı: When - Then Senaryosunu takip ediyor:
    public void Adet_En_az_10_Oldugunda_CalculateTotal_Yuzde_Bes_Indirim_Uygular()
    {
        //Pattern 1: Red-Green-Refactor adımlarıyla ilerleyin.
        //Unit Test Pattern: AAA
        //Arrange: Hazırlık
        var order = new Order
        {
             OrderItems = [new OrderItem{ ProductId =1, Quantity = 10, Price = 100}]
        };

        //Act: Eylem
        var total = order.CalculateTotal();

        //Assert: Beklenti:
        total.Should().Be(950m);


    }


    [Fact]
    public void Adet_10_Altindaysa_Indirim_Uygulanmaz()
    {
          //Arrange: Hazırlık
        var order = new Order
        {
             OrderItems = [new OrderItem{ ProductId =1, Quantity = 8, Price = 100}]
        };

        //Act: Eylem
        var total = order.CalculateTotal();

        //Assert: Beklenti:
        total.Should().Be(800m);
    }

    [Fact]
    public void Birden_Farkli_Urunden_Toplam_10_ya_da_fazla_urun_alirsa_CalculateTotal_Yuzde_Bes_Indirim_Uygular()
    {
           //Arrange: Hazırlık
        var order = new Order
        {
             OrderItems = [
                new OrderItem{ ProductId =1, Quantity = 8, Price = 100},
                new OrderItem{ ProductId =2, Quantity = 2, Price = 50},
            ]
        };

        //Act: Eylem
        var total = order.CalculateTotal();

        //Assert: Beklenti:
        total.Should().Be(855m);
    }

}
