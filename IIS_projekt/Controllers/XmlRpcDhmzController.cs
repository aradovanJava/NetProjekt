using IIS_projekt.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IIS_projekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class XmlRpcDhmzController : ControllerBase
    {
        private readonly IXmlRpcDhmz _xmlWeatherService;
        public XmlRpcDhmzController(IXmlRpcDhmz xmlWeatherService)
        {
            _xmlWeatherService = xmlWeatherService;
        }

        [HttpGet("GetTemperatures/{city}")]
        public async Task<IActionResult> GetTemperatures(string city)
        {
            var temperatures = await _xmlWeatherService.GetTemperature(city);
            return Ok(temperatures);
        }
    }
}
