using BahanPortfolio.MAUI.ViewModels;

namespace BahanPortfolio.MAUI.Views;

public partial class ProjectsPage : ContentPage
{
	private readonly ProjectsViewModel _viewModel;

	public ProjectsPage(ProjectsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (_viewModel.Projects.Count == 0)
			await _viewModel.LoadProjectsAsync();
	}
}