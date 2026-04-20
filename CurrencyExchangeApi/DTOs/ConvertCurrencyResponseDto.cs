namespace CurrencyExchangeApi.DTOs;

public class ConvertCurrencyResponseDto
{
    public decimal ConvertedAmount { get; set; }
    public string Message { get; set; } = string.Empty;
}