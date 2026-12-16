---
title: "Flaky and deterministic tests: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 10-flaky-and-deterministic-tests
part: 2
tags: [flaky-tests, determinism, timeprovider, concurrency-testing]
versions: "Python 3.15, pytest 9, .NET 11, Microsoft.Extensions.TimeProvider.Testing 10"
status: draft
updated: 2026-12-16
---

# Flaky and deterministic tests: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Wait for a condition, not for time

```python
import threading
import time


def wait_until(condition, timeout=2.0, interval=0.01):
    deadline = time.monotonic() + timeout
    while time.monotonic() < deadline:
        if condition():
            return
        time.sleep(interval)
    raise AssertionError(f"condition not met within {timeout}s")


def test_background_job_finishes():
    done = threading.Event()
    threading.Timer(0.05, done.set).start()
    wait_until(done.is_set)


def test_event_is_even_better():
    done = threading.Event()
    threading.Timer(0.05, done.set).start()
    assert done.wait(timeout=2)  # no polling at all
```

```text
..                                                                       [100%]
2 passed in 0.73s
```

`sleep(1)` is either too small on a loaded CI or wastes time.

## TimeProvider in .NET

```csharp
#:package xunit.v3@3.*
#:package Microsoft.Extensions.TimeProvider.Testing@10.*
#:property OutputType=Exe
#:property PublishAot=false

using Microsoft.Extensions.Time.Testing;
using Xunit;

public class Session(TimeProvider clock)
{
    private readonly DateTimeOffset _started = clock.GetUtcNow();
    public bool Expired => clock.GetUtcNow() - _started >= TimeSpan.FromMinutes(30);
}

public class SessionTests
{
    [Fact]
    public void Expires_after_30_minutes()
    {
        var clock = new FakeTimeProvider();
        var session = new Session(clock);

        clock.Advance(TimeSpan.FromMinutes(29));
        Assert.False(session.Expired);

        clock.Advance(TimeSpan.FromMinutes(1));
        Assert.True(session.Expired);
    }
}
```

```text
xUnit.net v3 In-Process Runner v3.2.2+728c1dce01 (64-bit .NET 11.0.0)
  Discovering: time_tests
  Discovered:  time_tests
  Starting:    time_tests
  Finished:    time_tests (ID = 'f9b1a8d9d0985a10c09b32c819ae66b92da8e1e655ceeaea104b83c246ccdba0')
=== TEST EXECUTION SUMMARY ===
   time_tests  Total: 1, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0, Time: 0,101s
```

`FakeTimeProvider` moves time by hand — timers and delays created through it fire at once.

## Causes and cures

| Cause | Cure |
|---|---|
| current time, time zone | inject a clock, UTC |
| random numbers, GUIDs | inject a generator |
| test order, shared state | isolation; run in random order |
| races and asynchrony | events, waiting for a condition |
| network and external services | doubles, containers |
| `set` order, unordered SQL | sort before comparing, `order by` |
| locale | an explicit culture (`CultureInfo.InvariantCulture`) |

## How to find them

Run tests many times (`pytest --count` from `pytest-repeat`), in random order (`pytest-randomly`), in parallel (`-n auto`), in UTC and another locale.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Martin Fowler: Eradicating Non-Determinism in Tests](https://martinfowler.com/articles/nonDeterminism.html)
- [.NET: What is TimeProvider](https://learn.microsoft.com/en-us/dotnet/standard/datetime/timeprovider-overview)
- [pytest: Flaky tests](https://docs.pytest.org/en/stable/explanation/flaky.html)
