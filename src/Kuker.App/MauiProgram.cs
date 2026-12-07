using Kuker.Core;

namespace Kuker.App;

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
