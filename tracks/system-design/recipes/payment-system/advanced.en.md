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
updated: 2026-11-30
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

## Common mistakes

- ❌ Treating a timeout as failure and charging again with a new key.
- ❌ Trusting a webhook without checking its signature.
- ❌ Holding a database transaction open during the provider call.

## Sources

- [Saga pattern](https://learn.microsoft.com/azure/architecture/patterns/saga)
