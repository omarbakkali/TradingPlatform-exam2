namespace TradingPlatform.Models;
public class Wallet
{
    public int Id {get;set;} public int UserId {get;set;} public decimal Balance {get;set;} [System.ComponentModel.DataAnnotations.Timestamp] public byte[]? RowVersion {get;set;}
}
