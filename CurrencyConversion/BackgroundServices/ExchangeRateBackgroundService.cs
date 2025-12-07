
using AutoMapper;
using CurrencyConversion.BLL.Interface;
using CurrencyConversion.BLL.Models.Data;
using CurrencyConversion.DAL.Models;
using CurrencyConversion.ServiceAgents.Client.NationalBank.Api;

namespace CurrencyConversion.BackgroundServices
{
    public class ExchangeRateBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public ExchangeRateBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var exchangeRateService = scope.ServiceProvider.GetRequiredService<IExchangeRateService>();
                        var currencyService = scope.ServiceProvider.GetRequiredService<ICurrencyBLL>();
                        var _mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
                        var exchangeRates = await exchangeRateService.GetRatesAsync();

                        await currencyService.ProcessCurrencies(_mapper.Map<ExchangeRatesDetailsDO>(exchangeRates));

                    }
                }
                catch (Exception ex)
                {
                }

                //await Task.Delay(TimeSpan.FromSeconds(60), cancellationToken);
               await Task.Delay(TimeSpan.FromHours(1), cancellationToken);
            }
        }
    }
}
