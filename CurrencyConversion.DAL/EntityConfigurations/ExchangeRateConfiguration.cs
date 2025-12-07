using CurrencyConversion.DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.DAL.EntityConfigurations
{
    public class ExchangeRateConfiguration : IEntityTypeConfiguration<ExchangeRate>
    {
        public void Configure(EntityTypeBuilder<ExchangeRate> builder)
        {
            builder.ToTable("exchangeRate");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CurrencyId)
                .IsRequired();

            builder.Property(x => x.Rate)
                .HasPrecision(22, 7)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired();

            builder.HasOne(x => x.ReferenceCurrency)
                .WithMany(x=>x.ExchangeRates)
                .HasForeignKey(x => x.ReferenceCurrencyId);

            builder.HasOne(x => x.Currency)
               .WithMany(x=>x.ExchangeRates)
               .HasForeignKey(x => x.CurrencyId);
        }
    }
}
