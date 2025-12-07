using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.DAL.Interface
{
    public interface ICurrencyConversionRepository
    {
        Task<IEnumerable<Models.CurrencyConversion>> GetAllAsync();
        Task<IEnumerable<Models.CurrencyConversion>> GetRangeAsync(DateTime? fromDate, DateTime? toDate, string? sourceCurrency);
        Task AddAsync(Models.CurrencyConversion conversion);
    }
}
