using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Nestly.Mobile.Services;
using Nestly.Mobile.ViewModels;
using Nestly.Mobile.Views;

namespace Nestly.Mobile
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

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // UPDATE THIS
            const string apiBaseUrl = "http://10.0.2.2:5205";

            Console.WriteLine($"Using API base URL: {apiBaseUrl}");

            // HttpClient + JWT handler
            builder.Services.AddTransient<JwtAuthHandler>();
            builder.Services.AddHttpClient<ApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            }).AddHttpMessageHandler<JwtAuthHandler>();

            // Services
            builder.Services.AddSingleton<AuthService>();

            // ViewModels
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<ItemsViewModel>();
            builder.Services.AddTransient<ItemFormViewModel>();
            builder.Services.AddTransient<ShoppingListViewModel>();

            // Views
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<ItemsPage>();
            builder.Services.AddTransient<ItemFormPage>();
            builder.Services.AddTransient<ShoppingListPage>();

            return builder.Build();
        }
    }
}
