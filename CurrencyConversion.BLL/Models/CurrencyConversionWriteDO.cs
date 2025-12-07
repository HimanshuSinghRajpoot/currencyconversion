using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.BLL.Models
{
    public class CurrencyConversionWriteDO
    {
        public string SourceCurrency { get; set; }

        public decimal SourceAmount { get; set; }
    }
}
