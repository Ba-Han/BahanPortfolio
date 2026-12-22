using System.Globalization;

namespace BahanPortfolio.MAUI.Helpers;

public class ProjectImageUrlConverter : IValueConverter
{
	private static readonly HttpClient _httpClient = CreateHttpClient();

	private static HttpClient CreateHttpClient()
	{
#if DEBUG && ANDROID
		var handler = new HttpClientHandler
		{
			ServerCertificateCustomValidationCallback = (_, _, _, _) => true
		};
		return new HttpClient(handler);
#else
		return new HttpClient();
#endif
	}

	public object? Convert(
		object? value,
		Type targetType,
		object? parameter,
		CultureInfo culture)
	{
		if (value is not string imageUrl ||
			string.IsNullOrWhiteSpace(imageUrl))
		{
			return null;
		}

		var resolvedUrl = UrlHelper.ResolveAssetUrl(imageUrl);

		if (string.IsNullOrWhiteSpace(resolvedUrl))
			return null;

		if (resolvedUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			return ImageSource.FromStream(async token =>
			{
				var bytes = await _httpClient.GetByteArrayAsync(resolvedUrl, token);
				return new MemoryStream(bytes);
			});
		}

		return ImageSource.FromUri(new Uri(resolvedUrl));
	}

	public object? ConvertBack(
		object? value,
		Type targetType,
		object? parameter,
		CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}