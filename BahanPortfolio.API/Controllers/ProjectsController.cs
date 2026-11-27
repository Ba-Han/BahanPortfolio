using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BahanPortfolio.API.Data;
using BahanPortfolio.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BahanPortfolio.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProjectsController : ControllerBase
	{
		private readonly PortfolioDbContext _context;

		public ProjectsController(PortfolioDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<Project>>> GetProjects()
		{
			var projects = await _context.Projects
				.Where(p => p.IsVisible)
				.OrderBy(p => p.DisplayOrder)
				.ToListAsync();

			return Ok(projects);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<Project>> GetProjects(int id)
		{
			var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id && p.IsVisible);

			if (project == null)
			{
				return NotFound();
			}

			return Ok(project);
		}
	}
}
