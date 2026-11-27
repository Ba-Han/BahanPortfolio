using BahanPortfolio.API.Models.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BahanPortfolio.API.Controllers.Admin
{
	[Route("api/auth")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly UserManager<IdentityUser> _userManager;
		private readonly IConfiguration _configuration;

		public AuthController(UserManager<IdentityUser> userManager, IConfiguration configuration)
		{
			_userManager = userManager;
			_configuration = configuration;
		}

		[HttpPost("login")]
		public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
		{
			var user = await _userManager.FindByNameAsync(request.Username);

			if (user == null)
			{
				return Unauthorized("Invalid username or password.");
			}

			var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);

			if (!passwordValid)
			{
				return Unauthorized("Invalid username or password.");
			}

			var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

			if (!isAdmin)
			{
				return Unauthorized("Invalid username or password.");
			}

			var token = await GenerateJwtToken(user);

			return Ok(token);
		}

		private async Task<LoginResponse> GenerateJwtToken(IdentityUser user)
		{
			var roles = await _userManager.GetRolesAsync(user);

			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, user.Id),
				new Claim(ClaimTypes.Name, user.UserName ?? string.Empty)
			};

			foreach (var role in roles)
			{
				claims.Add(new Claim(ClaimTypes.Role, role));
			}

			var key = _configuration["Jwt:Key"];

			var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!));

			var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

			var expirationMinutes = _configuration.GetValue<int>("Jwt:ExpirationMinutes");

			var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);

			var token = new JwtSecurityToken(
				issuer: _configuration["Jwt:Issuer"],
				audience: _configuration["Jwt:Audience"],
				claims: claims,
				expires: expiresAt,
				signingCredentials: credentials);

			var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

			return new LoginResponse
			{
				Token = tokenString,
				ExpiresAt = expiresAt
			};
		}
	}
}
