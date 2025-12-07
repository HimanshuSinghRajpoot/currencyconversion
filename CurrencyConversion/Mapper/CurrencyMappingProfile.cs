using AutoMapper;
using CurrencyConversion.BLL.Models;
using CurrencyConversion.Models;

namespace CurrencyConversion.Mapper
{
    public class CurrencyMappingProfile : Profile
    {
        public CurrencyMappingProfile()
        {
            CreateMap<CurrencyDTO, CurrencyDO>().ReverseMap();
            CreateMap<ReferenceCurrencyDTO, ReferenceCurrencyDO>().ReverseMap();
            CreateMap<ExchangeRateDTO, ExchangeRateDO>().ReverseMap();
            CreateMap<CurrencyConversionDTO, CurrencyConversionDO>().ReverseMap();
            CreateMap<CurrencyConversionWriteDTO, CurrencyConversionWriteDO>().ReverseMap();
        }
    }
}
