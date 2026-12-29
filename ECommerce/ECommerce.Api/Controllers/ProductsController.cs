using ECommerce.Application.Auth;
using ECommerce.Application.Features.Products.Commands.CreateProductCommand;
using ECommerce.Application.Features.Products.Queries.GetProduct;
using ECommerce.Application.Features.Products.Queries.GetProductList;
using ECommerce.Application.Requests;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]: Controller'da kullanıldığında tüm endpoint'leri yasaklar.
    public class ProductsController(NotificationService notificationService,
                                    IProductService productService,                                   
                                    IMediator mediator
                                    ) : ControllerBase
    {
        //Bu sınıfın sorumluluğu nedir?
        //Gelen http isteklerini (GET, POST, PUT, DELETE vs) yakalayıp, Response döndürmek.
        
        //[AllowAnonymous]: Tüm controller yasaksa, anonim kullanıcılara izin verdiğiniz bu attr kullanırsınız.  
        [HttpGet]

        public async Task<IActionResult> Get()
        {

            var products = await productService.GetProductsAsync();
            return Ok(products);
        }

        [HttpGet("paginate")]
        public async Task<IActionResult> GetAll(int page=1, int pageSize = 5) => 
              Ok(await mediator.Send(new GetProductListRequest(page,pageSize)));

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var request = new GetProductByIdRequest(Id: id);
            //Product product = await productService.GetProductAsync(id);
            var response = await mediator.Send(request);
            return Ok(response);
        }

        //[Authorize(Roles = AppRoles.Admin)] //Anonim (authenticate olmamış) kullanıcılar giremez:
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            //var service = new ProductService();
            //yazmak zorunda değiliz. Handler'ın handle metodu çalışmadan önce denetlenecek.
            // var validationResult = await validator.ValidateAsync(request);
            // if (!validationResult.IsValid)
            // {
            //     var result = validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });

            //     return BadRequest(result);
            // }
            //eski paradigma:
            //var createdProduct = await productService.CreateAsync(request);
            //yeni paradigma:
            //var createdProduct = await createProductCommandHandler.Handle(request);
            //mediator pattern'i ile:
            var createdProduct = await mediator.Send(request);
            await notificationService.SendNotification("satici@eshop.com", "yeni ürün eklendi...");
            return CreatedAtAction(nameof(Get), new { id = createdProduct.Id }, createdProduct);
        }

        [HttpGet("getByCategory/{categoryId:int}")]
        
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            return Ok(await productService.GetProductsWihCategoryAsync(categoryId));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, UpdateProductRequest request)
        {
            if (id != request.Id)
            {
                return BadRequest(new { error = "gönderilen id ile güncellenecek ürün id'si eşleşmiyor!" });
            }

            var updatedProduct = await productService.UpdateAsync(request);
            return Ok(updatedProduct);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var isDeleted = await productService.DeleteAsync(id);
            if (!isDeleted)
            {
                return BadRequest();
            }
            return NoContent();
        }
    }
}
