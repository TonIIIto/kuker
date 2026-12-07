using Kuker.Core;

namespace Kuker.Tests;

public class ScamAnalyzerTests
{
    private readonly ScamAnalyzer _analyzer = new();

    [Fact]
    public void NormalMessage_IsSafe()
    {
        var v = _analyzer.Analyze("Здрасти, ще закъснея 10 минути.");
        Assert.Equal(RiskLevel.Safe, v.Level);
    }

    [Fact]
    public void UrgentShortLink_IsScam()
    {
        var v = _analyzer.Analyze("Спешно! Пратката ви е задържана, платете таксата: bit.ly/abc123");
        Assert.Equal(RiskLevel.Scam, v.Level);
        Assert.NotEmpty(v.Reasons);
    }
}
