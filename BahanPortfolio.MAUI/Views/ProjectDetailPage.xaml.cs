
using BahanPortfolio.MAUI.ViewModels;

namespace BahanPortfolio.MAUI.Views;

public partial class ProjectDetailPage :
	ContentPage, IQueryAttributable
{
	private readonly ProjectDetailViewModel _viewModel;
	public ProjectDetailPage(ProjectDetailViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (query.TryGetValue("id", out var value))
		{
			var projectId = value?.ToString();
			Title = $"Project #{projectId}";
		}
	}
}
