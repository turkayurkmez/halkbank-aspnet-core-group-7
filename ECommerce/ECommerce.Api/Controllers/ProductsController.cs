using ECommerce.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(NotificationService notificationService) : ControllerBase
    {
        //Bu sınıfın sorumluluğu nedir?
        //Gelen http isteklerini (GET, POST, PUT, DELETE vs) yakalayıp, Response döndürmek.
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var service = new ProductService();
            var products = service.GetProducts();
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create()
        {
            await notificationService.SendNotification("satici@eshop.com","yeni ürün eklendi...");
            return Ok();
        }
    }
}
