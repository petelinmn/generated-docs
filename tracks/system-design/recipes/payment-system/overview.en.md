---
title: "Designing a payment system"
lang: en
track: system-design
kind: recipe
doc: overview
slug: payment-system
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Designing a payment system

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

How to design payment intake: idempotency, double entry, unknown outcomes and reconciliation.

## Key ideas

- Correctness beats speed.
- Money is integer minor units.
- An idempotency key on every step.
- The ledger is append-only.
- A timeout means "unknown".
- Reconciliation is mandatory.

## Minimal example

```csharp
var ledger = new Ledger();
ledger.Transfer("deposit", "bank", "ann", 1_000, allowOverdraft: true);
ledger.Transfer("t1", "ann", "shop", 300);
```

## When to use and when not

- ✅ Money, points, balances that need audit.
- ❌ Processing cards yourself when a provider exists.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | requirements, idempotency, ledger |
| [2. Advanced](advanced.en.md) | diagram, states, unknown outcome |
| [3. Expert](expert.en.md) | reconciliation, scale, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex02_Ledger.cs) |
| 6. Tests | [code/Tests](code/Tests/PaymentTests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [distributed transactions](../../modules/10-distributed-transactions/overview.en.md)
- Alongside: [ticket booking](../ticket-booking/overview.en.md), [file storage](../file-storage/overview.en.md)
- Application security: [Business logic and races](../../../application-security/modules/12-business-logic-and-races/overview.en.md)
