---
title: "Flaky and deterministic tests: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 10-flaky-and-deterministic-tests
part: 2
tags: [flaky-tests, determinism, timeprovider, concurrency-testing]
versions: "Python 3.15, pytest 9, .NET 11, Microsoft.Extensions.TimeProvider.Testing 10"
status: draft
updated: 2026-12-16
---

# Flaky and deterministic tests: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## What to do in CI

Automatic retry hides the problem. If it is needed for a while, mark retried runs in the report and open a task. **Quarantine**: a flaky test is moved to a separate optional set with an owner and a deadline; without a deadline the quarantine becomes a dump.

## Why races are rare

A thread can be interrupted between the read and the write only in a narrow window. On a developer machine the window hardly ever matches, on an overloaded CI more often. Races are checked deterministically with tools that explore schedules (Microsoft Coyote for .NET).

## Reference

| What to inject | Python | .NET |
|---|---|---|
| a clock | a `now` function, `time-machine`, `freezegun` | `TimeProvider`, `FakeTimeProvider` |
| randomness | `random.Random(seed)` | `Random`, your own interface |
| identifiers | a factory | `Func<Guid>` |
| delays | an injected `sleep` | `Task.Delay(…, timeProvider)` |
| files | `tmp_path` | a temporary directory |
| network | stubs | `HttpMessageHandler` |

## Gotchas

### Gotcha 1. `DateTime.Now` inside a condition

A "in 30 days" test fails at the end of a month and on clock changes.

### Gotcha 2. A hidden seed

Without printing the seed a random failure cannot be reproduced. Print it in the message.

### Gotcha 3. Retries as a solution

A retry hides a real race that exists in production too.

## Code review checklist

- [ ] No `sleep` for synchronization
- [ ] Clock and randomness are injected
- [ ] Tests pass in any order
- [ ] Comparisons do not depend on set order
- [ ] Dates and numbers do not depend on locale
- [ ] Flaky tests have an owner

## Code review example 1: a test with time

Bad code:

```python
def test_new_order_is_not_expired():
    order = Order(created=datetime.now())
    time.sleep(1)
    assert not order.is_expired()
```

Reviewer remarks: dependence on real time and zone, a pointless `sleep`, the expiry boundary is not checked.

The fix is to inject a clock and check both sides of the boundary, as in the example:

```python
from datetime import datetime, timezone


def greeting(now=lambda: datetime.now(timezone.utc)) -> str:
    return "Good morning" if now().hour < 12 else "Good afternoon"


def at(hour):
    return lambda: datetime(2026, 1, 1, hour, tzinfo=timezone.utc)


def test_greeting_boundary():
    assert greeting(at(11)) == "Good morning"
    assert greeting(at(12)) == "Good afternoon"
```

## Interview questions

**1. What is a flaky test?**

<details><summary>Answer</summary>

Its result changes without a change of code.

</details>

**2. The main causes?**

<details><summary>Answer</summary>

Time, randomness, order, races, the network.

</details>

**3. Why is `sleep` bad?**

<details><summary>Answer</summary>

Either too little or slow.

</details>

**4. How to test timeouts?**

<details><summary>Answer</summary>

With a controllable clock.

</details>

**5. Trick: do retries fix flakiness?**

<details><summary>Answer</summary>

No, they only hide it.

</details>

**6. What is quarantine?**

<details><summary>Answer</summary>

A temporary exclusion from the required set with a task to fix.

</details>

**7. How to find order dependence?**

<details><summary>Answer</summary>

Run in random order and one by one.

</details>

**8. What to do with a `HashSet` in an expectation?**

<details><summary>Answer</summary>

Compare as sets or sort.

</details>

**9. What is `TimeProvider`?**

<details><summary>Answer</summary>

The abstraction of time in .NET 8+.

</details>

**10. Why is a shared static cache harmful?**

<details><summary>Answer</summary>

Tests affect each other, especially in parallel.

</details>

## Cheat sheet

```text
inject: clock, random, ids, sleeps
wait for a condition, never for a fixed time
run shuffled, repeated, parallel, other locale
retry hides, quarantine needs an owner and a date
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Martin Fowler: Eradicating Non-Determinism in Tests](https://martinfowler.com/articles/nonDeterminism.html)
- [.NET: What is TimeProvider](https://learn.microsoft.com/en-us/dotnet/standard/datetime/timeprovider-overview)
- [pytest: Flaky tests](https://docs.pytest.org/en/stable/explanation/flaky.html)
