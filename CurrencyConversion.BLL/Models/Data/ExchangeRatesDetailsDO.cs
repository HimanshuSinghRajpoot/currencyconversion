using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.BLL.Models.Data
{
    public class ExchangeRatesDetailsDO
    {
        public string Type { get; set; }
        public string Author { get; set; }
        public string ReferenceCurrency { get; set; }
        public decimal ReferenceAmount { get; set; }
        public DailyRatesDO DailyRates { get; set; }
    }

}
