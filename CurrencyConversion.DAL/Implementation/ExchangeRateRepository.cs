using CurrencyConversion.DAL.Interface;
using CurrencyConversion.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.DAL.Implementation
{
    public class ExchangeRateRepository : IExchangeRateRepository
    {
        private readonly CurrencyConversionContext _dbContext;

        public ExchangeRateRepository(CurrencyConversionContext context)
        {
            _dbContext = context;
        }
        public  async Task<IEnumerable<ExchangeRate>> GetAll()
        {
            return await _dbContext.ExchangeRates.ToListAsync();
        }
        public async Task AddAsync(IEnumerable<ExchangeRate> items)
        {
            await _dbContext.ExchangeRates.AddRangeAsync(items);
            _dbContext.SaveChanges();
        }
        
     public async Task AddUpdateAsync(IEnumerable<ExchangeRate> exchangeRates)
        {
            
            foreach (var exchangeRate in exchangeRates)
            {
                var dbExchangeRate  =  await _dbContext.ExchangeRates.FirstOrDefaultAsync(x=>x.CurrencyId == exchangeRate.CurrencyId && x.ReferenceCurrencyId == exchangeRate.ReferenceCurrencyId);
                if(dbExchangeRate is not null)
                {
                    dbExchangeRate.Rate = exchangeRate.Rate;
                    dbExchangeRate.UpdatedAt = DateTime.Now;
                }
                else
                {
                    exchangeRate.CreatedAt = DateTime.Now;
                    _dbContext.ExchangeRates.Add(exchangeRate);
                }
            }
            await _dbContext.SaveChangesAsync();
        }

       
    }
}
