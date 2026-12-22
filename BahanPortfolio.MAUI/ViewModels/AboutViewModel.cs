using BahanPortfolio.MAUI.Models;
using BahanPortfolio.MAUI.Services;
using BahanPortfolio.MAUI.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IntelliJ.Lang.Annotations;
using System.Collections.ObjectModel;

namespace BahanPortfolio.MAUI.ViewModels;

public partial class AboutViewModel : ObservableObject
{
	private readonly PortfolioApiService _apiService;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(FooterText))]
	private Settings? _siteSetting;

	[ObservableProperty]
	private bool _isBusy;

	[ObservableProperty]
	private bool _isRefreshing;

	[ObservableProperty]
	private string _errorMessage = string.Empty;

	public ObservableCollection<Skill> Skills { get; } = [];

	public AboutViewModel(PortfolioApiService apiService)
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

	[RelayCommand]
	public async Task LoadSkillsAsync()
	{
		if (IsBusy)
			return;

		try
		{
			IsBusy = true;
			ErrorMessage = string.Empty;

			var skills = await _apiService.GetPublicSkillsAsync();

			Skills.Clear();
			foreach (var skill in skills)
			{
				Skills.Add(skill);
			}
		}
		catch (Exception ex)
		{
			ErrorMessage = $"Failed to load skills: {ex.Message}";
		}
		finally
		{
			IsBusy = false;
			IsRefreshing = false;
		}
	}

	[RelayCommand]
	private async Task RefreshAsync()
	{
		IsRefreshing = true;
		await LoadSkillsAsync();
	}

	[RelayCommand]
	private async Task GoToProjectsAsync()
	{
		await Shell.Current.GoToAsync("//projects");
	}

	[RelayCommand]
	private async Task GoToContactAsync()
	{
		await Shell.Current.GoToAsync("//contact");
	}
}