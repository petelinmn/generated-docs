---
title: "Flaky and deterministic tests"
lang: en
track: testing
kind: module
doc: overview
slug: 10-flaky-and-deterministic-tests
part: 2
levels: [1, 2, 3, 4]
tags: [flaky-tests, determinism, timeprovider, concurrency-testing]
versions: "Python 3.15, pytest 9, .NET 11, Microsoft.Extensions.TimeProvider.Testing 10"
status: draft
updated: 2026-12-16
---

# Flaky and deterministic tests

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A **flaky test** passes and fails on the same code. The causes: time, randomness, order and shared state, races, the network. The cure is to make the sources of uncertainty **controllable**: inject clocks and random generators, wait for a condition and not for time.

## Key ideas

- The same code gives the same result
- Inject clocks and randomness
- Wait for a condition
- Races exist in production too
- Retries hide

## Minimal example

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

## When you need this

- **Needed:** any CI where a failure must mean a bug.
- **Unfit:** retries as a permanent solution.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | time, randomness, a race |
| [2. Advanced](advanced.en.md) | waiting, TimeProvider, causes |
| [3. Expert](expert.en.md) | CI, quarantine, races |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: test organisation](../11-test-organisation/overview.en.md)
- [Testing distributed systems](../../../distributed-systems/modules/16-testing-distributed-systems/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Track glossary](../../glossary.en.md)
