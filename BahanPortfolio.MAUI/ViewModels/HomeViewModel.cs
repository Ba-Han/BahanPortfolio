
using BahanPortfolio.MAUI.Helpers;
using BahanPortfolio.MAUI.Models;
using BahanPortfolio.MAUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BahanPortfolio.MAUI.ViewModels;

public partial class HomeViewModel : ObservableObject
{
	private readonly PortfolioApiService _apiService;

	private bool _isRefreshingInProgress;

	public HomeViewModel(PortfolioApiService apiService)
	{
		_apiService = apiService;
	}

	// ==========================================
	// SITE SETTINGS
	// ==========================================

	[ObservableProperty]
	private Settings? _siteSetting;

	// ==========================================
	// HERO LOADING & ERROR
	// ==========================================

	[ObservableProperty]
	private bool _isHeroLoading;

	[ObservableProperty]
	private string _heroErrorMessage = string.Empty;

	// ==========================================
	// SKILLS LOADING & ERROR
	// ==========================================

	[ObservableProperty]
	private bool _isSkillsLoading;

	[ObservableProperty]
	private string _skillsErrorMessage = string.Empty;

	// ==========================================
	// PROJECTS LOADING & ERROR
	// ==========================================

	[ObservableProperty]
	private bool _isProjectsLoading;

	[ObservableProperty]
	private string _projectsErrorMessage = string.Empty;

	// ==========================================
	// REFRESH
	// ==========================================

	[ObservableProperty]
	private bool _isRefreshing;

	// ==========================================
	// FEATURED PROJECT
	// ==========================================

	[ObservableProperty]
	private Project? _featuredProject;

	// ==========================================
	// COLLECTIONS
	// ==========================================

	public ObservableCollection<Skill> Skills { get; } = [];

	public ObservableCollection<string> HeroTechnologies { get; } = [];

	public ObservableCollection<Project> FeaturedProjects { get; } = [];

	// ==========================================
	// PROFILE IMAGE
	// ==========================================

	public string ResolvedProfileImageUrl =>
		string.IsNullOrWhiteSpace(SiteSetting?.ProfileImageUrl)
			? "profile.png"
			: UrlHelper.ResolveAssetUrl(SiteSetting.ProfileImageUrl);

	// ==========================================
	// FOOTER
	// ==========================================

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

	// ==========================================
	// SITE SETTINGS CHANGED
	// ==========================================

	partial void OnSiteSettingChanged(Settings? value)
	{
		OnPropertyChanged(nameof(ResolvedProfileImageUrl));
		OnPropertyChanged(nameof(FooterText));

		HeroTechnologies.Clear();

		if (!string.IsNullOrWhiteSpace(value?.TechnicalDisplayList))
		{
			foreach (var tech in value.TechnicalDisplayList
				.Split(
					',',
					StringSplitOptions.TrimEntries |
					StringSplitOptions.RemoveEmptyEntries))
			{
				HeroTechnologies.Add(tech);
			}
		}
	}

	// ==========================================
	// LOAD ALL HOMEPAGE DATA
	// ==========================================

	public async Task LoadAllAsync()
	{
		await Task.WhenAll(
			LoadSiteSettingsAsync(),
			LoadSkillsAsync(),
			LoadFeaturedProjectsAsync());
	}

	// ==========================================
	// PULL TO REFRESH
	// ==========================================

	[RelayCommand]
	public async Task RefreshHomeAsync()
	{
		if (_isRefreshingInProgress)
			return;

		try
		{
			_isRefreshingInProgress = true;

			IsRefreshing = true;

			// Clear previous errors
			HeroErrorMessage = string.Empty;
			SkillsErrorMessage = string.Empty;
			ProjectsErrorMessage = string.Empty;

			// Refresh all homepage data
			await LoadAllAsync();
		}
		finally
		{
			IsRefreshing = false;

			_isRefreshingInProgress = false;
		}
	}

	// ==========================================
	// LOAD SITE SETTINGS
	// ==========================================

	[RelayCommand]
	public async Task LoadSiteSettingsAsync()
	{
		try
		{
			IsHeroLoading = true;

			HeroErrorMessage = string.Empty;

			var settings = await _apiService.GetPublicSettingsAsync();

			SiteSetting = settings;
		}
		catch (Exception ex)
		{
			HeroErrorMessage =
				$"Error loading site settings: {ex.Message}";
		}
		finally
		{
			IsHeroLoading = false;
		}
	}

	// ==========================================
	// LOAD SKILLS
	// ==========================================

	[RelayCommand]
	public async Task LoadSkillsAsync()
	{
		try
		{
			IsSkillsLoading = true;

			SkillsErrorMessage = string.Empty;

			var skills = await _apiService.GetPublicSkillsAsync();

			Skills.Clear();

			foreach (var skill in skills)
			{
				Skills.Add(skill);
			}
		}
		catch (Exception ex)
		{
			SkillsErrorMessage =
				$"Error loading skills: {ex.Message}";
		}
		finally
		{
			IsSkillsLoading = false;
		}
	}

	// ==========================================
	// LOAD FEATURED PROJECTS
	// ==========================================

	[RelayCommand]
	public async Task LoadFeaturedProjectsAsync()
	{
		try
		{
			IsProjectsLoading = true;

			ProjectsErrorMessage = string.Empty;

			var projects = await _apiService.GetProjectsAsync();

			FeaturedProjects.Clear();

			foreach (var project in projects.Take(3))
			{
				FeaturedProjects.Add(project);
			}
		}
		catch (Exception ex)
		{
			ProjectsErrorMessage =
				$"Error loading projects: {ex.Message}";
		}
		finally
		{
			IsProjectsLoading = false;
		}
	}
}
