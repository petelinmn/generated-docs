---
title: "Asyncio"
lang: ru
track: python
kind: module
doc: overview
slug: 14-asyncio
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-09
---

# Asyncio

🌐 **Русский** · [English](overview.en.md)

> asyncio — встроенная библиотека асинхронного программирования: корутины `async def`, `await`, цикл событий и задачи для конкурентного ввода-вывода в одном потоке.

## Коротко

Когда программа ждёт сеть или диск, процессор простаивает. asyncio позволяет за это время выполнять другие задачи: корутина доходит до `await` медленной операции, отдаёт управление **циклу событий**, а тот переключается на готовую задачу. Сотни сетевых запросов выполняются конкурентно в одном потоке. Для вычислений asyncio не ускоряет — для них нужны процессы ([15 · Потоки и процессы](../15-concurrency/overview.ru.md)).

## Ключевые идеи

- `async def` создаёт корутину, `await` ждёт её, `asyncio.run` запускает цикл событий.
- `gather` и `TaskGroup` выполняют корутины конкурентно.
- Блокирующие вызовы (`time.sleep`, `requests`) останавливают всё — используйте асинхронные библиотеки или `to_thread`.
- Тайм-ауты — `asyncio.timeout`, ограничение конкурентности — `Semaphore`, конвейеры — `Queue`.
- Отмена приходит как `CancelledError` в точке `await`; её нужно пробрасывать.
- Переключения бывают только на `await` — но гонки между `await` всё равно возможны.

## Минимальный пример

```python
import asyncio
import time


async def fetch(name: str, delay: float) -> str:
    await asyncio.sleep(delay)          # a non-blocking wait: the loop runs others
    return f"{name} done"


async def main() -> None:
    start = time.perf_counter()
    results = await asyncio.gather(fetch("a", 0.3), fetch("b", 0.3), fetch("c", 0.3))
    print(results)
    print(f"elapsed ≈ {time.perf_counter() - start:.1f}s")   # ~0.3, not 0.9


asyncio.run(main())
```

```text
['a done', 'b done', 'c done']
elapsed ≈ 0.3s
```

## Когда применять и когда нет

| Задача | Подход |
|---|---|
| Много сетевых запросов, веб-сервер, боты, WebSocket | asyncio |
| Вычисления на CPU | `ProcessPoolExecutor`, NumPy |
| Пара блокирующих вызовов в асинхронном коде | `asyncio.to_thread` |
| Простой скрипт с одним запросом | синхронный код |
| Библиотека есть только синхронная | потоки или `to_thread` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | корутины, async/await, asyncio.run, конкурентность против параллелизма, gather, create_task, блокирующие вызовы |
| [2. Продвинутая теория](advanced.ru.md) | TaskGroup, тайм-ауты, отмена, Semaphore, Queue, to_thread, асинхронные итераторы и контекстные менеджеры, as_completed |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [13 · Продвинутое тестирование](../13-testing-advanced/overview.ru.md), [07 · Итераторы и генераторы](../07-iterators-and-generators/overview.ru.md)
- Дальше: [15 · Потоки и процессы](../15-concurrency/overview.ru.md), [19 · Веб на FastAPI](../19-web-fastapi/overview.ru.md)
- Рецепт: асинхронный скрапер
- Аналоги: [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md), [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/overview.ru.md), [JavaScript: цикл событий](../../../javascript/modules/13-event-loop-and-concurrency/overview.ru.md)
- [Рецепт: асинхронный скрейпер](../../recipes/async-scraper/overview.ru.md)
- [Горутины и каналы Go](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Async и Tokio в Rust](../../../rust/modules/13-async-and-tokio/overview.ru.md)
- что делает цикл событий на уровне ОС: [Ввод-вывод и асинхронность](../../../operating-systems/modules/09-io-and-async/overview.ru.md)
Асинхронный клиент Redis: [redis-py](../../../redis/libraries/redis-py/overview.ru.md) (`redis.asyncio`).
- Аналог в C#: [справочник асинхронности .NET](../../../csharp/modules/10a-async-catalog/overview.ru.md)
- [06 · Асинхронность (FastAPI)](../../../fastapi/modules/06-async-and-concurrency/overview.ru.md)
- [01 · Future и исполнитель (Rust async)](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)
- [06 · Потоки значений (Rust async)](../../../rust-async/modules/06-streams/overview.ru.md)
- [12 · Асинхронность и фоновые задачи (Django)](../../../django/modules/12-async-and-tasks/overview.ru.md)
- [09 · Асинхронный доступ (SQLAlchemy)](../../../sqlalchemy/modules/09-asyncio/overview.ru.md)
