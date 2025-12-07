namespace CurrencyConversion.Models
{
    public class ExchangeRateDTO
    {
        public int Id { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public decimal Rate { get; set; }
        public int ReferenceCurrencyId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

}
