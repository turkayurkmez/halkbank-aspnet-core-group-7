using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {

        [Authorize(Policy = "MinAge18")]
        [HttpPost]
        public async Task<IActionResult> Create()
        {
            return await Task.FromResult(Ok());
        }
    }
}
