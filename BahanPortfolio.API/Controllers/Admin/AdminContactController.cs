using BahanPortfolio.API.Data;
using BahanPortfolio.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BahanPortfolio.API.Controllers.Admin
{
	[ApiController]
	[Route("api/admin/contact")]
	[Authorize(Roles = "Admin")]
	public class AdminContactController : ControllerBase
	{
		private readonly PortfolioDbContext _context;

		public AdminContactController(
			PortfolioDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<ContactMessage>>> GetMessages()
		{
			var messages = await _context.ContactMessages
				.OrderByDescending(m => m.CreatedAt)
				.ToListAsync();

			return Ok(messages);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<ContactMessage>> GetMessage(int id)
		{
			var message = await _context.ContactMessages
				.FirstOrDefaultAsync(m => m.Id == id);

			if (message == null)
			{
				return NotFound(new
				{
					message = "Contact message not found."
				});
			}

			return Ok(message);
		}

		[HttpPatch("{id}/read")]
		public async Task<IActionResult> MarkAsRead(int id)
		{
			var message = await _context.ContactMessages
				.FirstOrDefaultAsync(x => x.Id == id);

			if (message == null)
			{
				return NotFound(new
				{
					message = "Contact message not found."
				});
			}

			message.IsRead = true;

			await _context.SaveChangesAsync();

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteMessage(int id)
		{
			var message = await _context.ContactMessages
				.FirstOrDefaultAsync(x => x.Id == id);

			if (message == null)
			{
				return NotFound(new
				{
					message = "Contact message not found."
				});
			}

			_context.ContactMessages.Remove(message);

			await _context.SaveChangesAsync();

			return Ok(new
			{
				message = "Contact message has been deleted successfully."
			});
		}
	}
}
