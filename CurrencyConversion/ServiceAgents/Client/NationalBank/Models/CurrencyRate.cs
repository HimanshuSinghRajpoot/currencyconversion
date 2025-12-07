using System.Xml.Serialization;

namespace CurrencyConversion.ServiceAgents.Client.NationalBank.Models
{

    public class CurrencyRate
    {
        [XmlAttribute("code")]
        public string Code { get; set; }

        [XmlAttribute("desc")]
        public string Description { get; set; }

        [XmlAttribute("rate")]
        public string Rate { get; set; }

    }
}
