// Example: an idempotency key makes a repeated payment request safe.
//
// Module: system-design/recipes/payment-system (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Idempotency"
namespace Payments.Examples;

// Money is an integer number of minor units (cents): never a floating point number.
public sealed record PaymentRequest(string Payer, long AmountCents, string Currency);

public sealed record Payment(Guid Id, PaymentRequest Request);

#region idempotency
public sealed class PaymentApi
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, Payment> _byKey = [];

    public int Created => _byKey.Count;

    public enum Outcome { Created, Replayed, KeyReused }

    public (Outcome Outcome, Payment Payment) Create(string key, PaymentRequest request)
    {
        lock (_gate)
        {
            if (_byKey.TryGetValue(key, out var existing))
                // The same key with different data is a client bug, not a retry.
                return (existing.Request == request ? Outcome.Replayed : Outcome.KeyReused, existing);

            var payment = new Payment(Guid.NewGuid(), request);
            _byKey[key] = payment;
            return (Outcome.Created, payment);
        }
    }
}
#endregion
