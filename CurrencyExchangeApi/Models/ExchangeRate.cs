using System.ComponentModel.DataAnnotations;

namespace CurrencyExchangeApi.Models;

public class ExchangeRate
{
    [Key]   
    public int RateId { get; set; }

    public string FromCurrencyCode { get; set; } = string.Empty;
    public string ToCurrencyCode { get; set; } = string.Empty;

    public decimal Rate { get; set; }
    public DateTime RateDate { get; set; }
}