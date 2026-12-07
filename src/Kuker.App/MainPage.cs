using Kuker.Core;

namespace Kuker.App;

/// <summary>Първи екран: постави съобщение и провери дали е измама.</summary>
public class MainPage : ContentPage
{
    public MainPage(ScamAnalyzer analyzer)
    {
        Title = "Kuker – Измама ли е?";

        var input = new Editor { Placeholder = "Постави съобщението тук…", HeightRequest = 160 };
        var result = new Label { FontSize = 18 };
        var reasons = new Label();
        var button = new Button { Text = "Провери" };

        button.Clicked += (_, _) =>
        {
            var v = analyzer.Analyze(input.Text ?? "");
            result.Text = v.Level switch
            {
                RiskLevel.Scam => $"🔴 Измама ({v.Score}/100)",
                RiskLevel.Suspicious => $"🟡 Съмнително ({v.Score}/100)",
                _ => $"🟢 Изглежда безопасно ({v.Score}/100)"
            };
            reasons.Text = string.Join("\n", v.Reasons.Select(r => "• " + r));
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 20,
                Spacing = 12,
                Children = { input, button, result, reasons }
            }
        };
    }
}
