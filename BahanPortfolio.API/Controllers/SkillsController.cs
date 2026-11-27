using BahanPortfolio.API.Data;
using BahanPortfolio.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static BahanPortfolio.API.DTOs.SkillDtos;

namespace BahanPortfolio.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class SkillsController : ControllerBase
	{
		private readonly PortfolioDbContext _context;

		public SkillsController(PortfolioDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<SkillCategoryDto>>> GetPublicSkills()
		{
			var skills = await _context.SkillCategories
				.AsNoTracking()
				.Where(s => s.IsActive)
				.OrderBy(s => s.DisplayOrder)
				.Select(s => new SkillCategoryDto(
					s.Id,
					s.Category,
					s.Technologies,
					s.DisplayOrder,
					s.IsActive))
				.ToListAsync();

			return Ok(skills);
		}
	}
}
