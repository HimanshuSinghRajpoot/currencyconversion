namespace CurrencyConversion.DAL.Models
{
    public class ReferenceCurrency
    {
        public int Id { get; set; }
        public string Type { get; set; } = null!;
        public string Author { get; set; } = null!;
        public string RefCurrency { get; set; } = null!;
        public decimal RefAmount { get; set; }

        public ICollection<ExchangeRate> ExchangeRates { get; set; } = new List<ExchangeRate>();
    }

}
