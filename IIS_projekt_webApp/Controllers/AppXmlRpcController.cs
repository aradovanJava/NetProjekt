using Microsoft.AspNetCore.Mvc;

namespace IIS_projekt_webApp.Controllers
{
    public class AppXmlRpcController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string urlAPI;
        public AppXmlRpcController(IConfiguration configuration, IHttpClientFactory clientFactory)
        {
            _configuration = configuration;
            _httpClientFactory = clientFactory;
            urlAPI = _configuration["IIS_projektAPIurl"];
        }

        private string ApiUrl;
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetTemperature(string city)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(urlAPI + string.Format("/api/XmlRpcDhmz/GetTemperatures/{0}", city));

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<string>>();
                    if (result[0].Contains("No matching"))
                        ViewBag.Error = result[0];
                    else
                        ViewBag.Results = result;
                }
            }
            catch (Exception e)
            {
                ViewBag.Error = e.Message;
            }

            return View(nameof(Index));
        }
    }
}
