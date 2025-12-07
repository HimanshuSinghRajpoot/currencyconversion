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
    public class ReferenceCurrencyConfiguration : IEntityTypeConfiguration<ReferenceCurrency>
    {
        public void Configure(EntityTypeBuilder<ReferenceCurrency> builder)
        {
            builder.ToTable("ReferenceCurrency");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Type)
                .IsRequired();

            builder.Property(x => x.Author)
                .IsRequired();

            builder.Property(x => x.RefCurrency)
                .IsRequired();

            builder.Property(x => x.RefAmount)
                .HasPrecision(22, 7)
                .IsRequired();
        }
    }
}
