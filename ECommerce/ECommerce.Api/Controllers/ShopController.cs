using ECommerce.Api.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopController : ControllerBase
    {

        private readonly ShopSettingsOption shopSettings;
        public ShopController(IOptions<ShopSettingsOption> options)
        {
            shopSettings = options.Value;
        }


        [HttpGet("hata")]
        public IActionResult Hata()
        {
            throw new InvalidOperationException("Bu hata bilerek fırlatıldı!");
        }

        [HttpGet("info")]
        public IActionResult Info()
        {
            if (shopSettings.MaxOrderItems >20)
            {
                
            }
            return Ok(shopSettings);
        }
    }


}
