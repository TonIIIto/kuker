using Sharo.Core;

namespace Sharo.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddSingleton<ScamAnalyzer>();
        builder.Services.AddTransient<MainPage>();
        return builder.Build();
    }
}
