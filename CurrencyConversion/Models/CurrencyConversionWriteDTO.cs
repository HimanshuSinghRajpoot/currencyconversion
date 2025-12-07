using System.ComponentModel.DataAnnotations;

namespace CurrencyConversion.Models
{
    public class CurrencyConversionWriteDTO
    {
        [Required]
        public string SourceCurrency { get; set; }
        [Required]
        public decimal SourceAmount { get; set; }
    }

}
