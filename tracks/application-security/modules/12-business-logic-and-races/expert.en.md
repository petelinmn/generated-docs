---
title: "Business logic and races: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 12-business-logic-and-races
part: 3
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Business logic and races: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A race appears when another actor can step in between a read and a write. Attacks over HTTP reduce the spread by sending requests almost simultaneously, so even a window of milliseconds is exploited.

```mermaid
sequenceDiagram
    participant A as Request A
    participant D as Database
    participant B as Request B
    A->>D: read balance 100
    B->>D: read balance 100
    A->>D: subtract 80
    B->>D: subtract 80
```

## Reference

### Isolation levels and anomalies in the SQL standard

| Level | Dirty read | Non-repeatable read | Phantoms |
|---|---|---|---|
| READ UNCOMMITTED | possible | possible | possible |
| READ COMMITTED | no | possible | possible |
| REPEATABLE READ | no | no | possible |
| SERIALIZABLE | no | no | no |

Implementations are stricter and differ: in PostgreSQL `REPEATABLE READ` gives no phantoms but allows write skew.

## Gotchas

### Overflow

```csharp
int price = 500, qty = 8_589_935;
Console.WriteLine(unchecked(price * qty));
try { Console.WriteLine(checked(price * qty)); }
catch (OverflowException e) { Console.WriteLine(e.GetType().Name); }
```

```text
204
OverflowException
```

Four billion turned into 204. Limit the quantity and use `checked` or `decimal`.

### Money in float

```python
print(int("-5"), round(2.675, 2), 0.1 + 0.2 == 0.3)
```

```text
-5 2.67 False
```

Money is counted in `Decimal` or whole minor units. And `int()` happily accepts negative numbers.

### Write skew

Two doctors go off duty at the same time: each sees that the other stays. Different rows change, and a row-level check does not fire. `SERIALIZABLE` or an explicit lock is needed.

### Cancel and repeat

A return gives the money back but does not take away the awarded points. Check reverse operations as strictly as forward ones.

## Trade-offs and alternatives

- Pessimistic locks are simple but produce queues and deadlocks.
- Optimistic ones do not block but need a retry on conflict.
- A queue with one consumer per account orders operations but makes the answer asynchronous.
- Harsh anti-bot rules annoy people; monitoring and tuning are needed.

## Interview questions

**1. What is a business logic vulnerability?**

<details><summary>Answer</summary>

The ability to use legitimate features so that domain rules are broken.

</details>

**2. Why do scanners not find them?**

<details><summary>Answer</summary>

A scanner does not know the rules: technically the request is correct.

</details>

**3. What is TOCTOU?**

<details><summary>Answer</summary>

The state changes between the check and the use.

</details>

**4. Will a `lock` in the app help?**

<details><summary>Answer</summary>

Only within one process.

</details>

**5. How do you stop a coupon being used twice?**

<details><summary>Answer</summary>

A unique constraint on "coupon, user" or a conditional `UPDATE`.

</details>

**6. What is an idempotency key?**

<details><summary>Answer</summary>

An operation identifier by which a repeat is not executed again.

</details>

**7. What is write skew?**

<details><summary>Answer</summary>

Two transactions read a common condition and change different rows, together breaking the invariant.

</details>

**8. How should money be stored?**

<details><summary>Answer</summary>

In a decimal type or whole minor units, together with the currency.

</details>

**9. How do you test races?**

<details><summary>Answer</summary>

With parallel requests or controlled synchronization such as a barrier, then check the invariant.

</details>

**10. How do you defend against bots buying everything up?**

<details><summary>Answer</summary>

Limits per user and payment method, queues, checks and anomaly monitoring.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| balance | conditional `UPDATE` and `CHECK` |
| once only | unique index |
| repeats | idempotency key |
| order of steps | transition table |
| numbers | ranges, `checked`, `Decimal` |

## Related materials

- [Concurrency in C#](../../../csharp/modules/18-concurrency/overview.en.md)
- [Payment system](../../../system-design/recipes/payment-system/overview.en.md)

## Sources

- [PortSwigger: Race conditions](https://portswigger.net/web-security/race-conditions)
- [C#: checked and unchecked](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/checked-and-unchecked)
