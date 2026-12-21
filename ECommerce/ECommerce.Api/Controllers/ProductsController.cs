using ECommerce.Application.Requests;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(NotificationService notificationService, 
                                    IProductService productService) : ControllerBase
    {
        //Bu sınıfın sorumluluğu nedir?
        //Gelen http isteklerini (GET, POST, PUT, DELETE vs) yakalayıp, Response döndürmek.
        [HttpGet]
        public async Task<IActionResult> Get()
        {
           
            var products = await productService.GetProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            Product product = await productService.GetProductAsync(id);
            return Ok(product);
        } 

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            //ßvar service = new ProductService();
            var createdProduct = await productService.CreateAsync(request);
            await notificationService.SendNotification("satici@eshop.com","yeni ürün eklendi...");
            return CreatedAtAction(nameof(Get),new {id=createdProduct.Id},createdProduct);
        }

        [HttpGet("getByCategory/{categoryId:int}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            return Ok(await productService.GetProductsWihCategoryAsync(categoryId));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest(new {error="gönderilen id ile güncellenecek ürün id'si eşleşmiyor!"});
            }

            var updatedProduct =  await productService.UpdateAsync(product);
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
