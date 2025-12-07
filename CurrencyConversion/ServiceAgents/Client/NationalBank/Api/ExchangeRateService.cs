using CurrencyConversion.ServiceAgents.Client.NationalBank.Models;
using CurrencyConversion.ServiceAgents.Client.Settings;
using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Xml.Serialization;

namespace CurrencyConversion.ServiceAgents.Client.NationalBank.Api
{
    public class ExchangeRateService : IExchangeRateService
    {
        private readonly HttpClient _httpClient;
        private readonly IServiceProvider _serviceProvider;
        private readonly NationalBankSettings _nationalBankSettings;
        public ExchangeRateService(HttpClient httpClient, IServiceProvider serviceProvider, IOptions<ServiceAgentsApiSettings> settings)
        {
            _httpClient = httpClient;
            _serviceProvider = serviceProvider;
            _nationalBankSettings = settings.Value.NationalBankEn;
        }

        public async Task<ExchangeRates> GetRatesAsync()
        {
           var url = _nationalBankSettings.Url;
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var xml = await response.Content.ReadAsStringAsync();

            var serializer = new XmlSerializer(typeof(ExchangeRates));

            using var reader = new StringReader(xml);
            return (ExchangeRates)serializer.Deserialize(reader);
        }
    }
}
