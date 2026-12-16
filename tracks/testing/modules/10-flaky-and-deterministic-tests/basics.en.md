---
title: "Flaky and deterministic tests: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 10-flaky-and-deterministic-tests
part: 2
tags: [flaky-tests, determinism, timeprovider, concurrency-testing]
versions: "Python 3.15, pytest 9, .NET 11, Microsoft.Extensions.TimeProvider.Testing 10"
status: draft
updated: 2026-12-16
---

# Flaky and deterministic tests: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Test doubles](../03-test-doubles/overview.en.md) · **Time:** ~2 h

The module is about where flakiness comes from and how it is removed. The output is copied from a run: Python 3.15, the .NET 11 SDK.

## Time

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

```text
.                                                                        [100%]
1 passed in 0.53s
```

The clock is injected, so the 12:00 boundary is checked always and not only if the test runs at the right moment.

## Randomness

```python
import random


def shuffle_deck(rng: random.Random) -> list[int]:
    deck = list(range(10))
    rng.shuffle(deck)
    return deck


def test_same_seed_same_deck():
    assert shuffle_deck(random.Random(42)) == shuffle_deck(random.Random(42))


def test_shuffle_keeps_cards():
    assert sorted(shuffle_deck(random.Random(1))) == list(range(10))
```

```text
..                                                                       [100%]
2 passed in 0.53s
```

The generator is passed as a parameter with a known seed; properties are checked, not a particular permutation.

## A race

```python
import threading
import time

counter = 0


def increment():
    global counter
    value = counter
    time.sleep(0.001)  # widens the window between read and write
    counter = value + 1


threads = [threading.Thread(target=increment) for _ in range(50)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print("lost updates" if counter < 50 else "no lost updates", "| expected 50")
```

```text
lost updates | expected 50
```

`sleep` only widens the window; without it the race stays but shows up rarely — that is flakiness.

With a lock:

```python
import threading
import time

counter = 0
lock = threading.Lock()


def increment():
    global counter
    with lock:
        value = counter
        time.sleep(0.001)
        counter = value + 1


threads = [threading.Thread(target=increment) for _ in range(50)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print(counter)
```

```text
50
```

## What to remember

- The same code gives the same result
- Inject clocks and randomness
- Wait for a condition
- Races exist in production too
- Retries hide

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Martin Fowler: Eradicating Non-Determinism in Tests](https://martinfowler.com/articles/nonDeterminism.html)
- [.NET: What is TimeProvider](https://learn.microsoft.com/en-us/dotnet/standard/datetime/timeprovider-overview)
- [pytest: Flaky tests](https://docs.pytest.org/en/stable/explanation/flaky.html)
