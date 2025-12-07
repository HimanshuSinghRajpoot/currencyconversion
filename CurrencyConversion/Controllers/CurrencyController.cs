using AutoMapper;
using CurrencyConversion.BLL.Interface;
using CurrencyConversion.BLL.Models.Data;
using CurrencyConversion.Models;
using CurrencyConversion.ServiceAgents.Client.NationalBank.Api;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConversion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController : BaseController
    {
        private readonly ICurrencyBLL _currency;
        private readonly IExchangeRateService _exchangeRateService;
        private readonly IMapper _mapper;
        public CurrencyController(ICurrencyBLL currency, IExchangeRateService exchangeRateService, IMapper mapper)
        {
            _currency = currency;
            _exchangeRateService= exchangeRateService;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var data = await _currency.GetAll();
            return Ok(_mapper.Map<IEnumerable< CurrencyDTO>>(data));
        }
    }
}
