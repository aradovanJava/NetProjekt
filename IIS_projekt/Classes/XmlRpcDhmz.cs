using IIS_projekt.Interfaces;
using System.Xml.Linq;

namespace IIS_projekt.Classes
{
    public class XmlRpcDhmz : IXmlRpcDhmz
    {
        private const string DHMZ = "https://vrijeme.hr/hrvatska_n.xml";

        private readonly IHttpClientFactory _httpClientFactory;

        public XmlRpcDhmz(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<string>> GetTemperature(string city)
        {
            var client = _httpClientFactory.CreateClient();
            var response = client.GetStreamAsync(DHMZ).Result;

            var xmlDoc = XDocument.Load(response);

            var matches =
                from g in xmlDoc.Descendants("Grad")
                let name = (string?)g.Element("GradIme") ?? ""
                let temp = (string?)g.Descendants("Temp").FirstOrDefault() ?? ""
                where !string.IsNullOrWhiteSpace(name)
                      && name.Contains(city, StringComparison.OrdinalIgnoreCase)
                select $"{name}: {temp} °C";

            var list = matches.Distinct().OrderBy(x => x).ToList();
            if (list.Count == 0)
            {
                list.Add("No matching cities found.");
            }

            return list;
        }
    }
}
