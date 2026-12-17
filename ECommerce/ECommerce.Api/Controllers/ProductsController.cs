using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(NotificationService notificationService, IProductService productService) : ControllerBase
    {
        //Bu sınıfın sorumluluğu nedir?
        //Gelen http isteklerini (GET, POST, PUT, DELETE vs) yakalayıp, Response döndürmek.
        [HttpGet]
        public async Task<IActionResult> Get()
        {
           
            var products = await productService.GetProductsAsync();
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            //ßvar service = new ProductService();
            //service.AddProducts(product);
            await notificationService.SendNotification("satici@eshop.com","yeni ürün eklendi...");
            return Ok();
        }
    }
}
