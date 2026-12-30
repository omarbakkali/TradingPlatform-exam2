namespace TradingPlatform.Models;
public class WalletTransaction
{
    public int Id {get;set;} public int WalletId {get;set;} public string Type {get;set;}=""; public decimal Amount {get;set;} public DateTime Date {get;set;}=DateTime.UtcNow;
}
