using AutoMapper;
using CurrencyConversion.BLL.Interface;
using CurrencyConversion.BLL.Models;
using CurrencyConversion.BLL.Models.Data;
using CurrencyConversion.DAL.Interface;
using CurrencyConversion.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.BLL.Implemenatation
{
    public class CurrencyBLL : ICurrencyBLL
    {
        private readonly IMapper _mapper;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly IExchangeRateRepository _exchangeRateRepository;


        public CurrencyBLL(IMapper mapper, ICurrencyRepository currencyRepository, IExchangeRateRepository exchangeRateRepository)
        {
            _mapper = mapper;
            _currencyRepository = currencyRepository;
            _exchangeRateRepository = exchangeRateRepository;
        }

        public async  Task Add(IEnumerable<CurrencyDO> entities)
        {
            await _currencyRepository.Add(_mapper.Map<IEnumerable<Currency>>(entities));
        }

        public  async Task<IEnumerable<CurrencyDO>> GetAll()
        {
            return  _mapper.Map<IEnumerable<CurrencyDO>>(await _currencyRepository.GetAll());
        }
        
        public async Task ProcessCurrencies( ExchangeRatesDetailsDO exchangeRates)
        {
            List<CurrencyDO> currencies = [];
            List<ExchangeRateDO> rates = [];

            if (exchangeRates != null)
            {
                //add ref currency
               
                var mapref = _mapper.Map<ReferenceCurrency>(exchangeRates);
                var refCurrCode = mapref.RefCurrency;
                await _currencyRepository.AddReferenceCurrency(mapref);
                currencies.Add(new CurrencyDO { Code = exchangeRates.ReferenceCurrency, Description = exchangeRates.Author });
                //add all currency

                var date = exchangeRates.DailyRates.Date;
                exchangeRates.DailyRates.Currencies.ForEach(x =>
                {
                    currencies.Add(new CurrencyDO { Code = x.Code, Description = x.Description  });
                   
                });

                await _currencyRepository.Add(_mapper.Map<List<Currency>>(currencies));

                //get all
                var allCurrency = _mapper.Map<IEnumerable<CurrencyDO>>(await _currencyRepository.GetAll());

                Dictionary< string, int> currencyCodesDict = [];
                foreach (var item in allCurrency)
                {
                    currencyCodesDict.Add(item.Code, item.Id);
                }

                //add daily rate
                exchangeRates.DailyRates.Currencies.ForEach(x =>
                {
                    rates.Add(new ExchangeRateDO { CurrencyCode = x.Code,
                        CurrencyId = currencyCodesDict.GetValueOrDefault(x.Code),  Rate = x.Rate, ReferenceCurrencyId = currencyCodesDict.GetValueOrDefault(refCurrCode)
                    });
                });

                await _exchangeRateRepository.AddUpdateAsync(_mapper.Map<List<ExchangeRate>>(rates));
            }
        }
    }
}
