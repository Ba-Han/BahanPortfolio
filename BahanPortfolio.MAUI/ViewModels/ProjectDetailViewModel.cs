using BahanPortfolio.MAUI.Models;
using BahanPortfolio.MAUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IntelliJ.Lang.Annotations;
using System.Collections.ObjectModel;

namespace BahanPortfolio.MAUI.ViewModels;

public partial class ProjectDetailViewModel : ObservableObject, IQueryAttributable
{
	private readonly PortfolioApiService _apiService;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(FooterText))]
	private Settings? _siteSetting;
	private int _projectId;

	[ObservableProperty]
	private Project? _project;

	[ObservableProperty]
	private bool _isBusy;

	[ObservableProperty]
	private bool _isRefreshing;

	[ObservableProperty]
	private bool _notFound;

	[ObservableProperty]
	private string _errorMessage = string.Empty;

	[ObservableProperty]
	private bool _hasProject;

	public ObservableCollection<string> TechnologyList { get; } = [];

	public ProjectDetailViewModel(PortfolioApiService apiService)
	{
		_apiService = apiService;
	}

	public string FooterText
	{
		get
		{
			var name = !string.IsNullOrWhiteSpace(SiteSetting?.FullName)
				? SiteSetting.FullName.Trim()
				: "Ba Han";

			return !string.IsNullOrWhiteSpace(SiteSetting?.FooterCopyrightText)
				? $"© {SiteSetting.FooterCopyrightText.Trim()} {name}. All Rights Reserved."
				: $"© {DateTime.Now.Year} {name}. All Rights Reserved.";
		}
	}

	public async void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (query.TryGetValue("id", out var value) && int.TryParse(value?.ToString(), out var id))
		{
			_projectId = id;
			await LoadProjectAsync();
		}
		else
		{
			NotFound = true;
			HasProject = false;
		}
	}

	[RelayCommand]
	public async Task LoadProjectAsync()
	{
		if (_projectId <= 0 || IsBusy)
			return;

		try
		{
			IsBusy = true;
			NotFound = false;
			ErrorMessage = string.Empty;

			var result = await _apiService.GetProjectByIdAsync(_projectId);

			if (result is null)
			{
				Project = null;
				HasProject = false;
				NotFound = true;
				TechnologyList.Clear();
				return;
			}

			Project = result;
			HasProject = true;

			TechnologyList.Clear();
			if (!string.IsNullOrWhiteSpace(result.Technologies))
			{
				foreach (var tech in result.Technologies.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
				{
					TechnologyList.Add(tech);
				}
			}
		}
		catch (Exception ex)
		{
			Project = null;
			HasProject = false;
			ErrorMessage = $"Failed to load project: {ex.Message}";
		}
		finally
		{
			IsBusy = false;
			IsRefreshing = false;
		}
	}

	[RelayCommand]
	private async Task RefreshProjectAsync()
	{
		IsRefreshing = true;
		await LoadProjectAsync();
	}

	[RelayCommand]
	private async Task GoBackAsync()
	{
		await Shell.Current.GoToAsync("..");
	}

	[RelayCommand]
	private async Task OpenUrlAsync(string? url)
	{
		if (string.IsNullOrWhiteSpace(url))
			return;

		if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
		{
			await Launcher.Default.OpenAsync(uri);
		}
	}
}