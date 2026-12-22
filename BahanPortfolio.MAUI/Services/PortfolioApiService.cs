using BahanPortfolio.MAUI.Helpers;
using BahanPortfolio.MAUI.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace BahanPortfolio.MAUI.Services;

public class PortfolioApiService
{
	private readonly HttpClient _httpClient;
	private readonly JsonSerializerOptions _jsonOptions;

	public PortfolioApiService(HttpClient httpClient)
	{
		_httpClient = httpClient;
		_jsonOptions = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		};
	}

	public async Task<Settings?> GetPublicSettingsAsync(CancellationToken cancellationToken = default)
	{
		var url = ApiEndpoints.BuildUrl(ApiEndpoints.Settings);
		return await _httpClient.GetFromJsonAsync<Settings>(url, _jsonOptions, cancellationToken);
	}

	public async Task<List<Skill>> GetPublicSkillsAsync(CancellationToken cancellationToken = default)
	{
		var url = ApiEndpoints.BuildUrl(ApiEndpoints.Skills);
		var skills = await _httpClient.GetFromJsonAsync<List<Skill>>(url, _jsonOptions, cancellationToken);
		return skills?
			.Where(s => s.IsActive)
			.OrderBy(s => s.DisplayOrder)
			.ToList() ?? [];
	}

	public async Task<List<Project>> GetProjectsAsync(CancellationToken cancellationToken = default)
	{
		var url = ApiEndpoints.BuildUrl(ApiEndpoints.Projects);
		var projects = await _httpClient.GetFromJsonAsync<List<Project>>(url, _jsonOptions, cancellationToken);
		return projects?
			.Where(p => p.IsVisible)
			.OrderBy(p => p.DisplayOrder)
			.ToList() ?? [];
	}

	public async Task<Project?> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		var url = ApiEndpoints.BuildUrl(ApiEndpoints.ProjectById(id));
		using var response = await _httpClient.GetAsync(url, cancellationToken);

		if (response.StatusCode == HttpStatusCode.NotFound)
			return null;

		response.EnsureSuccessStatusCode();
		return await response.Content.ReadFromJsonAsync<Project>(_jsonOptions, cancellationToken);
	}

	public async Task<bool> SendContactMessageAsync(ContactRequest request, CancellationToken cancellationToken = default)
	{
		var url = ApiEndpoints.BuildUrl(ApiEndpoints.Contact);
		using var response = await _httpClient.PostAsJsonAsync(url, request, _jsonOptions, cancellationToken);
		response.EnsureSuccessStatusCode();
		return true;
	}
}