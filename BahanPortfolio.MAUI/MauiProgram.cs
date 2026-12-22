using BahanPortfolio.MAUI.Services;
using BahanPortfolio.MAUI.ViewModels;
using BahanPortfolio.MAUI.Views;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using CommunityToolkit.Maui;

namespace BahanPortfolio.MAUI
{
	public static class MauiProgram
	{
		public static MauiApp CreateMauiApp()
		{
			var builder = MauiApp.CreateBuilder();
			builder
				.UseMauiApp<App>()
				.UseMauiCommunityToolkit()
				.ConfigureFonts(fonts =>
				{
					fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
					fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				});

			builder.Services.AddHttpClient<PortfolioApiService>()
			.ConfigurePrimaryHttpMessageHandler(() =>
			{
				var handler = new HttpClientHandler();
		#if DEBUG
				handler.ServerCertificateCustomValidationCallback =
					HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
		#endif
				return handler;
			});
			builder.Services.AddTransient<HomeViewModel>();
			builder.Services.AddTransient<HomePage>();
			builder.Services.AddTransient<ProjectsViewModel>();
			builder.Services.AddTransient<ProjectsPage>();
			builder.Services.AddTransient<ProjectDetailViewModel>();			
			builder.Services.AddTransient<ProjectDetailPage>();
			builder.Services.AddTransient<AboutViewModel>();
			builder.Services.AddTransient<AboutPage>();
			builder.Services.AddTransient<ContactViewModel>();
			builder.Services.AddTransient<ContactPage>();
#if DEBUG
			builder.Logging.AddDebug();
#endif

			return builder.Build();
		}
	}
}