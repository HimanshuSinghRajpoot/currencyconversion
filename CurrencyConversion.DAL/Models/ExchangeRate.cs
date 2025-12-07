namespace CurrencyConversion.DAL.Models
{
    public class ExchangeRate
    {
        public int Id { get; set; }
        public int CurrencyId { get; set; } 
        public decimal Rate { get; set; }

        public int ReferenceCurrencyId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; }
        public Currency Currency { get; set; } = null!;
        public ReferenceCurrency ReferenceCurrency { get; set; } = null!;
    }

}
