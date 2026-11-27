using System.ComponentModel.DataAnnotations;

namespace BahanPortfolio.API.DTOs
{
	public class CreateContactMessageDto
	{
		[Required]
		[MaxLength(100)]
		public string Name { get; set; } = string.Empty;

		[Required]
		[EmailAddress]
		[MaxLength(200)]
		public string Email { get; set; } = string.Empty;

		[MaxLength(30)]
		public string? Phone { get; set; }

		[Required]
		[MaxLength(400)]
		public string Subject { get; set; } = string.Empty;

		[Required]
		[MaxLength(8000)]
		public string Message { get; set; } = string.Empty;
	}
}
