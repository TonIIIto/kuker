namespace Kuker.Core.Rules;

/// <summary>Едно правило от rules engine-а. Връща точки риск и причина, ако съвпада.</summary>
public interface IRule
{
    string Name { get; }
    RuleHit? Check(string message);
}

public sealed record RuleHit(int Points, string Reason);
