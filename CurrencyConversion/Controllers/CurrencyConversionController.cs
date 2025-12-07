using AutoMapper;
using CurrencyConversion.BLL.Interface;
using CurrencyConversion.BLL.Models;
using CurrencyConversion.Models;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CurrencyConversion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyConversionController : BaseController
    {
        private readonly ICurrencyConversionBLL _currencyConversionBLL;
        private readonly IMapper _mapper;

        public CurrencyConversionController(ICurrencyConversionBLL currencyConversionBLL, IMapper mapper)
        {
            _currencyConversionBLL = currencyConversionBLL;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll(
         [FromQuery] DateTime? fromDate,
         [FromQuery] DateTime? toDate,
         [FromQuery] string? sourceCurrency)
        {
            var data =await  _currencyConversionBLL.GetRangeAsync(fromDate, toDate, sourceCurrency);
            return Ok(_mapper.Map<IEnumerable< CurrencyConversionDTO>>(data));
        }

        [HttpPost]
        public async Task<ActionResult> Add([FromBody] CurrencyConversionWriteDTO currencyConversionDatas)
        {
            if (ModelState.IsValid)
            {
                var currencyConversionDatasDO = _mapper.Map<CurrencyConversionWriteDO>(currencyConversionDatas);


                var data = await _currencyConversionBLL.Add(currencyConversionDatasDO);
                return Ok(_mapper.Map<CurrencyConversionDTO>(data));
            }
            else
            {
                return Ok(null);
            }

        }
    }
}
