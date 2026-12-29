using System;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Services;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using FluentAssertions;
using Moq;

namespace ECommerce.Tests.Application;

public class ProductServiceTests
{
  //ProductService nesnesinin bağımlılıkları:
  //IUnitOfWork
  //IProductRepository
  //Bu bağımlılıkları gerçek nesneler ile DEĞİL sahte nesnelerle test etmeliyiz.

  private readonly Mock<IUnitOfWork> _uow = new();
  private readonly Mock<IProductRepository> _products = new();

  public ProductService CreateSut()
    {
        //SUT: Service Under the Tests:
        _uow.Setup(u=>u.ProductRepository).Returns(_products.Object);
        return new ProductService(_uow.Object);
    }

    [Fact]
    public async Task GetProductAsync_Olmayan_Id_Alirsa_404NotFoundException_Firlatir()
    {
        //arrange:
        var missingId = 26;
        _products.Setup(p=>p.GetById(missingId)).ReturnsAsync((Product?)null);
        var sut = CreateSut();

        //act:
        var act = () => sut.GetProductAsync(missingId);

        await act.Should().ThrowAsync<EntityNotFoundException>().WithMessage("*26*");

    }


}
