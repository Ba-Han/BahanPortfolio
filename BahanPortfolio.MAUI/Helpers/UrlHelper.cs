
namespace BahanPortfolio.MAUI.Helpers;

public static class UrlHelper
{
	public static string ApiRootUrl
	{
		get
		{
#if ANDROID
			return "http://10.0.2.2:5209";
#else
            return "https://localhost:7260";
#endif
		}
	}

	public static string ResolveAssetUrl(string? relativeOrAbsoluteUrl)
	{
		if (string.IsNullOrWhiteSpace(relativeOrAbsoluteUrl))
			return string.Empty;

		var trimmed = relativeOrAbsoluteUrl.Trim();

#if ANDROID
		// Convert the local development HTTPS URL to HTTP.
		if (trimmed.StartsWith(
			"https://localhost:7260",
			StringComparison.OrdinalIgnoreCase))
		{
			return trimmed.Replace(
				"https://localhost:7260",
				"http://10.0.2.2:5209",
				StringComparison.OrdinalIgnoreCase);
		}

		// Convert existing local HTTP URLs.
		if (trimmed.StartsWith(
			"http://localhost:5209",
			StringComparison.OrdinalIgnoreCase))
		{
			return trimmed.Replace(
				"http://localhost:5209",
				"http://10.0.2.2:5209",
				StringComparison.OrdinalIgnoreCase);
		}
#endif

		if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
			trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			return trimmed;
		}

		var normalizedPath = trimmed.StartsWith('/')
			? trimmed
			: $"/{trimmed}";

		return $"{ApiRootUrl.TrimEnd('/')}{normalizedPath}";
	}
}
