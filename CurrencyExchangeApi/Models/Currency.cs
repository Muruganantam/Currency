namespace CurrencyExchangeApi.Models;

public class Currency
{
    public int CurrencyId { get; set; }
    public string CurrencyName { get; set; } = string.Empty; // INR
    public string Symbol { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}