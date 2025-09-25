using IIS_projekt.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IIS_projekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoapController : ControllerBase
    {
        private readonly IItemSoap _itemSoap;

        public SoapController(IItemSoap itemSoap)
        {
            _itemSoap = itemSoap;
        }

        [HttpGet("SearchItems")]
        public async Task<IActionResult> SearchItems(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
                return BadRequest("Enter term.");
            }

            var filteredXml = await _itemSoap.SearchItemsAsync(term);

            if (string.IsNullOrEmpty(filteredXml))
            {
                return NotFound("No results found.");
            }

            return Content(filteredXml, "application/xml");
        }
    }
}
