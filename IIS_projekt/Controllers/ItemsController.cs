using IIS_library;
using IIS_library.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IIS_projekt.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly IisprojektBazaFinalContext _context = new IisprojektBazaFinalContext();

        public ItemsController(IWebHostEnvironment env, IisprojektBazaFinalContext context)
        {
            _env = env;
            _context = context;
        }

        [HttpGet("GetItemById")]
        public async Task<ActionResult<Item>> GetItem(int id)
        {
            try
            {
                var item = await _context.Items.FindAsync(id);
                if (item == null)
                    return NotFound();

                return item;    
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("GetAllItems")]
        public async Task<ActionResult<IEnumerable<Item>>> GetItems()
        {
            try
            {
                return await _context.Items.ToListAsync();
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("UpdateItem")]
        public async Task<IActionResult> UpdateItem(Item item)
        {
            var findItem= await _context.Items.FindAsync(item.Id);
            if (findItem == null)
            {
                return NotFound("Not found.");
            }

            findItem.Title = item.Title;
            findItem.DisplayTitle = item.DisplayTitle;
            findItem.Likes = item.Likes;
            findItem.CommentsCount = item.CommentsCount;
            findItem.ShareCount = item.ShareCount;
            findItem.Price = item.Price;

            try
            {
                await _context.SaveChangesAsync();
                return Ok("Item updated.");
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("DeleteItem")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound("Not found.");
            }

            _context.Items.Remove(item);

            try
            {
                await _context.SaveChangesAsync();
                return Ok("Item deleted.");
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        //XSD validacija
        [HttpPost("ValidateXmlWithXsd")]
        public async Task<IActionResult> ValidateXml(IFormFile xmlFile)
        {
            if (xmlFile == null || xmlFile.Length == 0)
                return BadRequest("No XML file uploaded.");

            var tempXmlPath = Path.GetTempFileName();
            using (var stream = System.IO.File.Create(tempXmlPath))
            {
                xmlFile.CopyTo(stream);
            }

            var appPath = _env.ContentRootPath;
            var xsdPath = Path.Combine(appPath, "..", "IIS_library", "XmlFiles", "Xsd.xml");

            if (!System.IO.File.Exists(xsdPath))
                return NotFound("XSD schema not found.");

            var isValid = XmlValidators.XmlXsdValidator(tempXmlPath, xsdPath, out var errors);
            
            if (isValid)
            {
                var items = XmlDeserializer.DeserializeXml(tempXmlPath);

                await _context.AddRangeAsync(items);
                await _context.SaveChangesAsync();

                System.IO.File.Delete(tempXmlPath);

                return Ok("XML is valid. Data saved.");
            }                
            else
            {
                System.IO.File.Delete(tempXmlPath);

                return BadRequest($"XML is invalid:\n{errors}");
            }
        }

        //RNG validacija
        [HttpPost("ValidateXmlWithRng")]
        public async Task<IActionResult> ValidateXmlWithRng(IFormFile xmlFile)
        {
            if (xmlFile == null || xmlFile.Length == 0)
                return BadRequest("No XML file uploaded.");

            var tempXmlPath = Path.GetTempFileName();
            using (var stream = System.IO.File.Create(tempXmlPath))
            {
                xmlFile.CopyTo(stream);
            }

            var appPath = _env.ContentRootPath;
            var rngPath = Path.Combine(appPath, "..", "IIS_library", "XmlFiles", "Rng.xml");

            if (!System.IO.File.Exists(rngPath))
                return NotFound("RNG schema not found.");

            var isValid = XmlValidators.XmlRngValidator(tempXmlPath, rngPath, out var errors);

            if (isValid)
            {
                var items = XmlDeserializer.DeserializeXml(tempXmlPath);

                await _context.AddRangeAsync(items);
                await _context.SaveChangesAsync();

                System.IO.File.Delete(tempXmlPath);

                return Ok("XML is valid. Data saved.");
            }
            else
            {
                System.IO.File.Delete(tempXmlPath);

                return BadRequest($"XML is invalid:\n{errors}");
            }
        }
    }
}
