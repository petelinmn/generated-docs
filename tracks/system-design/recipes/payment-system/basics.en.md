---
title: "Payment system: basics"
lang: en
track: system-design
kind: recipe
doc: basics
slug: payment-system
part: 3
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Payment system: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [distributed transactions](../../modules/10-distributed-transactions/basics.en.md), [API design](../../modules/05-api-design/basics.en.md) · **Time:** ~2 h

## 1. Requirements

**Functional:** take a payment through an external provider; refund; show status and history; account for money movement.

**Non-functional:** **never charge twice**; lose no operation; everything can be audited later. Correctness beats latency and availability.

**Out of scope:** storing card numbers. That brings PCI DSS requirements, so the provider's form takes the card and we receive a token.

## 2. Estimates

Assumptions: 1 million payments a day is about 12 per second, with a 10× peak. The load is small: the difficulty is correctness, not scale.

## 3. API

`POST /payments` with an idempotency key header → `202` and an id; `GET /payments/{id}`; `POST /payments/{id}/refunds`; a webhook endpoint for provider notifications.

## 4. Data

`payments(id, idempotency_key UNIQUE, amount_cents, currency, state, provider_ref)`, `ledger_entries(id, transaction_id, account, amount_cents)`: entries are only appended.

**Money is an integer number of minor units**, not `float` or `double`.

## 5. A retry without a second charge

```csharp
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
```

[Ex01_Idempotency.cs](code/Examples/Ex01_Idempotency.cs)

A real system uses a unique index in the database, not a dictionary with a lock.

## 6. Double entry

```csharp
public sealed class Ledger
{
    private readonly Lock _gate = new();
    private readonly List<Entry> _entries = [];
    private readonly HashSet<string> _posted = [];

    public IReadOnlyList<Entry> Entries => _entries;

    public long Balance(string account) =>
        _entries.Where(e => e.Account == account).Sum(e => e.AmountCents);

    // Money moves from one account to another: two entries, one transaction.
    public bool Transfer(string transactionId, string from, string to, long amountCents, bool allowOverdraft = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amountCents);
        lock (_gate)
        {
            if (_posted.Contains(transactionId)) return true;                    // already done
            if (!allowOverdraft && Balance(from) < amountCents) return false;
            _entries.Add(new Entry(transactionId, from, -amountCents));
            _entries.Add(new Entry(transactionId, to, amountCents));
            _posted.Add(transactionId);
            return true;
        }
    }
}
```

[Ex02_Ledger.cs](code/Examples/Ex02_Ledger.cs)

Every movement is two entries summing to zero. A mistake is not edited or deleted: you add a reversing operation.

## Beginner mistakes

- ❌ `double` for money.
- ❌ Keeping only the current balance, no history.
- ❌ Retrying without an idempotency key.

## Related materials

- [API design](../../modules/05-api-design/overview.en.md)

## Sources

- [Compensating Transaction](https://learn.microsoft.com/azure/architecture/patterns/compensating-transaction)
