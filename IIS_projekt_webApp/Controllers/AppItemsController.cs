using IIS_library.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace IIS_projekt_webApp.Controllers
{
    public class AppItemsController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IisprojektBazaFinalContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly string urlAPI;

        public AppItemsController(IWebHostEnvironment webHostEnvironment, IisprojektBazaFinalContext context, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _webHostEnvironment = webHostEnvironment;
            _context = context;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            urlAPI= _configuration["IIS_projektAPIurl"]; 
        }

        public async Task<IActionResult> Index()
        {

                var httpClient = _httpClientFactory.CreateClient();
                var httpResponse = await httpClient.GetAsync(urlAPI + "/api/Items/GetAllItems");

                if (httpResponse.IsSuccessStatusCode)
                {
                    var info = await httpResponse.Content.ReadFromJsonAsync<IEnumerable<Item>>();
                    return View(nameof(Index), info);
                }

                return View(new List<Item>());
        }

        public async Task<IActionResult> ItemInfo(int id)
        {

            var httpClient = _httpClientFactory.CreateClient();
            var httpResponse = await httpClient.GetAsync(urlAPI + $"/api/Items/GetItemById?id={id}");

            if (httpResponse.IsSuccessStatusCode)
            {
                var info = await httpResponse.Content.ReadFromJsonAsync<Item>();
                return View(info);
            }

            return NotFound();
        }

        public async Task<IActionResult> EditItem(int id)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var httpResponse = await httpClient.GetAsync(urlAPI + $"/api/Items/GetItemById?id={id}");
            if (httpResponse.IsSuccessStatusCode)
            {
                var info = await httpResponse.Content.ReadFromJsonAsync<Item>();
                return View(info);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> EditItem(Item item)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var httpResponse = await httpClient.PutAsJsonAsync(urlAPI + "/api/Items/UpdateItem", item);
            
            if (httpResponse.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var httpResponse = await httpClient.GetAsync(urlAPI + $"/api/Items/GetItemById?id={id}");

            if (httpResponse.IsSuccessStatusCode)
            {
                var info = await httpResponse.Content.ReadFromJsonAsync<Item>();
                return View(info);
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var httpResponse = await httpClient.DeleteAsync(urlAPI + $"/api/Items/DeleteItem?id={id}");

            if (httpResponse.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            return NotFound();
        }

        //XSD validacija
        public IActionResult XmlUpload()
        {
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> UploadWithXsd(IFormFile xmlFile)
        {
            if (xmlFile == null || xmlFile.Length == 0)
            {
                ModelState.AddModelError("", "Select XML file.");
                return View(nameof(XmlUpload));
            }

            var xsdPath = Path.Combine(_webHostEnvironment.ContentRootPath, "..",
                "IIS_library",
                "XmlFiles",
                "Xsd.xml");
            if (!System.IO.File.Exists(xsdPath))
            {
                ModelState.AddModelError("", "XSD not found.");
                return View(nameof(XmlUpload));
            }

            var client = _httpClientFactory.CreateClient();
            using var form = new MultipartFormDataContent();

            await using var xmlStream = xmlFile.OpenReadStream();
            var xmlContent = new StreamContent(xmlStream);
            xmlContent.Headers.ContentType = new MediaTypeHeaderValue("application/xml");
            form.Add(xmlContent, "xmlFile", xmlFile.FileName);

            await using var xsdStream = System.IO.File.OpenRead(xsdPath);
            var xsdContent = new StreamContent(xsdStream);
            xsdContent.Headers.ContentType = new MediaTypeHeaderValue("application/xml");
            form.Add(xsdContent, "xsdFile", "Xsd.xml");

            var response = await client.PostAsync(urlAPI + "/api/Items/ValidateXmlWithXsd", form);

            if (response.IsSuccessStatusCode)
            {
                ViewBag.Message = "Validation successful.";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"Upload failed: {error}");
            }

            return View(nameof(XmlUpload));
        }

        //RNG validacija
        [HttpPost]
        public async Task<IActionResult> UploadWithRng(IFormFile xmlFile)
        {
            if (xmlFile == null || xmlFile.Length == 0)
            {
                ModelState.AddModelError("", "Select XML file.");
                return View(nameof(XmlUpload));
            }

            var rngPath = Path.Combine(_webHostEnvironment.ContentRootPath, "..", "IIS_library", "XmlFiles", "Rng.xml");

            if (!System.IO.File.Exists(rngPath))
            {
                ModelState.AddModelError("", "RNG not found.");
                return View(nameof(XmlUpload));
            }

            var client = _httpClientFactory.CreateClient();
            using var form = new MultipartFormDataContent();

            await using var xmlStream = xmlFile.OpenReadStream();
            var xmlContent = new StreamContent(xmlStream);
            xmlContent.Headers.ContentType = new MediaTypeHeaderValue("application/xml");
            form.Add(xmlContent, "xmlFile", xmlFile.FileName);

            await using var rngStream = System.IO.File.OpenRead(rngPath);
            var rngContent = new StreamContent(rngStream);
            rngContent.Headers.ContentType = new MediaTypeHeaderValue("application/xml");
            form.Add(rngContent, "rngFile", "Rng.xml");

            var response = await client.PostAsync(urlAPI + "/api/Items/ValidateXmlWithRng", form);

            if (response.IsSuccessStatusCode)
            {
                ViewBag.Message = "validation successful.";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"Upload failed: {error}");
            }

            return View(nameof(XmlUpload));
        }

        //SOAP
        public IActionResult SoapFilter()
        {
            return View();
        }


        //SOAP
        [HttpPost]
        public async Task<IActionResult> SoapFilter(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
                ViewBag.Error = "Term field cannot be empty.";
                return View();
            }

            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(urlAPI + string.Format("/api/Soap/SearchItems?term={0}", term));

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    ViewBag.Result = result;
                }
                else
                {
                    ViewBag.Error = $"No data found.";
                }
            }
            catch (Exception ex)
            {
                var error = ex.Message;
                ViewBag.Error = $"Filter failed: {error}";
            }

            return View();
        }
    }
}
