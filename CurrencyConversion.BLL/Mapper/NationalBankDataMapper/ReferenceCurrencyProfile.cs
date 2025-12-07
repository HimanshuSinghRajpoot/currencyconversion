using AutoMapper;
using CurrencyConversion.BLL.Models.Data;
using CurrencyConversion.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.BLL.Mapper.NationalBankDataMapper
{
    public class ReferenceCurrencyProfile : Profile
    {
        public ReferenceCurrencyProfile()
        {
            CreateMap<ExchangeRatesDetailsDO, ReferenceCurrency>()
                .ForMember(dest => dest.RefCurrency,
                           opt => opt.MapFrom(src => src.ReferenceCurrency))
                .ForMember(dest => dest.RefAmount,
                           opt => opt.MapFrom(src => src.ReferenceAmount))
                // Ignore child collection when mapping FROM DO → Entity
                .ForMember(dest => dest.ExchangeRates, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.ReferenceCurrency,
                           opt => opt.MapFrom(src => src.RefCurrency))
                .ForMember(dest => dest.ReferenceAmount,
                           opt => opt.MapFrom(src => src.RefAmount));
        }
    }
}
