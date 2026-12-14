---
title: "Business logic and races"
lang: en
track: application-security
kind: module
doc: overview
slug: 12-business-logic-and-races
part: 3
levels: [1, 2, 3, 4]
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Business logic and races

🌐 [Русский](overview.ru.md) · **English**

## In short

A business logic vulnerability is when the program does exactly what is written in it, but the rules can be tricked: a negative quantity, a skipped step, a reused coupon. Races add time: two requests pass the same check at once.

## Key ideas

- Prices, discounts and rights are computed by the server.
- Check ranges and the order of steps.
- The check and the change must be atomic.
- Repeating a request must not repeat the action.
- Scanners hardly find such mistakes: you need a threat model and tests.

## Minimal example

```python
PRICES = {"tea": 500}

def total(cart):
    return sum(PRICES[name] * qty for name, qty in cart)

print(total([("tea", 2)]))
print(total([("tea", 3), ("tea", -2)]))
```

```text
1000
500
```

A negative quantity reduced the total.

## When to apply it and when not

- ✅ Wherever there is money, limits, points, stock or rights.
- ❌ Do not count on the interface to stop an "impossible" request.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | abuse of features, checking rules on the server |
| [2. Advanced theory](advanced.en.md) | races, atomic operations, idempotency |
| [3. Expert theory](expert.en.md) | isolation levels, overflow, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn application-security 12-business-logic-and-races level 5` |
| 6. Tests | not created yet — `/learn application-security 12-business-logic-and-races level 6` |

## Related materials

- Prerequisites: [05 · Access control](../05-access-control/overview.en.md), [11 · API security](../11-api-security/overview.en.md)
- Concurrency: [C#](../../../csharp/modules/18-concurrency/overview.en.md)
- An example system: [payments](../../../system-design/recipes/payment-system/overview.en.md)
- Next step: [13 · Logging and error handling](../13-logging-and-errors/overview.en.md)
