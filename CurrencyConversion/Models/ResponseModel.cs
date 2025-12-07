using CurrencyConversion.Common.Enums;

namespace CurrencyConversion.Models
{
    public class ResponseModel
    {
        public object Data { get; set; }
        public Status Success { get; set; } = Status.Success;
        public string Message { get; set; }

    }
}
