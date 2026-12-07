using Sharo.Core.Rules;

namespace Sharo.Core;

/// <summary>
/// Rules engine: пуска всички правила и събира точките.
/// По-късно тук ще се добави и проверката с BgGPT през сървъра.
/// </summary>
public sealed class ScamAnalyzer
{
    public const int SuspiciousThreshold = 30;
    public const int ScamThreshold = 60;

    private readonly IReadOnlyList<IRule> _rules;

    public ScamAnalyzer(IEnumerable<IRule>? rules = null)
    {
        _rules = rules?.ToList() ?? [new UrgencyRule(), new LinkRule()];
    }

    public Verdict Analyze(string message)
    {
        var hits = _rules.Select(r => r.Check(message)).OfType<RuleHit>().ToList();
        var score = Math.Min(100, hits.Sum(h => h.Points));
        var level = score >= ScamThreshold ? RiskLevel.Scam
                  : score >= SuspiciousThreshold ? RiskLevel.Suspicious
                  : RiskLevel.Safe;
        return new Verdict(level, score, hits.Select(h => h.Reason).ToList());
    }
}
