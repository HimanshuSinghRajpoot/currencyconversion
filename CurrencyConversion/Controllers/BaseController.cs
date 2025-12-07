using CurrencyConversion.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace CurrencyConversion.Controllers
{
    public class BaseController : ControllerBase
    {
        public override OkObjectResult Ok([ActionResultObjectValue] object? value)
        {
            var returnValue = new ResponseModel
            {
                Data = value,
                Success = Common.Enums.Status.Success,


            };

            return base.Ok(returnValue);
        }
    }
}
