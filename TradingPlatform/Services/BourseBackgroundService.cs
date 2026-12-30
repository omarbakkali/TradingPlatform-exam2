using Microsoft.EntityFrameworkCore;
using TradingPlatform.Models;
using TradingPlatform.Data;
using Db = Microsoft.EntityFrameworkCore.IDbContextFactory<TradingPlatform.Data.ApplicationDbContext>;
using Microsoft.AspNetCore.SignalR;
using TradingPlatform.Hubs;
namespace TradingPlatform.Services;
public class BourseBackgroundService(Db factory, WebScrapingService source, IHubContext<MarketHub> hub, ILogger<BourseBackgroundService> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                await using var db = await factory.CreateDbContextAsync(stop);
                foreach (var a in await db.Assets.ToListAsync(stop))
                {
                    a.Price = source.NextPrice(a.Price);
                    db.MarketPrices.Add(new MarketPrice { AssetId = a.Id, Price = a.Price });
                }
                await db.SaveChangesAsync(stop);
                await hub.Clients.All.SendAsync("PricesUpdated", stop);
            }
            catch (Exception e) when (!stop.IsCancellationRequested) { log.LogError(e, "Mise à jour des prix"); }
            await Task.Delay(5000, stop);
        }
    }
}
