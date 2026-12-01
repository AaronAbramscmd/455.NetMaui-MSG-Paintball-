using Microsoft.Extensions.Logging;

namespace msg_MAUI2;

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

        builder.Services.AddSingleton<HttpClient>(sp => 
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };
            
            string apiUrl = "http://localhost/MAUI_API/";
            
            #if ANDROID
                apiUrl = "http://10.0.2.2/MAUI_API/";
            #endif
            
            return new HttpClient(handler)
            {
                BaseAddress = new Uri(apiUrl) 
            };
        });

        builder.Services.AddTransient<MSG_Login>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<HoursLocationsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
