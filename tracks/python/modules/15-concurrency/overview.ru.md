---
title: "Потоки и процессы"
lang: ru
track: python
kind: module
doc: overview
slug: 15-concurrency
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-09
---

# Потоки и процессы

🌐 **Русский** · [English](overview.en.md)

> Потоки и процессы в Python: GIL, `threading`, `concurrent.futures`, `multiprocessing`, синхронизация и выбор между потоками, процессами и asyncio.

## Коротко

**Поток** — независимая последовательность выполнения внутри процесса с общей памятью. **Процесс** — отдельная программа со своей памятью и своим интерпретатором. В обычной сборке CPython есть **GIL**: Python-код в одном процессе выполняется только одним потоком одновременно. Поэтому потоки ускоряют ожидание ввода-вывода, а для вычислений нужны процессы. Удобный интерфейс к обоим — `concurrent.futures`.

## Ключевые идеи

- I/O → потоки (или asyncio), CPU → процессы.
- `ThreadPoolExecutor`/`ProcessPoolExecutor`: `submit`, `map`, `Future`, `as_completed`.
- Общие данные между потоками защищают `Lock`; лучше обмениваться через `queue.Queue`.
- Процессы не делят память: данные сериализуются (`pickle`), нужен `if __name__ == "__main__":`.
- Free-threaded сборка (3.14+) и субинтерпретаторы — новые способы параллелизма.

## Минимальный пример

```python
import time
from concurrent.futures import ThreadPoolExecutor


def download(n: int) -> int:
    time.sleep(0.3)                 # I/O wait: the GIL is released
    return n * 10


start = time.perf_counter()
with ThreadPoolExecutor(max_workers=5) as pool:
    results = list(pool.map(download, range(5)))
print(results, f"{time.perf_counter() - start:.1f}s")     # ~0.3, not 1.5
```

```text
[0, 10, 20, 30, 40] 0.3s
```

## Когда применять и когда нет

| Задача | Инструмент |
|---|---|
| Сотни сетевых запросов | asyncio ([14](../14-asyncio/overview.ru.md)) |
| Несколько блокирующих вызовов, синхронные библиотеки | `ThreadPoolExecutor` |
| Тяжёлые вычисления на чистом Python | `ProcessPoolExecutor` |
| Векторные вычисления | NumPy (освобождает GIL) |
| Фоновые задачи веб-приложения | очередь задач (рецепт) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | GIL, потоки и процессы, ThreadPoolExecutor и ProcessPoolExecutor, futures, когда что выбирать |
| [2. Продвинутая теория](advanced.ru.md) | гонки и Lock, очереди, Event, thread-local, map и chunksize, ошибки и тайм-ауты в пулах, обмен данными между процессами |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [14 · Asyncio](../14-asyncio/overview.ru.md)
- Дальше: [16 · Упаковка и публикация](../16-packaging/overview.ru.md), [18 · Производительность](../18-performance/overview.ru.md)
- Аналоги: [C#: многопоточность](../../../csharp/modules/18-concurrency/overview.ru.md), [C#: примитивы синхронизации](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md), [JavaScript: цикл событий и конкурентность](../../../javascript/modules/13-event-loop-and-concurrency/overview.ru.md)
- [Синхронизация и context в Go](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Многопоточность в Rust](../../../rust/modules/12-concurrency/overview.ru.md)
- что под потоками: когерентность и модели памяти: [Многоядерность и модели памяти](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)
- как ОС устроила процессы и потоки: [Процессы и потоки](../../../operating-systems/modules/02-processes-and-threads/overview.ru.md)
- мьютексы, семафоры и условные переменные: [Синхронизация](../../../operating-systems/modules/04-synchronization/overview.ru.md)
