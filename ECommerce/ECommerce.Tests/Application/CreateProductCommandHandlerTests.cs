using System;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Features.Products.Commands.CreateProductCommand;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using FluentAssertions;
using Moq;

namespace ECommerce.Tests.Application;

public class CreateProductCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> uow = new();
    private readonly Mock<IProductRepository> products = new ();

    private readonly Mock<IRepository<Category>> categories = new();

    private readonly CreateProductRequest request = new CreateProductRequest("Test-product","ELK-100",100m,5,1);

    private CreateProductCommandHandler CreateSut()
    {
        uow.Setup(u=>u.ProductRepository).Returns(products.Object);
        uow.Setup(u=>u.CategoryRepository).Returns(categories.Object);
        return new CreateProductCommandHandler(uow.Object);
    }

    [Fact]
    public async Task CreateProductCommandHandler_Geriye_ProductCommandResponse_dto_doner()
    {
        categories.Setup(c=>c.GetById(1)).ReturnsAsync((Category?)null);
        var sut = CreateSut();

        var act = await sut.Handle(request, CancellationToken.None);
        act.Should().BeOfType<ProductCommandResponse>();

    }

}
