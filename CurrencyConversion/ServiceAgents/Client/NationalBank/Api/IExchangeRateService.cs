using CurrencyConversion.ServiceAgents.Client.NationalBank.Models;

namespace CurrencyConversion.ServiceAgents.Client.NationalBank.Api
{
    public interface IExchangeRateService
    {
        Task<ExchangeRates> GetRatesAsync();
    }
}
