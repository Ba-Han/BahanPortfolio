namespace BahanPortfolio.API.Models
{
	public class Settings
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
		public bool IsActive { get; set; } = true;
		public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
	}
}
