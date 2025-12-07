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
    public class CurrencyConversionsConfiguration : IEntityTypeConfiguration<Models.CurrencyConversion>
    {
        public void Configure(EntityTypeBuilder<Models.CurrencyConversion> builder)
        {
            builder.ToTable("CurrencyConversions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.SourceAmount).HasColumnName("SourceAmount").HasPrecision(22, 7);
            builder.Property(x => x.ConvertedAmount).HasColumnName("ConvertedAmount").HasPrecision(22, 7);
            builder.Property(x => x.ExchangeRateUsed).HasColumnName("ExchangeRateUsed").HasPrecision(22, 7);
            builder.Property(x => x.SourceCurrencyId).HasColumnName("SourceCurrency").HasPrecision(22, 7);
            builder.Property(x => x.TargetCurrencyId).HasColumnName("TargetCurrency").HasPrecision(22, 7);

            builder.Property(x => x.ExchangeRateDate).HasColumnName("ExchangeRateDate").IsRequired();
            builder.Property(x => x.CreatedAt).HasColumnName("CreatedAt").IsRequired();

            builder.HasOne(x => x.SourceCurrency)
                .WithMany(x=>x.SourceConversions)
                .HasForeignKey(x => x.SourceCurrencyId);

            builder.HasOne(x => x.TargetCurrency)
                .WithMany(x=>x.TargetConversions)
                .HasForeignKey(x => x.TargetCurrencyId);
        }
    }
}
