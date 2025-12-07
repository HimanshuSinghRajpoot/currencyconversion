using AutoMapper;
using CurrencyConversion.BLL.Interface;
using CurrencyConversion.BLL.Models;
using CurrencyConversion.DAL.Implementation;
using CurrencyConversion.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.BLL.Implemenatation
{
    public class CurrencyConversionBLL : ICurrencyConversionBLL
    {
        private readonly ICurrencyConversionRepository _currencyConversionRepository;
        private readonly ICurrencyRepository _curerencyRepository;
        private readonly IExchangeRateRepository _exchangeRateRepository;
        private readonly IMapper _mapper;

        public CurrencyConversionBLL(ICurrencyConversionRepository currencyConversionRepository, ICurrencyRepository curerencyRepository, IMapper mapper, IExchangeRateRepository exchangeRateRepository)
        {
            _currencyConversionRepository = currencyConversionRepository;
            _curerencyRepository = curerencyRepository;
            _mapper = mapper;
            _exchangeRateRepository = exchangeRateRepository;
        }

        public async Task<CurrencyConversionDO> Add(CurrencyConversionWriteDO currencyConversionDO)
        {
            //check if currency exists

            var currency = _mapper.Map<IEnumerable<CurrencyDO>>(await _curerencyRepository.GetAll());
            var refCurrency = await  _curerencyRepository.GetRefCurrency();
            var sourceCurrency = currency.FirstOrDefault(x => x.Code == currencyConversionDO.SourceCurrency);
            var targetCurrency = currency.FirstOrDefault(x => x.Code == refCurrency.RefCurrency);
            if (sourceCurrency is null)
            {
                throw new Exception("Source Currency Not Found");
            }
           
            Dictionary<string, int> currencyCodesDict = [];
            foreach (var item in currency)
            {
                currencyCodesDict.Add(item.Code, item.Id);
            }
            var sourcerCurrencyDailyRate = await _exchangeRateRepository.GetAll();
          
            ExchangeRateDO exchangeRateDO = _mapper.Map<ExchangeRateDO>(sourcerCurrencyDailyRate.Where(x => x.CurrencyId == currencyCodesDict.GetValueOrDefault(sourceCurrency.Code)).FirstOrDefault());

            DAL.Models.CurrencyConversion currencyConversion = new DAL.Models.CurrencyConversion();
            currencyConversion.SourceCurrencyId = currencyCodesDict.GetValueOrDefault(sourceCurrency.Code);
            currencyConversion.TargetCurrencyId = currencyCodesDict.GetValueOrDefault(targetCurrency.Code);
            currencyConversion.ConvertedAmount = CalculateConvertedCurrenctAmount(exchangeRateDO.Rate, currencyConversionDO.SourceAmount);
            currencyConversion.ExchangeRateUsed = exchangeRateDO.Rate;
            currencyConversion.CreatedAt = DateTime.Now;
            currencyConversion.ExchangeRateDate = exchangeRateDO.UpdatedAt;
            currencyConversion.SourceAmount = currencyConversionDO.SourceAmount;

            await _currencyConversionRepository.AddAsync(currencyConversion);
            return BuildModel(currencyConversion, sourceCurrency.Code, targetCurrency.Code);
        }

        private  CurrencyConversionDO BuildModel(DAL.Models.CurrencyConversion currencyConversionData,string sourceCurrency,string targetCurrency)
        {
            return new CurrencyConversionDO
            {
                SourceCurrency = sourceCurrency,
                TargetCurrency = targetCurrency,
                SourceAmount = currencyConversionData.SourceAmount,
                ConvertedAmount = currencyConversionData.ConvertedAmount,
                ExchangeRateDate = currencyConversionData.ExchangeRateDate,
                ExchangeRateUsed = currencyConversionData.ExchangeRateUsed,
                CreatedAt = currencyConversionData.CreatedAt

            };
        }
        public  async Task<IEnumerable<CurrencyConversionDO>> GetRangeAsync(DateTime? fromDate, DateTime? toDate, string? sourceCurrency)
        {
            var result = await _currencyConversionRepository.GetRangeAsync(fromDate, toDate, sourceCurrency);
            return _mapper.Map<IEnumerable<CurrencyConversionDO>>(result);
        }

        private decimal CalculateConvertedCurrenctAmount(decimal rate , decimal sourceAmount)
        {
            return sourceAmount / rate;
        }
    }
}
