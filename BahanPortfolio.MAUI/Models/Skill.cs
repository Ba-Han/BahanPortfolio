namespace BahanPortfolio.MAUI.Models;

public class Skill
{
	public int Id { get; set; }
	public string Category { get; set; } = string.Empty;
	public string Technologies { get; set; } = string.Empty;
	public int DisplayOrder { get; set; }
	public bool IsActive { get; set; }

	// Computed property for XAML pill/tag binding (ignored by JSON deserialization)
	public List<string> TechnologyList => string.IsNullOrWhiteSpace(Technologies)
		? []
		: Technologies
			.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.ToList();
}