using BahanPortfolio.API.Data;
using BahanPortfolio.API.DTOs;
using BahanPortfolio.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BahanPortfolio.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ContactController : ControllerBase
	{

		private readonly PortfolioDbContext _context;

		public ContactController(PortfolioDbContext context)
		{
			_context = context;
		}

		[HttpPost]
		public async Task<IActionResult> CreateContactMessage(
			[FromBody] CreateContactMessageDto request)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			if (string.IsNullOrWhiteSpace(request.Name) ||
				string.IsNullOrWhiteSpace(request.Email) ||
				string.IsNullOrWhiteSpace(request.Subject) ||
				string.IsNullOrWhiteSpace(request.Message))
			{
				return BadRequest(new
				{
					message = "All fields are required."
				});
			}

			var contactMessage = new ContactMessage
			{
				Name = request.Name.Trim(),
				Email = request.Email.Trim(),
				Phone = request.Phone,
				Subject = request.Subject.Trim(),
				Message = request.Message.Trim(),
				CreatedAt = DateTime.UtcNow,
				IsRead = false
			};

			_context.ContactMessages.Add(contactMessage);

			await _context.SaveChangesAsync();

			return Ok(new
			{
				message = "Your message has been sent successfully."
			});
		}
	}
}
