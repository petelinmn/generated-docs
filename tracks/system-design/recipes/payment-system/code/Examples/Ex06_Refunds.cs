// Example: partial refunds that can never exceed the captured amount.
//
// Module: system-design/recipes/payment-system (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Refund"
namespace Payments.Examples;

#region refunds
public sealed class Refunds(long capturedCents)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, long> _byKey = [];

    public long RefundedCents
    {
        get { lock (_gate) return _byKey.Values.Sum(); }
    }

    // Pending refunds count too: the money is reserved before the provider answers.
    public bool TryRequest(string refundKey, long amountCents)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amountCents);
        lock (_gate)
        {
            if (_byKey.TryGetValue(refundKey, out var existing)) return existing == amountCents;
            if (_byKey.Values.Sum() + amountCents > capturedCents) return false;
            _byKey[refundKey] = amountCents;
            return true;
        }
    }

    // Only a definite refusal releases the reservation; a timeout does not.
    public void Rejected(string refundKey)
    {
        lock (_gate) _byKey.Remove(refundKey);
    }
}
#endregion
