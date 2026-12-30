using Microsoft.EntityFrameworkCore;
using TradingPlatform.Models;
using TradingPlatform.Data;
using Db = Microsoft.EntityFrameworkCore.IDbContextFactory<TradingPlatform.Data.ApplicationDbContext>;
using Microsoft.AspNetCore.Identity;
namespace TradingPlatform.Services;
public class UserSession { public int? UserId { get; set; } }   // connexion perdue au rafraîchissement (démo)
public class AccountService(Db factory)
{
    private readonly PasswordHasher<ApplicationUser> hasher = new();
    public async Task<int?> RegisterAsync(string email, string password)
    {
        await using var db = await factory.CreateDbContextAsync();
        if (email.Length == 0 || password.Length < 8 || await db.Users.AnyAsync(u => u.Email == email)) return null;
        var user = new ApplicationUser { Email = email };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        db.Wallets.Add(new Wallet { UserId = user.Id });
        await db.SaveChangesAsync();
        return user.Id;
    }
    public async Task<int?> LoginAsync(string email, string password)
    {
        await using var db = await factory.CreateDbContextAsync();
        var u = await db.Users.FirstOrDefaultAsync(x => x.Email == email);
        return u != null && hasher.VerifyHashedPassword(u, u.PasswordHash, password) != PasswordVerificationResult.Failed ? u.Id : null;
    }
}
