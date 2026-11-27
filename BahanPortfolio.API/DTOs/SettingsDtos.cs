using System.ComponentModel.DataAnnotations;

namespace BahanPortfolio.API.DTOs
{
	public class SettingsDtos
	{
		public class SettingsResponseDto
		{
			public int Id { get; set; }
			public string EyebrowTitle { get; set; } = string.Empty;
			public string FullName { get; set; } = string.Empty;
			public string HeroHeadline { get; set; } = string.Empty;
			public string HeroDescription { get; set; } = string.Empty;
			public string? CvUrl { get; set; }
			public string? ProfileImageUrl { get; set; }
			public string TechnicalDisplayList { get; set; } = string.Empty;
			public string FooterCopyrightText { get; set; } = string.Empty;
			public string Email { get; set; } = string.Empty;
			public string? GithubUrl { get; set; }
			public string? LinkedInUrl { get; set; }
			public bool IsActive { get; set; }
			public DateTime UpdatedAt { get; set; }
		}

		public class UpdateSettingsRequestDto
		{
			[Required]
			[MaxLength(100)]
			public string EyebrowTitle { get; set; } = string.Empty;

			[Required]
			[MaxLength(150)]
			public string FullName { get; set; } = string.Empty;

			[Required]
			[MaxLength(250)]
			public string HeroHeadline { get; set; } = string.Empty;

			[Required]
			[MaxLength(1000)]
			public string HeroDescription { get; set; } = string.Empty;

			[MaxLength(500)]
			public string TechnicalDisplayList { get; set; } = string.Empty;

			[MaxLength(250)]
			public string FooterCopyrightText { get; set; } = string.Empty;

			[Required]
			[EmailAddress]
			[MaxLength(150)]
			public string Email { get; set; } = string.Empty;

			[Url]
			[MaxLength(300)]
			public string? GithubUrl { get; set; }

			[Url]
			[MaxLength(300)]
			public string? LinkedInUrl { get; set; }

			public bool IsActive { get; set; } = true;
			public IFormFile? CvFile { get; set; }
			public IFormFile? ProfileImageFile { get; set; }
			public bool RemoveCv { get; set; } = false;
			public bool RemoveProfileImage { get; set; } = false;
		}
	}
}
