namespace BahanPortfolio.MAUI.Models;

public class Project
{
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public string? Challenge { get; set; }
	public string? Solution { get; set; }
	public string? ImageUrl { get; set; }
	public string? ProjectUrl { get; set; }
	public string? GithubUrl { get; set; }
	public string? Technologies { get; set; }
	public int DisplayOrder { get; set; }
	public bool IsVisible { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public int? StartYear { get; set; }
	public int? EndYear { get; set; }

	public IReadOnlyList<string> TechnologyItems =>
		string.IsNullOrWhiteSpace(Technologies)
			? []
			: Technologies.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

	public string PeriodText =>
		StartYear is null
			? string.Empty
			: EndYear is null
				? $"{StartYear} - Present"
				: $"{StartYear} - {EndYear}";
}