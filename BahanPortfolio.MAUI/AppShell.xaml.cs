
using BahanPortfolio.MAUI.Views;

namespace BahanPortfolio.MAUI;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(ProjectDetailPage), typeof(ProjectDetailPage));
	}
}
