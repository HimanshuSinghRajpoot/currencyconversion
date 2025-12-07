namespace CurrencyConversion.DAL.Models
{
    public class CurrencyConversion
    {
        public int Id { get; set; }

        public int SourceCurrencyId { get; set; }

        public int TargetCurrencyId { get; set; }

        public decimal SourceAmount { get; set; }
        public decimal ConvertedAmount { get; set; }
        public decimal ExchangeRateUsed { get; set; }

        public DateTime ExchangeRateDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public Currency SourceCurrency { get; set; }
        public Currency TargetCurrency { get; set; } 


    }

}
