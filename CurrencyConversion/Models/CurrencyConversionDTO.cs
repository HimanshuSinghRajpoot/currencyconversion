namespace CurrencyConversion.Models
{
    public class CurrencyConversionDTO
    {
        public int Id { get; set; }
        public string SourceCurrency { get; set; }
        public string TargetCurrency { get; set; }
        public decimal SourceAmount { get; set; }
        public decimal ConvertedAmount { get; set; }
        public decimal ExchangeRateUsed { get; set; }
        public DateTime ExchangeRateDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
