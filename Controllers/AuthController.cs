using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Support_Ticket_Management_Api.Models;

namespace Support_Ticket_Management_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        #region Configuration Fields

        private readonly StmApiContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(StmApiContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        #endregion

        #region AuthenticateUser
        // 🔑 Generate Token with Role & Expiry from appsettings.json
        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new Claim("id", user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim("RoleId", user.RoleId.ToString()) // store RoleId as custom claim
        };

            // If you want to use [Authorize(Roles="Admin")], then add RoleName also:
            if (user.Role != null)
            {
                claims.Add(new Claim(ClaimTypes.Role, user.Role.Name));
            }

            var expiryMinutes = Convert.ToDouble(jwtSettings["TokenExpiryMinutes"]);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        #endregion

        #region Login
        [AllowAnonymous]
        // LOGIN API
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] UserLogin loginUser)
        {
            var user = await _context.Users
                       .Include(u => u.Role)
                       .FirstOrDefaultAsync(u => u.Email == loginUser.Email);

                if (user == null || user.Password != loginUser.Password)
                {
                    return Unauthorized(new { message = "Invalid username or password" });
                }

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token,
                user = new
                {
                    user.Id,
                    user.Name,
                    user.Email,
                    user.RoleId
                    //RoleName = user.Role?.RoleName
                }
            });
        }

        #endregion
    }
}
