namespace Sharo.Core.Rules;

/// <summary>Пример: думи, които създават усещане за спешност.</summary>
public sealed class UrgencyRule : IRule
{
    private static readonly string[] Words =
    [
        "спешно", "веднага", "до 24 часа", "блокирана", "последно предупреждение"
    ];

    public string Name => "Спешност";

    public RuleHit? Check(string message)
    {
        var text = message.ToLowerInvariant();
        return Words.Any(text.Contains)
            ? new RuleHit(30, "Съобщението те притиска да действаш веднага.")
            : null;
    }
}
