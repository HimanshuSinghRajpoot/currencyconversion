using CurrencyConversion.BLL.Implemenatation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CurrencyConversion.DAL.Models;
using CurrencyConversion.BLL.Models;
using CurrencyConversion.BLL.Models.Data;

namespace CurrencyConversion.BLL.Interface
{
    public interface ICurrencyBLL
    {
         Task<IEnumerable<CurrencyDO>> GetAll();
        Task Add(IEnumerable<CurrencyDO> entities);
        Task ProcessCurrencies(ExchangeRatesDetailsDO exchangeRates);
    }
}
