using BahanPortfolio.MAUI.Helpers;
using BahanPortfolio.MAUI.Models;
using BahanPortfolio.MAUI.ViewModels;

namespace BahanPortfolio.MAUI.Views;

public partial class HomePage : ContentPage
{
	private readonly HomeViewModel _viewModel;

	public HomePage(HomeViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (_viewModel.SiteSetting is null &&
		_viewModel.Skills.Count == 0 &&
		_viewModel.FeaturedProjects.Count == 0)
		{
			await _viewModel.LoadAllAsync();
		}
	}

	private void OnThemeClicked(object sender, EventArgs e)
	{
		if (Application.Current is null)
			return;

		var currentTheme = Application.Current.RequestedTheme != AppTheme.Unspecified
			? Application.Current.RequestedTheme
			: Application.Current.PlatformAppTheme;

		Application.Current.UserAppTheme = currentTheme == AppTheme.Dark
			? AppTheme.Light
			: AppTheme.Dark;
	}

	private async void OnViewProjectsClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//projects");
	}

	private async void OnViewMoreSkillsClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//about");
	}

	private async void OnDownloadCvClicked(object sender, EventArgs e)
	{
		var cvUrl = UrlHelper.ResolveAssetUrl(_viewModel.SiteSetting?.CvUrl);
		if (!string.IsNullOrWhiteSpace(cvUrl))
		{
			await Launcher.Default.OpenAsync(cvUrl);
		}
	}

	private async void OnFeaturedProjectDetailsClicked(object sender, EventArgs e)
	{
		if (sender is Button { CommandParameter: Project project })
		{
			// Navigate to your project details page (same as your previous OnFeaturedProjectClicked)
			await Shell.Current.GoToAsync($"ProjectDetailPage?id={project.Id}");
		}
	}

	private async void OnOpenProjectUrlClicked(object sender, EventArgs e)
	{
		if (sender is Button { CommandParameter: string url } && !string.IsNullOrWhiteSpace(url))
		{
			await Launcher.Default.OpenAsync(new Uri(url));
		}
	}

	private async void OnGitHubClicked(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(_viewModel.SiteSetting?.GithubUrl))
		{
			await Launcher.Default.OpenAsync(_viewModel.SiteSetting.GithubUrl);
		}
	}

	private async void OnLinkedInClicked(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(_viewModel.SiteSetting?.LinkedInUrl))
		{
			await Launcher.Default.OpenAsync(_viewModel.SiteSetting.LinkedInUrl);
		}
	}
}