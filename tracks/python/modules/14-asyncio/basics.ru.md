---
title: "Asyncio: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 14-asyncio
part: 2
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Asyncio: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [07 · Итераторы и генераторы](../07-iterators-and-generators/basics.ru.md) и [06 · Исключения](../06-exceptions-and-context-managers/basics.ru.md). Примеры запускались на Python 3.15.2; время округлено до десятых.

## Конкурентность без потоков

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

Три «запроса» по 0.3 с заняли около 0.3 с: пока один ждёт, выполняются другие. Это **конкурентность** — задачи чередуются в одном потоке. **Параллелизм** — одновременное выполнение на разных ядрах — даёт модуль [15 · Потоки и процессы](../15-concurrency/overview.ru.md).

| | asyncio | Потоки | Процессы |
|---|---|---|---|
| Ускоряет | ввод-вывод | ввод-вывод | вычисления |
| Переключение | только на `await` | в любой момент | — |
| Цена задачи | очень дёшево (тысячи) | дороже (десятки–сотни) | дорого |

## Корутины

```python
import asyncio


async def greet() -> str:
    return "hello"


coro = greet()                  # calling does NOT run the body
print(type(coro).__name__)
print(asyncio.run(coro))        # the event loop runs it
```

```text
coroutine
hello
```

`async def` — корутинная функция; её вызов создаёт **корутину**, но не выполняет тело. Выполнить её можно:

- `await coro` — внутри другой корутины;
- `asyncio.run(coro)` — точка входа программы: создаёт цикл событий, выполняет корутину и закрывает цикл;
- `asyncio.create_task(coro)` — запланировать как задачу.

`await` можно писать только внутри `async def`.

## Последовательно и конкурентно

```python
import asyncio
import time


async def step(n: int) -> int:
    await asyncio.sleep(0.2)
    return n


async def sequential() -> list[int]:
    return [await step(1), await step(2), await step(3)]     # one after another


async def concurrent() -> list[int]:
    return list(await asyncio.gather(step(1), step(2), step(3)))


for fn in (sequential, concurrent):
    start = time.perf_counter()
    print(fn.__name__, asyncio.run(fn()), f"{time.perf_counter() - start:.1f}s")
```

```text
sequential [1, 2, 3] 0.6s
concurrent [1, 2, 3] 0.2s
```

`await` подряд — последовательно: каждый шаг ждёт предыдущий. `gather` запускает все корутины сразу и возвращает результаты в **порядке аргументов**.

## Задачи

```python
import asyncio


async def worker(name: str) -> str:
    print(f"  {name} started")
    await asyncio.sleep(0.1)
    print(f"  {name} finished")
    return name


async def main() -> None:
    task = asyncio.create_task(worker("background"))   # scheduled right away
    print("main keeps going")
    await asyncio.sleep(0)                              # give the loop a chance
    print("main does other work")
    print("result:", await task)


asyncio.run(main())
```

```text
main keeps going
  background started
main does other work
  background finished
result: background
```

`create_task` планирует корутину сразу, но она начнёт выполняться, когда текущая корутина отдаст управление (`await`). `await task` ждёт результат.

## Ошибки в gather

```python
import asyncio


async def ok() -> str:
    await asyncio.sleep(0.1)
    return "ok"


async def boom() -> str:
    raise ValueError("boom")


async def main() -> None:
    print(await asyncio.gather(ok(), boom(), return_exceptions=True))
    try:
        await asyncio.gather(ok(), boom())
    except ValueError as e:
        print("first error propagated:", e)


asyncio.run(main())
```

```text
['ok', ValueError('boom')]
first error propagated: boom
```

По умолчанию первое исключение пробрасывается из `gather`, но остальные корутины продолжают работать. `return_exceptions=True` возвращает исключения в списке результатов. Для надёжной обработки ошибок есть `TaskGroup` ([продвинутая теория](advanced.ru.md#taskgroup)).

## Блокирующие вызовы

```python
import asyncio
import time


async def bad(n: int) -> None:
    time.sleep(0.2)             # blocks the whole event loop


async def good(n: int) -> None:
    await asyncio.sleep(0.2)


async def run_three(fn) -> None:
    await asyncio.gather(*(fn(i) for i in range(3)))


for fn in (bad, good):
    start = time.perf_counter()
    asyncio.run(run_three(fn))
    print(f"{fn.__name__}: {time.perf_counter() - start:.1f}s")
```

```text
bad: 0.6s
good: 0.2s
```

`time.sleep` блокирует поток, и цикл событий стоит: три задачи выполнились последовательно. Та же проблема с `requests`, синхронными драйверами БД, тяжёлыми вычислениями. Решения: асинхронные библиотеки (`httpx.AsyncClient`, `asyncpg`) или `asyncio.to_thread` ([продвинутая теория](advanced.ru.md#to_thread)).

## Частые ошибки

- Забытый `await`: корутина не выполняется (Python предупреждает `RuntimeWarning: coroutine ... was never awaited`).
- Блокирующие вызовы внутри `async def`.
- `asyncio.run` внутри уже работающего цикла (например, в Jupyter) — `RuntimeError`.
- Ожидание, что asyncio ускорит вычисления.
- `await` в цикле там, где нужен `gather`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): TaskGroup, тайм-ауты, отмена, очереди
- [C#: async/await](../../../csharp/modules/10-async-await/basics.ru.md) — похожий синтаксис, но задачи `Task` запускаются сразу и есть пул потоков

## Источники

- [asyncio — Asynchronous I/O](https://docs.python.org/3/library/asyncio.html)
- [Coroutines and Tasks](https://docs.python.org/3/library/asyncio-task.html)
- [asyncio.run](https://docs.python.org/3/library/asyncio-runner.html#asyncio.run)
- [asyncio.gather](https://docs.python.org/3/library/asyncio-task.html#asyncio.gather)
- [Developing with asyncio](https://docs.python.org/3/library/asyncio-dev.html)
