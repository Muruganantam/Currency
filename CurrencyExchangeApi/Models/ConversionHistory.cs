using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CurrencyExchangeApi.Models;

public class ConversionHistory
{
    [Key]
    [Column("ConversionId")]
    public int ConversionHistoryId { get; set; }

    public string FromCurrency { get; set; } = string.Empty;

    public string ToCurrency { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public decimal ConvertedAmount { get; set; }

    public DateTime ConversionDate { get; set; }

    public int UserId { get; set; }
}