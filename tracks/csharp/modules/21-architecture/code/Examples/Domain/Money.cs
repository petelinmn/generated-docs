// Example: a value object: equal by value, protects the currency rule
// Module: csharp/21-architecture (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~MoneyTests"
namespace Domain;

public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency) => new(0m, currency);
    public static Money operator +(Money a, Money b) =>
        a.Currency == b.Currency ? new(a.Amount + b.Amount, a.Currency) : throw new InvalidOperationException("Currency mismatch.");
    public static Money operator *(Money m, int q) => new(m.Amount * q, m.Currency);
}
