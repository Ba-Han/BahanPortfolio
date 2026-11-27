using BahanPortfolio.API.Data;
using BahanPortfolio.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static BahanPortfolio.API.DTOs.SkillDtos;

namespace BahanPortfolio.API.Controllers.Admin
{
	[Authorize(Roles = "Admin")]
	[Route("api/[controller]")]
	[ApiController]
	public class AdminSkillsController : ControllerBase
	{
		private readonly PortfolioDbContext _context;

		public AdminSkillsController(PortfolioDbContext context)
		{
			_context = context;
		}

		// ADMIN GET ALL
		[HttpGet("admin")]
		public async Task<ActionResult<IEnumerable<SkillCategoryDto>>> GetAllSkillsForAdmin()
		{
			var skills = await _context.SkillCategories
				.AsNoTracking()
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

		// ADMIN POST (Create New Skill Card)
		[HttpPost("admin")]
		[Authorize]
		public async Task<ActionResult<SkillCategoryDto>> CreateSkill([FromBody] UpsertSkillCategoryDto dto)
		{
			var skill = new SkillCategory
			{
				Category = dto.Category.Trim(),
				Technologies = dto.Technologies.Trim(),
				DisplayOrder = dto.DisplayOrder,
				IsActive = dto.IsActive,
				UpdatedAt = DateTime.UtcNow
			};

			_context.SkillCategories.Add(skill);
			await _context.SaveChangesAsync();

			var result = new SkillCategoryDto(
				skill.Id,
				skill.Category,
				skill.Technologies,
				skill.DisplayOrder,
				skill.IsActive);

			return CreatedAtAction(nameof(GetAllSkillsForAdmin), new { id = skill.Id }, result);
		}

		// ADMIN PUT (Update Existing Skill Card)
		[HttpPatch("admin/{id}")]
		public async Task<IActionResult> UpdateSkill(int id, [FromBody] UpsertSkillCategoryDto dto)
		{
			var skill = await _context.SkillCategories.FindAsync(id);
			if (skill is null)
				return NotFound(new { message = $"Skill category with ID {id} not found." });

			skill.Category = dto.Category.Trim();
			skill.Technologies = dto.Technologies.Trim();
			skill.DisplayOrder = dto.DisplayOrder;
			skill.IsActive = dto.IsActive;
			skill.UpdatedAt = DateTime.UtcNow;

			await _context.SaveChangesAsync();
			return NoContent();
		}

		// ADMIN DELETE (Remove Skill Card)
		[HttpDelete("admin/{id}")]
		public async Task<IActionResult> DeleteSkill(int id)
		{
			var skill = await _context.SkillCategories.FindAsync(id);
			if (skill is null)
				return NotFound(new { message = $"Skill category with ID {id} not found." });

			_context.SkillCategories.Remove(skill);
			await _context.SaveChangesAsync();
			return NoContent();
		}
	}
}
