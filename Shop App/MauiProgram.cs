using Microsoft.Extensions.Logging;
namespace Shop_App
{
    public static class MauiProgram
    {

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<Shop_App.Services.DBService>();
            builder.Services.AddTransient<Shop_App.ViewModels.LoginViewModel>();
            builder.Services.AddTransient<Shop_App.ViewModels.AdminUsersViewModel>();
            builder.Services.AddTransient<Shop_App.Views.LoginPage>();
            builder.Services.AddTransient<Shop_App.Views.AdminUsersPage>();
            builder.Services.AddTransient<Shop_App.Views.LoginPage>();
            builder.Services.AddTransient<Shop_App.Views.AdminUsersPage>();
            builder.Services.AddTransient<Shop_App.ViewModels.RegisterViewModel>();
            builder.Services.AddTransient<Shop_App.Views.RegisterPage>();
            builder.Services.AddTransient<Shop_App.ViewModels.AdminProductsViewModel>();
            builder.Services.AddTransient<Shop_App.ViewModels.ProductAddViewModel>();
            builder.Services.AddTransient<Shop_App.Views.ProductAddPage>();
            builder.Services.AddTransient<Shop_App.ViewModels.UserDashboardViewModel>();
            builder.Services.AddTransient<Shop_App.ViewModels.UserAddViewModel>();
            builder.Services.AddTransient<Shop_App.Views.UserAddPage>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
