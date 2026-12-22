namespace BahanPortfolio.MAUI.Helpers;

public static class ApiEndpoints
{
	public static string BaseUrl
	{
		get
		{
#if ANDROID
            // Android emulator accesses host localhost via 10.0.2.2
            return "https://10.0.2.2:7260/api";
#else
			return "https://localhost:7260/api";
#endif
		}
	}

	public const string Settings = "settings";
	public const string Projects = "projects";
	public const string Skills = "skills";
	public const string Contact = "contact";
	public static string ProjectById(int id) => $"{Projects}/{id}";

	public static string BuildUrl(string relativeEndpoint)
	{
		var baseTrimmed = BaseUrl.TrimEnd('/');
		var endpointTrimmed = relativeEndpoint.TrimStart('/');
		return $"{baseTrimmed}/{endpointTrimmed}";
	}
}