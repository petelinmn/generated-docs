---
title: "Payment system: advanced"
lang: en
track: system-design
kind: recipe
doc: advanced
slug: payment-system
part: 3
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Payment system: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Diagram

```mermaid
flowchart LR
  C["client"] --> API["payment API"]
  API --> DB[("payments + ledger + outbox")]
  DB --> W["worker"]
  W --> P["payment provider"]
  P -- webhook --> H["webhook handler"]
  H --> DB
  R["reconciliation job"] --> DB
  R --> P
```

## An unknown outcome

A timeout calling the provider **does not mean failure**. The payment becomes "unknown" and the truth is found by a status query, a notification or reconciliation.

```csharp
public static class PaymentStateMachine
{
    private static readonly Dictionary<PaymentState, PaymentState[]> Allowed = new()
    {
        [PaymentState.Created] = [PaymentState.Pending],
        // A timeout does not mean failure: the money may have been taken.
        [PaymentState.Pending] = [PaymentState.Unknown, PaymentState.Succeeded, PaymentState.Failed],
        [PaymentState.Unknown] = [PaymentState.Succeeded, PaymentState.Failed],
        [PaymentState.Succeeded] = [],
        [PaymentState.Failed] = [],
    };

    // Returns the new state; an impossible or repeated event changes nothing.
    public static PaymentState Apply(PaymentState current, PaymentState reported) =>
        Allowed[current].Contains(reported) ? reported : current;

    public static bool IsFinal(PaymentState state) => Allowed[state].Length == 0;
}
```

[Ex03_States.cs](code/Examples/Ex03_States.cs)

Notifications arrive repeatedly and out of order: an impossible transition changes nothing.

## Consistency with the ledger

Commit the state change and ledger entries in one database transaction. The provider call is outside it, hence the outbox and [saga](../../modules/10-distributed-transactions/overview.en.md).

## The outbox: calling the provider outside the transaction

The API does not call the provider itself. In one transaction it writes the payment and an [outbox](../../../postgresql/recipes/outbox/overview.en.md) row, and a background worker makes the call:

| Step | Where | If the process dies right after it |
|---|---|---|
| 1. `payments` (`created`) and the outbox row | database transaction | the worker finds the job after a restart |
| 2. state `pending` | database transaction | nobody knows whether the request left: ask the provider |
| 3. provider call with key = payment identifier | network | a retry with the same key creates no second charge |
| 4. state and ledger entries | database transaction | a notification or reconciliation completes the payment |

The provider key comes from the stored row and is not generated at call time: otherwise a retry after a crash gets a new key. A provider keeps keys for a limited time (Stripe may remove them after 24 hours), so before retrying an old payment, query its status first.

## Signed notifications

The webhook address is open to the whole internet, and without a check anyone can send "the payment succeeded". A common scheme: the provider signs the send time and the body with a shared secret (HMAC-SHA256).

```csharp
public static class WebhookSignature
{
    public static string Sign(byte[] secret, long unixSeconds, string body) =>
        Convert.ToHexStringLower(
            HMACSHA256.HashData(secret, Encoding.UTF8.GetBytes($"{unixSeconds}.{body}")));

    // The body must be the raw text as received: parsing and re-serialising changes the bytes.
    public static bool IsValid(
        byte[] secret, long unixSeconds, string body, string signature,
        DateTimeOffset now, TimeSpan tolerance)
    {
        // The timestamp is signed, so an old message cannot be given a new one.
        if ((now - DateTimeOffset.FromUnixTimeSeconds(unixSeconds)).Duration() > tolerance) return false;

        // Constant time: the comparison must not reveal how many characters matched.
        return CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(Sign(secret, unixSeconds, body)),
            Encoding.ASCII.GetBytes(signature));
    }
}
```

[Ex05_Webhook.cs](code/Examples/Ex05_Webhook.cs)

The exact header format and signed string differ between providers: take them from the documentation. The handler checks the signature, stores the event under a unique `event_id`, answers `2xx` and only then processes it: a slow answer counts as a failure and the event is sent again.

## Refunds

A refund is a separate operation with its own key, state and ledger entries, not a change of the payment's state: there may be several, each for part of the amount.

```csharp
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
```

[Ex06_Refunds.cs](code/Examples/Ex06_Refunds.cs)

In a database the same check runs under a lock on the payment row, otherwise two parallel refunds exceed the amount together.

## Common mistakes

- ❌ Treating a timeout as failure and charging again with a new key.
- ❌ Trusting a webhook without checking its signature.
- ❌ Holding a database transaction open during the provider call.

## Sources

- [Saga pattern](https://learn.microsoft.com/azure/architecture/patterns/saga)
- [Idempotent requests (Stripe)](https://docs.stripe.com/api/idempotent_requests)
- [Receive events in your webhook endpoint (Stripe)](https://docs.stripe.com/webhooks)
- [CryptographicOperations.FixedTimeEquals](https://learn.microsoft.com/dotnet/api/system.security.cryptography.cryptographicoperations.fixedtimeequals)
