using CurrencyConversion.DAL.EntityConfigurations;
using CurrencyConversion.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyConversion.DAL
{
    public class CurrencyConversionContext : DbContext
    {
        public CurrencyConversionContext(DbContextOptions<CurrencyConversionContext> options)
            : base(options)
        {
        }

        public DbSet<Currency> Currencies { get; set; }
        public DbSet<ReferenceCurrency> ReferenceCurrencies { get; set; }
        public DbSet<ExchangeRate> ExchangeRates { get; set; }
        public DbSet<Models.CurrencyConversion> CurrencyConversions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CurrencyConfiguration());
            modelBuilder.ApplyConfiguration(new ReferenceCurrencyConfiguration());
            modelBuilder.ApplyConfiguration(new ExchangeRateConfiguration());
            modelBuilder.ApplyConfiguration(new CurrencyConversionsConfiguration());
        }
    }
}
