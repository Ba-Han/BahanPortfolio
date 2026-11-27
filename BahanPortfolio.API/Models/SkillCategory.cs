using System.ComponentModel.DataAnnotations;

namespace BahanPortfolio.API.Models
{
	public class SkillCategory
	{
		public int Id { get; set; }

		[Required]
		[MaxLength(100)]
		public string Category { get; set; } = string.Empty;

		[Required]
		[MaxLength(500)]
		public string Technologies { get; set; } = string.Empty;

		public int DisplayOrder { get; set; }

		public bool IsActive { get; set; } = true;

		public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
	}
}
