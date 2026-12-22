using BahanPortfolio.MAUI.ViewModels;

namespace BahanPortfolio.MAUI.Views;

public partial class ContactPage : ContentPage
{
	private readonly ContactViewModel _viewModel;
	public ContactPage(ContactViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}
}