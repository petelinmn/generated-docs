---
title: "06 · Асинхронность: экспертная теория"
lang: ru
track: fastapi
kind: module
doc: expert
slug: 06-async-and-concurrency
part: 2
tags: [fastapi, asyncio, event-loop, thread-pool, concurrency]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Асинхронность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Процессы, цикл, потоки

```mermaid
flowchart TD
  S[server] --> W1[worker process 1]
  S --> W2[worker process 2]
  W1 --> L1[event loop] --> T1["thread pool (40)"]
  W2 --> L2[event loop] --> T2["thread pool (40)"]
```

`fastapi run --workers 4` или `uvicorn --workers 4` запускает несколько процессов: память у них раздельная, поэтому счётчики и кэш в переменных не общие. Пул соединений создаётся в каждом, и его размер умножается на число процессов.

## Где что выполняется

| Объявление | Где |
|---|---|
| `async def` обработчик и зависимость | цикл событий |
| `def` обработчик и зависимость | пул потоков |
| `async def` фоновая задача | цикл событий |
| `def` фоновая задача | пул потоков |

## Подвохи

- Один `async def` с блокирующим вызовом заметен только под нагрузкой. Режим отладки asyncio (`PYTHONASYNCIODEBUG=1`) пишет о долгих шагах цикла.
- Отменить поток нельзя: таймаут вокруг `run_in_threadpool` не прерывает начатый блокирующий вызов.
- Корутину без ссылки, запущенную через `create_task`, может удалить сборщик мусора: ссылку хранят.
- `Lock` из `asyncio` действует только внутри одного процесса и цикла.
- При GIL потоки не ускоряют вычисления на Python; сборки со свободными потоками — отдельный случай.

## Вопросы с собеседований

<details>
<summary>Чем отличаются `def` и `async def` в FastAPI?</summary>


Поток пула или цикл событий.


</details>

<details>
<summary>Что будет от `time.sleep` в `async def`?</summary>


Встанут все запросы процесса.


</details>

<details>
<summary>Сколько потоков в пуле по умолчанию?</summary>


40.


</details>

<details>
<summary>Как вызвать блокирующую функцию из корутины?</summary>


`run_in_threadpool` или `asyncio.to_thread`.


</details>

<details>
<summary>Как выполнить два вызова одновременно?</summary>


`TaskGroup` или `gather`.


</details>

<details>
<summary>`gather` и `TaskGroup` при ошибке?</summary>


`TaskGroup` отменяет остальные задачи; `gather` — нет.


</details>

<details>
<summary>Надёжны ли `BackgroundTasks`?</summary>


Нет: живут в памяти процесса.


</details>

<details>
<summary>Что делать с тяжёлым расчётом?</summary>


Отдельный процесс или очередь.


</details>

<details>
<summary>Общий ли кэш в переменной у нескольких workers?</summary>


Нет.


</details>

<details>
<summary>Прервёт ли таймаут блокирующий вызов в потоке?</summary>


Нет.


</details>

## Чек-лист code review

- В `async def` нет блокирующих вызовов.
- У внешних вызовов есть таймауты.
- Долгое и важное не в `BackgroundTasks`.
- Размер пула базы учитывает число процессов.
- Состояние между запросами не хранится в переменных.

## Связанные материалы

- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Server workers](https://fastapi.tiangolo.com/deployment/server-workers/)
- [Developing with asyncio](https://docs.python.org/3/library/asyncio-dev.html)
- [AnyIO: working with threads](https://anyio.readthedocs.io/en/stable/threads.html)
