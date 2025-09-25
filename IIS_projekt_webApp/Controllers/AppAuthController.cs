using IIS_library.DTO;
using IIS_library.Models;
using Microsoft.AspNetCore.Mvc;

namespace IIS_projekt_webApp.Controllers
{
    public class AppAuthController : Controller
    {
        private readonly IisprojektBazaFinalContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private string urlAPI;
        private const int jwtTime = 30; //minutes

        public AppAuthController(IisprojektBazaFinalContext context, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            urlAPI = urlAPI = _configuration["IIS_projektAPIurl"];
        }

        public IActionResult Login()
        {
            return View();
        }        

        [HttpPost]
        public async Task<IActionResult> Login (UserRegisterDto lInformation)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var httpResponse = await httpClient.PostAsJsonAsync(urlAPI + "/api/Auth/Login", lInformation);

                if (httpResponse.IsSuccessStatusCode)
                {
                    var apiLoginResponse = await httpResponse.Content.ReadAsStringAsync();

                    Response.Cookies.Append("jwtToken", apiLoginResponse, new CookieOptions
                    {
                        HttpOnly = true,
                        Expires = DateTimeOffset.Now.AddMinutes(jwtTime)
                    });

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "An error occurred during login. Please try again.");
                return View();
            }
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(UserRegisterDto rInformation)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var httpResponse = await httpClient.PostAsJsonAsync(urlAPI + "/api/Auth/Register", rInformation);

                if (httpResponse.IsSuccessStatusCode)
                {
                    return RedirectToAction("Login");
                }

                ModelState.AddModelError(string.Empty, "Registration failed. Invalid username or password.");
                return View();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "An error occurred during registration. Please try again.");
                return View();
            }
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwtToken");
            return RedirectToAction("Index", "Home");
        }
    }
}
