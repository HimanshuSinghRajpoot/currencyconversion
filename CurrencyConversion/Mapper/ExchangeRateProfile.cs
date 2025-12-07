using AutoMapper;
using CurrencyConversion.BLL.Models.Data;
using CurrencyConversion.ServiceAgents.Client.NationalBank.Models;
using System.Globalization;

namespace CurrencyConversion.Mapper
{
    public class ExchangeRateProfile : Profile
    {
        public ExchangeRateProfile()
        {
            CreateMap<ExchangeRates, ExchangeRatesDetailsDO>()
                .ForMember(dest => dest.ReferenceAmount,
                           opt => opt.MapFrom(src => src.ReferenceAmount));

            CreateMap<DailyRates, DailyRatesDO>();

            CreateMap<CurrencyRate, CurrencyRateDO>()
                .ForMember(dest => dest.Rate,
                           opt => opt.MapFrom(src => ConvertToDecimal(src.Rate)));
        }

        private decimal ConvertToDecimal(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return 0;

            return decimal.Parse(
                input.Replace(",", "."),
                NumberStyles.Any,
                CultureInfo.InvariantCulture
            );
        }
    }
}
