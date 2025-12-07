using System.Xml.Serialization;

namespace CurrencyConversion.ServiceAgents.Client.NationalBank.Models
{
    public class DailyRates
    {
        [XmlAttribute("id")]
        public string Date { get; set; }

        [XmlElement("currency")]
        public List<CurrencyRate> Currencies { get; set; }
    }

}
