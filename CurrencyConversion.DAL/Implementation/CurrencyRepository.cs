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
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly CurrencyConversionContext _dbContext;

        public CurrencyRepository(CurrencyConversionContext context)
        {
            _dbContext = context;
        }
        public  async Task<IEnumerable<Currency>> GetAll()
        {
            return await _dbContext.Currencies.ToListAsync();
        }
        public async Task<ReferenceCurrency> GetRefCurrency(string code = "")
        {
            var data =  await _dbContext.ReferenceCurrencies.ToListAsync();
            if (!string.IsNullOrEmpty(code))
            {
                return data.FirstOrDefault(x => x.RefCurrency == code);
            }
            return data.First();
        }

        public async Task Add(IEnumerable<Currency> currencies)
        {
            var dbCurrencies = await _dbContext.Currencies.ToListAsync();

            var dbCodes = dbCurrencies.Select(x => x.Code).ToHashSet();
            var newCurrencies = currencies.Where(x => !dbCodes.Contains(x.Code)).ToList();

            if (newCurrencies.Any())
            {
               await _dbContext.AddRangeAsync(newCurrencies);

            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task AddReferenceCurrency(ReferenceCurrency referenceCurrency)
        {
            var existingRefCurrency = _dbContext.ReferenceCurrencies.Where(x=>x.RefCurrency == referenceCurrency.RefCurrency).FirstOrDefault();
            if (existingRefCurrency == null)
            {
                _dbContext.ReferenceCurrencies.Add(referenceCurrency);
                await _dbContext.SaveChangesAsync();


            }
        }
        
    }
}
