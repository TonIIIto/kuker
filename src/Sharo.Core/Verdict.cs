namespace Sharo.Core;

/// <summary>Крайна оценка за едно съобщение.</summary>
public enum RiskLevel
{
    Safe,       // Безопасно
    Suspicious, // Съмнително
    Scam        // Измама
}

/// <summary>Резултат от проверката: ниво на риск, точки и причини (на български).</summary>
public sealed record Verdict(RiskLevel Level, int Score, IReadOnlyList<string> Reasons);
