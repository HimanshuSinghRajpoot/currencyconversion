using AutoMapper;
using CurrencyConversion.BLL.Models;
using CurrencyConversion.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.BLL.Mapper.DtoToDOMapper
{
    public class CurrencyMappingBLLProfile : Profile
    {
        public CurrencyMappingBLLProfile()
        {
            CreateMap<CurrencyDO, Currency>().ReverseMap();
            CreateMap<ReferenceCurrencyDO, ReferenceCurrency>().ReverseMap();

            CreateMap<ReferenceCurrencyDO, ReferenceCurrency>().ReverseMap();

            CreateMap<ExchangeRateDO, ExchangeRate>().ReverseMap();

            // Entity → DO
            CreateMap<DAL.Models.CurrencyConversion, CurrencyConversionDO>()
                .ForMember(dest => dest.SourceCurrency,
                    opt => opt.MapFrom(src => src.SourceCurrency.Code))
                .ForMember(dest => dest.TargetCurrency,
                    opt => opt.MapFrom(src => src.TargetCurrency.Code))
                     .ForMember(dest => dest.ConvertedAmount,
                    opt => opt.MapFrom(src => src.ConvertedAmount))
                     .ForMember(dest => dest.SourceAmount,
                    opt => opt.MapFrom(src => src.SourceAmount))
                     .ForMember(dest => dest.ExchangeRateUsed,
                    opt => opt.MapFrom(src => src.ExchangeRateUsed))
                      .ForMember(dest => dest.CreatedAt,
                    opt => opt.MapFrom(src => src.CreatedAt))
                       .ForMember(dest => dest.ExchangeRateDate,
                    opt => opt.MapFrom(src => src.ExchangeRateDate));

            // DO → Entity
            CreateMap<CurrencyConversionDO, DAL.Models.CurrencyConversion>()
                .ForMember(dest => dest.SourceCurrencyId,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.TargetCurrencyId,
                    opt => opt.Ignore())
                .ForMember(dest => dest.SourceCurrency,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.TargetCurrency,
                    opt => opt.Ignore());

        }


    }
    
}
