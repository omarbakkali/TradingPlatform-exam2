namespace TradingPlatform.Services;
// Prix SIMULÉS : remplacer par la source réelle utilisée dans le projet Laravel.
public class WebScrapingService
{
    public decimal NextPrice(decimal current) => Math.Round(current * (1 + (Random.Shared.Next(-100, 101) / 10000m)), 4);
}
