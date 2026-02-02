using Microsoft.Extensions.Logging;
using Conexion_remota_BBDD2.Services; // <--- IMPRESCINDIBLE
using Conexion_remota_BBDD2.Views;    // <--- IMPRESCINDIBLE

namespace Conexion_remota_BBDD2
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

            // Registrar Servicio
            builder.Services.AddSingleton<RestService>();

            // Registrar Páginas
            builder.Services.AddTransient<InicioPage>();
            builder.Services.AddTransient<RegistroPage>();
            builder.Services.AddTransient<ListaRegistrosPage>();
            builder.Services.AddTransient<EstadisticasPage>();

            return builder.Build();
        }
    }
}