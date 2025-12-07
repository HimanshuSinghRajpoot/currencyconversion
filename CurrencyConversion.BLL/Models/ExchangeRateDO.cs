using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.BLL.Models
{
    public class ExchangeRateDO
    {
        public int Id { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public int CurrencyId { get; set; }
        public decimal Rate { get; set; }
        public int ReferenceCurrencyId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

    }

}
