using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StoreFlow.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(UserManager<IdentityUser> userManager, AppDbContext context, IConfiguration config)
        {
            _userManager = userManager;
            _context = context;
            _config = config;
        }

        public record AuthRequest(string Email, string Password);
        public record ProfileDto(string Email, string FirstName, string LastName, string? Phone, string? Address);

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] AuthRequest req)
        {
            var user = new IdentityUser { UserName = req.Email, Email = req.Email, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, req.Password);
            if (!result.Succeeded) return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(user, "User");
            _context.Customers.Add(new CustomerEntity
            {
                UserId = user.Id,
                FirstName = req.Email.Split('@')[0],
                LastName = "Customer",
                Email = req.Email
            });
            await _context.SaveChangesAsync();
            return Ok(new { message = "Registration successful." });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthRequest req)
        {
            var user = await _userManager.FindByEmailAsync(req.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, req.Password))
                return Unauthorized(new { message = "Invalid email or password." });

            var roles = await _userManager.GetRolesAsync(user);
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Email, user.Email ?? req.Email),
                new(ClaimTypes.Name, user.Email ?? req.Email)
            };
            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));
            claims.AddRange((await _userManager.GetClaimsAsync(user)).Where(c => c.Type == "display_name"));

            var secret = _config["JwtSettings:Key"];
            if (string.IsNullOrWhiteSpace(secret))
                secret = "DesignTimeFallbackKey_SetRealKeyInUserSecrets_32Chars!";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            // changing to 5 for testing
            var mins = int.TryParse(_config["JwtSettings:DurationMinutes"], out var m) ? m : 5;

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(mins),
                signingCredentials: creds);

            return Ok(new { accessToken = new JwtSecurityTokenHandler().WriteToken(token) });
        }

        [HttpGet("profile")]
        public async Task<ActionResult<ProfileDto>> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? string.Empty;
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == userId || c.Email == email);
            if (customer == null)
            {
                customer = new CustomerEntity { UserId = userId, FirstName = email.Split('@')[0], LastName = "Customer", Email = email };
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
            }
            return Ok(new ProfileDto(customer.Email, customer.FirstName, customer.LastName, customer.Phone, customer.Address));
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] ProfileDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? dto.Email;
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == userId || c.Email == email);
            if (customer == null)
            {
                customer = new CustomerEntity { UserId = userId, Email = email };
                _context.Customers.Add(customer);
            }
            customer.UserId = userId;
            customer.FirstName = dto.FirstName;
            customer.LastName = dto.LastName;
            customer.Phone = dto.Phone;
            customer.Address = dto.Address;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
