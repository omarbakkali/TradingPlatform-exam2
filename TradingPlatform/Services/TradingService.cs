using Microsoft.EntityFrameworkCore;
using TradingPlatform.Models;
using TradingPlatform.Data;
using Db = Microsoft.EntityFrameworkCore.IDbContextFactory<TradingPlatform.Data.ApplicationDbContext>;
namespace TradingPlatform.Services;
public class TradingService(Db factory)
{
    public async Task<string> TradeAsync(int userId, int assetId, decimal qty, bool buy)
    {
        if (qty <= 0) return "Quantité invalide.";
        await using var db = await factory.CreateDbContextAsync();
        var asset = await db.Assets.FirstAsync(a => a.Id == assetId);
        var wallet = await db.Wallets.FirstAsync(w => w.UserId == userId);
        var line = await db.Portfolio.FirstOrDefaultAsync(p => p.UserId == userId && p.AssetId == assetId);
        var total = asset.Price * qty;
        if (buy && wallet.Balance < total) return "Solde insuffisant.";
        if (!buy && (line is null || line.Quantity < qty)) return "Quantité détenue insuffisante.";
        if (line is null) db.Portfolio.Add(line = new Portfolio { UserId = userId, AssetId = assetId });
        line.Quantity += buy ? qty : -qty;
        wallet.Balance += buy ? -total : total;
        db.Orders.Add(new Order { UserId = userId, AssetId = assetId, Quantity = qty, Price = asset.Price, Side = buy ? "Buy" : "Sell" });
        await db.SaveChangesAsync();
        return "Ordre exécuté.";
    }
    public async Task<List<Order>> OrdersAsync(int userId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Orders.Where(o => o.UserId == userId).OrderByDescending(o => o.Date).ToListAsync();
    }
}
