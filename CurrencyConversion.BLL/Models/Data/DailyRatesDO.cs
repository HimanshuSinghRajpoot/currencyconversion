using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.BLL.Models.Data
{
    public class DailyRatesDO
    {
        public string Date { get; set; }
        public List<CurrencyRateDO> Currencies { get; set; }
    }
}
