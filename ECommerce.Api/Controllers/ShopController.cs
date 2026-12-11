using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopController : ControllerBase
    {
        [HttpGet("hata")]
        public IActionResult Hata()
        {
            throw new InvalidOperationException("Bu hata bilerek fırlatıldı!");
        }
    }
}
