using Microsoft.AspNetCore.Mvc;
using TradingPlatform.Services;
namespace TradingPlatform.Controllers;
[ApiController, Route("api/[controller]")]
public class TradingController(TradingService service, IWebHostEnvironment env) : ControllerBase
{
    // Test uniquement : à protéger par authentification avant toute mise en ligne.
    [HttpGet("{userId}")]
    public async Task<IActionResult> Get(int userId) => env.IsDevelopment() ? Ok(await service.OrdersAsync(userId)) : NotFound();
}
