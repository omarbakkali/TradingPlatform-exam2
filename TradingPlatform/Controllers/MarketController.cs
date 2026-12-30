using Microsoft.AspNetCore.Mvc;
using TradingPlatform.Services;
namespace TradingPlatform.Controllers;
[ApiController, Route("api/[controller]")]
public class MarketController(MarketDataService market) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get() => Ok(await market.AssetsAsync());
}
