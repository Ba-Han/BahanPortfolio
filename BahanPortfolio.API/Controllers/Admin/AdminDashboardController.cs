using BahanPortfolio.API.Data;
using BahanPortfolio.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BahanPortfolio.API.Controllers.Admin
{
	[Route("api/admin/dashboard")]
	[ApiController]
	[Authorize(Roles = "Admin")]
	public class AdminDashboardController : ControllerBase
	{
		private readonly PortfolioDbContext _context;

		public AdminDashboardController(PortfolioDbContext context)
		{
			_context = context;
		}

		[HttpGet("stats")]
		public async Task<ActionResult<DashboardStatsResponse>> GetStats()
		{
			var stats = new DashboardStatsResponse
			{
				TotalProjects = await _context.Projects.CountAsync(),

				VisibleProjects = await _context.Projects.CountAsync(p => p.IsVisible),

				TotalMessages = await _context.ContactMessages.CountAsync(),

				UnreadMessages = await _context.ContactMessages.CountAsync(m => !m.IsRead)
			};

			return Ok(stats);
		}
	}
}
