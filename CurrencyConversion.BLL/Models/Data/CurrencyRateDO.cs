using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.BLL.Models.Data
{
    public class CurrencyRateDO
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public decimal Rate { get; set; }  // already converted to decimal
    }
}
