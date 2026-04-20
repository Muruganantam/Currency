using Microsoft.EntityFrameworkCore;
using CurrencyExchangeApi.Models;

namespace CurrencyExchangeApi.Services;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

   
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();
    public DbSet<ConversionHistory> ConversionHistories => Set<ConversionHistory>();
}