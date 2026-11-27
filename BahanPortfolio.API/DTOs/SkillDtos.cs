using System.ComponentModel.DataAnnotations;

namespace BahanPortfolio.API.DTOs
{
	public class SkillDtos
	{
		public record SkillCategoryDto(int Id, string Category, string Technologies, int DisplayOrder, bool IsActive);

		public class UpsertSkillCategoryDto
		{
			[Required(ErrorMessage = "Category name is required.")]
			[MaxLength(100)]
			public string Category { get; set; } = string.Empty;

			[Required(ErrorMessage = "Technologies list is required.")]
			[MaxLength(500)]
			public string Technologies { get; set; } = string.Empty;

			public int DisplayOrder { get; set; }

			public bool IsActive { get; set; } = true;
		}
	}
}
