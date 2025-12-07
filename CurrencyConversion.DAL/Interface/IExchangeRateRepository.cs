using CurrencyConversion.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.DAL.Interface
{
    public interface IExchangeRateRepository
    {
        Task<IEnumerable<ExchangeRate>> GetAll();
        Task AddAsync(IEnumerable<ExchangeRate> items);
        Task AddUpdateAsync(IEnumerable<ExchangeRate> items);
    }
}
