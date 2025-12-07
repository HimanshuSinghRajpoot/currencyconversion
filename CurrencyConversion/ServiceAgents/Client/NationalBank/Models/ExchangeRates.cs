namespace CurrencyConversion.ServiceAgents.Client.NationalBank.Models
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot("exchangerates")]
    public class ExchangeRates
    {
        [XmlAttribute("type")]
        public string Type { get; set; }

        [XmlAttribute("author")]
        public string Author { get; set; }

        [XmlAttribute("refcur")]
        public string ReferenceCurrency { get; set; }

        [XmlAttribute("refamt")]
        public decimal ReferenceAmount { get; set; }

        [XmlElement("dailyrates")]
        public DailyRates DailyRates { get; set; }
    }





}
