using BahanPortfolio.MAUI.Models;
using BahanPortfolio.MAUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BahanPortfolio.MAUI.ViewModels;

public partial class ProjectsViewModel : ObservableObject
{
	private readonly PortfolioApiService _projectApiService;

	public ObservableCollection<Project> Projects { get; } = [];

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(FooterText))]
	private Settings? _siteSetting;

	[ObservableProperty]
	private bool isBusy;

	[ObservableProperty]
	private bool isRefreshing;

	private bool _isRefreshingInProgress;

	[ObservableProperty]
	private string? errorMessage;

	public ProjectsViewModel(PortfolioApiService projectApiService)
	{
		_projectApiService = projectApiService;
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

	[RelayCommand]
	public async Task LoadProjectsAsync()
	{
		if (IsBusy) return;

		try
		{
			IsBusy = true;
			ErrorMessage = null;

			await FetchLatestDataAsync();
		}
		catch (Exception ex)
		{
			ErrorMessage = $"Unable to load projects: {ex.Message}";
		}
		finally
		{
			IsBusy = false;
		}
	}

	[RelayCommand]
	public async Task RefreshProjectsAsync()
	{
		if (_isRefreshingInProgress) return;

		try
		{
			_isRefreshingInProgress = true;
			IsRefreshing = true;
			ErrorMessage = null;

			await FetchLatestDataAsync();
		}
		catch (Exception ex)
		{
			ErrorMessage = $"Unable to refresh projects: {ex.Message}";
		}
		finally
		{
			IsRefreshing = false;
			_isRefreshingInProgress = false;
		}
	}

	private async Task FetchLatestDataAsync()
	{
		var projectsTask = _projectApiService.GetProjectsAsync();
		var settingsTask = _projectApiService.GetPublicSettingsAsync();

		await Task.WhenAll(projectsTask, settingsTask);

		var latestSettings = await settingsTask;
		var latestItems = await projectsTask;

		MainThread.BeginInvokeOnMainThread(() =>
		{
			SiteSetting = latestSettings;
			Projects.Clear();
			foreach (var item in latestItems)
				Projects.Add(item);
		});
	}

	[RelayCommand]
	private async Task ViewDetailsAsync(Project? project)
	{
		if (project is null) return;
		await Shell.Current.GoToAsync($"ProjectDetailPage?id={project.Id}");
	}

	[RelayCommand]
	private async Task OpenUrlAsync(string? url)
	{
		if (string.IsNullOrWhiteSpace(url)) return;
		await Launcher.Default.OpenAsync(new Uri(url));
	}
}