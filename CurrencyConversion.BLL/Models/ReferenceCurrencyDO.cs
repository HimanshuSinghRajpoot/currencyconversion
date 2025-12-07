using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.BLL.Models
{
    public class ReferenceCurrencyDO
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string RefCurrency { get; set; } = string.Empty;
        public decimal RefAmount { get; set; }
    }

}
