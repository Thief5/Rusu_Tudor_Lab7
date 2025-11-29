using Microsoft.Extensions.Logging;
using RusuTudorLab7.Data;

namespace RusuTudorLab7;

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

        // --- LINIA NOUĂ ---
        SQLitePCL.Batteries_V2.Init(); 
        // ------------------

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}