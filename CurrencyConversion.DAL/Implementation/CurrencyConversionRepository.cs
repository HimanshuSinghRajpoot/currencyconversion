using CurrencyConversion.DAL.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CurrencyConversion.DAL.Implementation
{
    public class CurrencyConversionRepository : ICurrencyConversionRepository
    {
        private readonly CurrencyConversionContext _dbContext;

        public CurrencyConversionRepository(CurrencyConversionContext context)
        {
            _dbContext = context;
        }

        public async Task<IEnumerable<Models.CurrencyConversion>> GetAllAsync()
        {
            return await _dbContext.CurrencyConversions
                .Include(c => c.SourceCurrency)
                .Include(c => c.TargetCurrency)
                .ToListAsync();
        }

        public async Task<IEnumerable<Models.CurrencyConversion>> GetRangeAsync(DateTime? fromDate,DateTime? toDate, string? sourceCurrency)
        {
            var data =  _dbContext.CurrencyConversions.Include(x => x.SourceCurrency).Include(x=>x.TargetCurrency).AsQueryable();//.Where(x => x.SourceCurrency.Code == sourceCurrency).ToListAsync();
            
            if (!string.IsNullOrEmpty(sourceCurrency))
                data = data.Where(x => x.SourceCurrency.Code.Equals(sourceCurrency, StringComparison.CurrentCultureIgnoreCase));
            if (fromDate.HasValue)
                data = data.Where(x => x.CreatedAt >= fromDate.Value);
            if (toDate.HasValue)
                data = data.Where(x => x.CreatedAt <= toDate.Value);
            var result = await data.ToListAsync();
            return result;
        }


        public async Task AddAsync(Models.CurrencyConversion conversion)
        {
            await _dbContext.CurrencyConversions.AddAsync(conversion);
            await _dbContext.SaveChangesAsync();
        }

       
    }

}
