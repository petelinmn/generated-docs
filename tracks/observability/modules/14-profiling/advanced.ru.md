---
title: "Непрерывное профилирование: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 14-profiling
part: 3
tags: [observability, profiling, cpu, memory, flame-graph]
versions: "Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Непрерывное профилирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Память

`memory.py`:

```python
import tracemalloc

tracemalloc.start()
before = tracemalloc.take_snapshot()
cache = {}
for i in range(20_000):
    cache[f"request-{i}"] = bytearray(1000)        # a cache without a limit
after = tracemalloc.take_snapshot()

top = after.compare_to(before, "lineno")[0]
print(f"line {top.traceback[0].lineno}: +{top.size_diff / 1024**2:.0f} MiB in {top.count_diff:,} blocks")
```

```text
line 7: +22 MiB in 60,001 blocks
```

`tracemalloc` сравнивает два снимка и называет строку, где память выросла: здесь кэш без предела.

## .NET: сколько выделено

`alloc.cs`:

```csharp
#:property PublishAot=false
#:property Optimize=true
using System.Text;

static long Allocated(Func<string> work)
{
    var before = GC.GetAllocatedBytesForCurrentThread();
    work();
    return GC.GetAllocatedBytesForCurrentThread() - before;
}

var concat = Allocated(() => { var s = ""; for (var i = 0; i < 5_000; i++) s += "x"; return s; });
var builder = Allocated(() => { var b = new StringBuilder(); for (var i = 0; i < 5_000; i++) b.Append('x'); return b.ToString(); });

Console.WriteLine(FormattableString.Invariant($"concatenation: {concat / 1024:N0} KiB"));
Console.WriteLine(FormattableString.Invariant($"StringBuilder: {builder / 1024:N0} KiB"));
```

```text
concatenation: 24,540 KiB
StringBuilder: 26 KiB
```

Конкатенация в цикле создаёт новую строку на каждом шаге.

## Инструменты в продакшене

| Задача | Python | .NET |
|---|---|---|
| выборочный профиль без остановки | `py-spy` | `dotnet-trace` |
| счётчики | — | `dotnet-counters` |
| дамп памяти | — | `dotnet-dump`, `dotnet-gcdump` |

> ⚠️ Проверить: `py-spy`, инструменты `dotnet-*` и Pyroscope здесь не запускались.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Python: The Python profilers](https://docs.python.org/3/library/profile.html)
- [Python: tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
- [.NET: diagnostics tools](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/tools-overview)
- [Grafana Pyroscope](https://grafana.com/docs/pyroscope/latest/)
- [OpenTelemetry: Profiles](https://opentelemetry.io/docs/concepts/signals/profiles/)
