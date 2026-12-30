using Microsoft.EntityFrameworkCore;
using TradingPlatform.Components;
using TradingPlatform.Data;
using TradingPlatform.Hubs;
using TradingPlatform.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddDbContextFactory<ApplicationDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddSingleton<WebScrapingService>();
builder.Services.AddScoped<MarketDataService>();
builder.Services.AddScoped<WalletService>();
builder.Services.AddScoped<TradingService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<UserSession>();
builder.Services.AddHostedService<BourseBackgroundService>();

var app = builder.Build();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapControllers();
app.MapHub<MarketHub>("/hubs/market");
app.MapHub<WalletHub>("/hubs/wallet");
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
