using IIS_library.DTO;
using IIS_library.Models;
using IIS_projekt.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IIS_projekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IisprojektBazaFinalContext _context = new IisprojektBazaFinalContext();
        private readonly IConfiguration _configuration;

        public AuthController(IisprojektBazaFinalContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto rInformation)
        {
            var user = new User
            {
                Username = rInformation.Username,
                Password = rInformation.Password,
                RoleId = 1
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok("User registered.");
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] UserRegisterDto lInformation)
        {

            if (string.IsNullOrEmpty(lInformation.Username) || string.IsNullOrEmpty(lInformation.Password))
            {
                return BadRequest("Login information missing.");
            }

            var user = await _context.Users
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.Username == lInformation.Username && a.Password == lInformation.Password);

            if (user == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            var secureKey = _configuration["JWT:SecureKey"];
            var serializedToken = JwtTokenProvider.CreateToken(secureKey, 30);

            return Ok(serializedToken);
        }
    }
}
