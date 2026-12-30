using Microsoft.EntityFrameworkCore;
using TradingPlatform.Models;
using TradingPlatform.Data;
using Db = Microsoft.EntityFrameworkCore.IDbContextFactory<TradingPlatform.Data.ApplicationDbContext>;
namespace TradingPlatform.Services;
public class WalletService(Db factory)
{
    public async Task<decimal> BalanceAsync(int userId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return (await db.Wallets.FirstAsync(w => w.UserId == userId)).Balance;
    }
    // amount > 0 : dépôt ; amount < 0 : retrait
    public async Task<string> MoveAsync(int userId, decimal amount)
    {
        await using var db = await factory.CreateDbContextAsync();
        var wallet = await db.Wallets.FirstAsync(w => w.UserId == userId);
        if (amount == 0 || wallet.Balance + amount < 0) return "Montant invalide ou solde insuffisant.";
        wallet.Balance += amount;
        db.WalletTransactions.Add(new WalletTransaction { WalletId = wallet.Id, Type = amount > 0 ? "Deposit" : "Withdraw", Amount = Math.Abs(amount) });
        await db.SaveChangesAsync();   // atomique ; RowVersion bloque les mises à jour concurrentes
        return "Opération réussie.";
    }
    public async Task<List<WalletTransaction>> HistoryAsync(int userId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var w = await db.Wallets.FirstAsync(x => x.UserId == userId);
        return await db.WalletTransactions.Where(t => t.WalletId == w.Id).OrderByDescending(t => t.Date).ToListAsync();
    }
}
