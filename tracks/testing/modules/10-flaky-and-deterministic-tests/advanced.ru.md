---
title: "Нестабильные и детерминированные тесты: продвинутая теория"
lang: ru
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

# Нестабильные и детерминированные тесты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Ждать условие, а не время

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

`sleep(1)` либо слишком мал на загруженном CI, либо тратит время впустую.

## TimeProvider в .NET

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

`FakeTimeProvider` двигает время вручную — таймеры и задержки, созданные через него, срабатывают сразу.

## Причины и лечение

| Причина | Лечение |
|---|---|
| текущее время, часовой пояс | внедрить часы, UTC |
| случайные числа, GUID | внедрить генератор |
| порядок тестов, общее состояние | изоляция; запуск в случайном порядке |
| гонки и асинхронность | события, ожидание условия |
| сеть и внешние сервисы | дублёры, контейнеры |
| порядок `set`, неупорядоченный SQL | сортировать перед сравнением, `order by` |
| локаль | явная культура (`CultureInfo.InvariantCulture`) |

## Как найти

Запускать тесты много раз (`pytest --count` из `pytest-repeat`), в случайном порядке (`pytest-randomly`), параллельно (`-n auto`), в UTC и другой локали.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Martin Fowler: Eradicating Non-Determinism in Tests](https://martinfowler.com/articles/nonDeterminism.html)
- [.NET: What is TimeProvider](https://learn.microsoft.com/en-us/dotnet/standard/datetime/timeprovider-overview)
- [pytest: Flaky tests](https://docs.pytest.org/en/stable/explanation/flaky.html)
