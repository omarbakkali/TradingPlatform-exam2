using Microsoft.EntityFrameworkCore;
using TradingPlatform.Models;
namespace TradingPlatform.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> o) : DbContext(o)
{
    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<MarketPrice> MarketPrices => Set<MarketPrice>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Portfolio> Portfolio => Set<Portfolio>();

    protected override void ConfigureConventions(ModelConfigurationBuilder c) => c.Properties<decimal>().HavePrecision(18, 4);

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<ApplicationUser>().HasIndex(u => u.Email).IsUnique();
        b.Entity<Wallet>().HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId);
        b.Entity<WalletTransaction>().HasOne<Wallet>().WithMany().HasForeignKey(x => x.WalletId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Order>().HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId);
        b.Entity<Order>().ToTable(t => t.HasTrigger("TR_Orders_Solde"));
    }
}
