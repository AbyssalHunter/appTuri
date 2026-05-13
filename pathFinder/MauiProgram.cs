using Microsoft.Extensions.Logging;
using pathFinder.Services;
using pathFinder.Services.Interfaces;
using pathFinder.UI.Admin;
using pathFinder.UI.Auth;
using pathFinder.UI.Cliente;
using pathFinder.ViewModels;
using pathFinder.ViewModels.Admin;
using pathFinder.ViewModels.Auth;
using pathFinder.ViewModels.Cliente;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace pathFinder
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<IFirebaseService, FirebaseService>();
            builder.Services.AddSingleton<IViajeService, ViajeService>();
            builder.Services.AddSingleton<IUbicacionService, UbicacionService>();
            builder.Services.AddSingleton<IAlertaService, AlertaService>();

            builder.Services.AddTransient<ClienteViewModel>();
            builder.Services.AddTransient<CatalogoViewModel>();
            builder.Services.AddTransient<MapaViewModel>();
            builder.Services.AddTransient<AdminDashViewModel>();
            builder.Services.AddTransient<CrearViajeViewModel>();
            builder.Services.AddTransient<GestionarCheckpointsViewModel>();
            builder.Services.AddTransient<PerfilViewModel>();
            builder.Services.AddTransient<MapaPage>();
            builder.Services.AddTransient<AgendaViewModel>();
            builder.Services.AddTransient<AgendaPage>();
            builder.Services.AddTransient<CatalogoPage>();
            builder.Services.AddTransient<ClienteDashboardPage>();
            builder.Services.AddTransient<PerfilPage>();
            builder.Services.AddTransient<AdminPage>();
            builder.Services.AddTransient<CrearViajePage>();
            builder.Services.AddTransient<GestionarCheckpointsPage>();

            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegistroViewModel>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegistroPage>();  

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}