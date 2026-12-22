using BahanPortfolio.MAUI.ViewModels;

namespace BahanPortfolio.MAUI.Views;

public partial class AboutPage : ContentPage
{
	private readonly AboutViewModel _viewModel;

	public AboutPage(AboutViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (_viewModel.Skills.Count == 0)
			await _viewModel.LoadSkillsAsync();
	}
}