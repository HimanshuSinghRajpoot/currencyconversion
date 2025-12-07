namespace CurrencyConversion.DAL.Models
{
    public class Currency
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Description { get; set; } = null!;

        public ICollection<CurrencyConversion> SourceConversions { get; set; } = new List<CurrencyConversion>();
        public ICollection<CurrencyConversion> TargetConversions { get; set; } = new List<CurrencyConversion>();
        public ICollection<ExchangeRate> ExchangeRates { get; set; } = new List<ExchangeRate>();
    }

}
