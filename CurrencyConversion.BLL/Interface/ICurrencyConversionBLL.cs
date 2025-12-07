using CurrencyConversion.BLL.Models;
using CurrencyConversion.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.BLL.Interface
{
    public interface ICurrencyConversionBLL 
    {
        Task<CurrencyConversionDO> Add(CurrencyConversionWriteDO currencyConversionDO);
        Task<IEnumerable<Models.CurrencyConversionDO>> GetRangeAsync(DateTime? fromDate, DateTime? toDate, string? sourceCurrency);
    }
}
