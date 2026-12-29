using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerce.Application.Features.Products.Queries.GetProduct;
using ECommerce.Application.Features.Products.Queries.GetProductList;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain.Entities;
using ECommerce.Tests.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Tests.IntegrationTests;

public class ProductsEndpointTests : IntegrationTestBase
{
    private static readonly CreateProductRequest ValidProduct =
        new("Lego Seti", "OYN-002", 1200, 10, TestData.ToyCategoryId);

    // GET /api/products

    [Fact]
    public async Task GetAll_ReturnsSeededProducts()
    {
        var products = await Client.GetFromJsonAsync<List<Product>>("/api/products");

        products.Should().HaveCount(TestData.ProductCount);
        products!.Select(p => p.Sku).Should().BeEquivalentTo("OYN-001", "BIL-001");
    }

    // GET /api/products/paginate

    [Fact]
    public async Task Paginate_WithDefaults_ReturnsFirstPage()
    {
        var result = await Client.GetFromJsonAsync<PagedResult<ProductResponse>>("/api/products/paginate");

        result!.Page.Should().Be(1);
        result.PageSize.Should().Be(5);
        result.TotalCount.Should().Be(TestData.ProductCount);
        result.Items.Should().HaveCount(TestData.ProductCount);
    }

    [Fact]
    public async Task Paginate_SecondPage_ReturnsNextItem()
    {
        var result = await Client.GetFromJsonAsync<PagedResult<ProductResponse>>("/api/products/paginate?page=2&pageSize=1");

        result!.Items.Should().ContainSingle().Which.Id.Should().Be(TestData.ComputerProductId);
    }

    [Fact]
    public async Task Paginate_BeyondLastPage_ReturnsEmptyItems()
    {
        var result = await Client.GetFromJsonAsync<PagedResult<ProductResponse>>("/api/products/paginate?page=10");

        result!.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(TestData.ProductCount);
    }

    [Theory]
    [InlineData(0, 0, 1, 1)]
    [InlineData(-3, 1000, 1, GetProductListQueryHandler.MaxPageSize)]
    public async Task Paginate_ClampsOutOfRangeValues(int page, int pageSize, int expectedPage, int expectedPageSize)
    {
        var result = await Client.GetFromJsonAsync<PagedResult<ProductResponse>>(
            $"/api/products/paginate?page={page}&pageSize={pageSize}");

        result!.Page.Should().Be(expectedPage);
        result.PageSize.Should().Be(expectedPageSize);
    }

    // GET /api/products/{id}

    [Fact]
    public async Task GetById_ReturnsProduct()
    {
        var product = await Client.GetFromJsonAsync<ProductResponse>($"/api/products/{TestData.ToyProductId}");

        product.Should().Be(new ProductResponse(TestData.ToyProductId, "mBot araba", "OYN-001", 5000, 50, TestData.ToyCategoryId));
    }

