using CurrencyExchangeApi.DTOs;
using CurrencyExchangeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyExchangeApi.Services;

public class CurrencyService
{
    private readonly AppDbContext _context;

    public CurrencyService(AppDbContext context)
    {
        _context = context;
    }

    // 🔹 Get all currencies for dropdown
    public async Task<List<Currency>> GetCurrencies()
    {
        return await _context.Currencies
            .Where(x => x.IsActive)
            .ToListAsync();
    }

    // 🔹 Convert logic
    public async Task<decimal?> Convert(ConvertCurrencyDto dto)
    {
        var rate = await _context.ExchangeRates.FirstOrDefaultAsync(x =>
            x.FromCurrencyCode == dto.FromCurrency &&
            x.ToCurrencyCode == dto.ToCurrency);

        if (rate == null)
            return null;

        return dto.Amount * rate.Rate;
    }
}