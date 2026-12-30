using Microsoft.EntityFrameworkCore;
using TradingPlatform.Models;
using TradingPlatform.Data;
using Db = Microsoft.EntityFrameworkCore.IDbContextFactory<TradingPlatform.Data.ApplicationDbContext>;
namespace TradingPlatform.Services;
public class MarketDataService(Db factory)
{
    public async Task<List<Asset>> AssetsAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Assets.OrderBy(a => a.Symbol).ToListAsync();
    }
}
