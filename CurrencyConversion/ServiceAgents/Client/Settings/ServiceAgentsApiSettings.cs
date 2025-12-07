namespace CurrencyConversion.ServiceAgents.Client.Settings
{
    public class NationalBankSettings
    {
        public string Url { get; set; }
    }

    public class ServiceAgentsApiSettings
    {
        public NationalBankSettings NationalBankEn { get; set; }
    }
    
}
