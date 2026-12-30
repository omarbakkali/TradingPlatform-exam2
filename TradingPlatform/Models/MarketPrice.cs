namespace TradingPlatform.Models;
public class MarketPrice
{
    public int Id {get;set;} public int AssetId {get;set;} public decimal Price {get;set;} public DateTime Date {get;set;}=DateTime.UtcNow;
}
