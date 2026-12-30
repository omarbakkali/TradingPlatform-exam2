namespace TradingPlatform.Models;
public class Order
{
    public int Id {get;set;} public int UserId {get;set;} public int AssetId {get;set;} public string Side {get;set;}="Buy"; public decimal Quantity {get;set;} public decimal Price {get;set;} public string Status {get;set;}="Executed"; public DateTime Date {get;set;}=DateTime.UtcNow;
}
