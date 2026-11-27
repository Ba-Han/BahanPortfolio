using BahanPortfolio.API.Data;
using BahanPortfolio.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static BahanPortfolio.API.DTOs.SettingsDtos;

namespace BahanPortfolio.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class SettingsController : ControllerBase
	{
		private readonly PortfolioDbContext _context;

		public SettingsController(PortfolioDbContext context)
		{
			_context = context;
		}

		// GET: /api/settings
		[HttpGet]
		public async Task<ActionResult<SettingsResponseDto>> GetPublicSettings()
		{
			var settings = await _context.Settings
				.AsNoTracking()
				.Where(s => s.IsActive)
				.OrderByDescending(s => s.UpdatedAt)
				.Select(s => new SettingsResponseDto
				{
					Id = s.Id,
					EyebrowTitle = s.EyebrowTitle,
					FullName = s.FullName,
					HeroHeadline = s.HeroHeadline,
					HeroDescription = s.HeroDescription,
					CvUrl = s.CvUrl,
					ProfileImageUrl = s.ProfileImageUrl,
					TechnicalDisplayList = s.TechnicalDisplayList,
					FooterCopyrightText = s.FooterCopyrightText,
					Email = s.Email,
					GithubUrl = s.GithubUrl,
					LinkedInUrl = s.LinkedInUrl,
					IsActive = s.IsActive,
					UpdatedAt = s.UpdatedAt
				})
				.FirstOrDefaultAsync();

			if (settings is null)
				return NotFound(new { message = "Active portfolio settings not found." });

			return Ok(settings);
		}
	}
}