using System.Text.Json.Serialization;

namespace CurrencyConversion.Models
{
    public class CurrencyDTO
    {
        
        public string Code { get; set; } = null!;
        public string Description { get; set; } = null!;
    }

}