    [Fact]
    public async Task GetById_WhenMissing_ReturnsNotFoundWithMessage()
    {
        var response = await Client.GetAsync($"/api/products/{TestData.MissingId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("message").GetString().Should().Contain(TestData.MissingId.ToString());
    }

    // GET /api/products/getByCategory/{categoryId}

    [Fact]
    public async Task GetByCategory_ReturnsOnlyThatCategoryWithName()
    {
        var products = await Client.GetFromJsonAsync<List<ProductDetailsResponse>>(
            $"/api/products/getByCategory/{TestData.ToyCategoryId}");

        var product = products.Should().ContainSingle().Subject;
        product.Id.Should().Be(TestData.ToyProductId);
        product.CategoryName.Should().Be("Oyuncak");
    }

    [Theory]
    [InlineData(TestData.EmptyCategoryId)]
    [InlineData(TestData.MissingId)]
    public async Task GetByCategory_WithoutProducts_ReturnsEmptyList(int categoryId)
    {
        var products = await Client.GetFromJsonAsync<List<ProductDetailsResponse>>(
            $"/api/products/getByCategory/{categoryId}");

        products.Should().BeEmpty();
    }

    // POST /api/products

    [Fact]
    public async Task Create_WithoutToken_ReturnsCreatedWithLocation()
    {
        //ŞÜPHELİ: [Authorize] yorum satırında olduğu için anonim kullanıcı ürün ekleyebiliyor.
        var response = await Client.PostAsJsonAsync("/api/products", ValidProduct);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<ProductCommandResponse>();
        created!.Id.Should().BeGreaterThan(0);
        created.Sku.Should().Be(ValidProduct.Sku);

        var fetched = await Client.GetFromJsonAsync<ProductResponse>(response.Headers.Location);
        fetched!.Name.Should().Be(ValidProduct.Name);
    }

    [Theory]
    [InlineData("A", "OYN-002", 10, 1, TestData.ToyCategoryId, "Name")]
    [InlineData("", "OYN-002", 10, 1, TestData.ToyCategoryId, "Name")]
    [InlineData("Lego", "oyn-002", 10, 1, TestData.ToyCategoryId, "Sku")]
    [InlineData("Lego", "OYN-001", 10, 1, TestData.ToyCategoryId, "Sku")] //kullanılan Sku
    [InlineData("Lego", "OYN-002", 0, 1, TestData.ToyCategoryId, "Price")]
    [InlineData("Lego", "OYN-002", 10, -1, TestData.ToyCategoryId, "Stock")]
    [InlineData("Lego", "OYN-002", 10, 1, TestData.MissingId, "CategoryId")]
    public async Task Create_WithInvalidData_ReturnsValidationProblem(
        string name, string sku, int price, int stock, int categoryId, string invalidField)
    {
        var request = new CreateProductRequest(name, sku, price, stock, categoryId);

        var response = await Client.PostAsJsonAsync("/api/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem!.Errors.Keys.Should().Equal(invalidField);

        var products = await Client.GetFromJsonAsync<List<Product>>("/api/products");
        products.Should().HaveCount(TestData.ProductCount);
    }

    // PUT /api/products/{id}

    [Fact]
    public async Task Update_PersistsChanges()
    {
        var request = new UpdateProductRequest(TestData.ToyProductId, "mBot v2", "OYN-001", 6000, 5, TestData.ToyCategoryId);

        var response = await Client.PutAsJsonAsync($"/api/products/{TestData.ToyProductId}", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var fetched = await Client.GetFromJsonAsync<ProductResponse>($"/api/products/{TestData.ToyProductId}");
        fetched.Should().Be(new ProductResponse(TestData.ToyProductId, "mBot v2", "OYN-001", 6000, 5, TestData.ToyCategoryId));
    }

    [Fact]
    public async Task Update_WhenRouteAndBodyIdDiffer_ReturnsBadRequest()
    {
        var request = new UpdateProductRequest(TestData.ComputerProductId, "X", "OYN-001", 1, 1, TestData.ToyCategoryId);

        var response = await Client.PutAsJsonAsync($"/api/products/{TestData.ToyProductId}", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("error").GetString().Should().Contain("eşleşmiyor");
    }

    [Fact]
    public async Task Update_WhenMissing_ReturnsNoContent()
    {
        var request = new UpdateProductRequest(TestData.MissingId, "Yok", "YOK-001", 1, 1, TestData.ToyCategoryId);

        var response = await Client.PutAsJsonAsync($"/api/products/{TestData.MissingId}", request);

        //ŞÜPHELİ: Beklenen 404. Servis null döndürüyor, Ok(null) ise 204 oluyor.
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Update_WithInvalidValues_IsAccepted()
    {
        var request = new UpdateProductRequest(TestData.ToyProductId, "A", "kucuk", -5, -1, TestData.ToyCategoryId);

        var response = await Client.PutAsJsonAsync($"/api/products/{TestData.ToyProductId}", request);

        //ŞÜPHELİ: Güncellemede validation yok; negatif fiyat ve stok kabul ediliyor.
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    // DELETE /api/products/{id}

    [Fact]
    public async Task Delete_RemovesProduct()
    {
        var response = await Client.DeleteAsync($"/api/products/{TestData.ToyProductId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var fetched = await Client.GetAsync($"/api/products/{TestData.ToyProductId}");
        fetched.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_WhenMissing_ReturnsBadRequest()
    {
        var response = await Client.DeleteAsync($"/api/products/{TestData.MissingId}");

        //ŞÜPHELİ: Beklenen 404.
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
