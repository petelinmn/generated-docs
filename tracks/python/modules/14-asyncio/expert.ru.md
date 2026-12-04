---
title: "Asyncio: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 14-asyncio
part: 2
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Asyncio: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Справочник

| Функция | Назначение |
|---|---|
| `asyncio.run(coro, debug=)`, `asyncio.Runner` | точка входа |
| `create_task(coro, name=)`, `TaskGroup` | задачи |
| `gather(*aws, return_exceptions=)` | ждать все, результаты по порядку |
| `wait(aws, return_when=)` | ждать с условием (`FIRST_COMPLETED`, `FIRST_EXCEPTION`, `ALL_COMPLETED`) |
| `as_completed(aws)` | по мере готовности |
| `timeout(s)`, `timeout_at(when)`, `wait_for(aw, s)` | тайм-ауты |
| `shield(aw)` | защитить от отмены снаружи |
| `sleep(s)`, `sleep(0)` | ждать; уступить управление |
| `to_thread(f, *a)`, `loop.run_in_executor(ex, f, *a)` | блокирующий код |
| `Lock`, `Semaphore`, `BoundedSemaphore`, `Event`, `Condition`, `Barrier` | синхронизация |
| `Queue`, `PriorityQueue`, `LifoQueue` | очереди |
| `current_task()`, `all_tasks()` | интроспекция |
| `eager_task_factory` | задачи, выполняемые сразу до первого `await` (3.12+) |

## Внутреннее устройство

- **Цикл событий** держит очередь готовых колбэков и опрашивает ОС (`select`/`epoll`/IOCP), какие сокеты готовы. На каждой итерации он выполняет готовые колбэки до конца.
- **Future** — объект «результат будет позже»; **Task** — Future, который выполняет корутину: вызывает `coro.send(None)` до следующего `await` незавершённого Future и подписывается на его завершение.
- Корутины — родственники генераторов: `await` под капотом — это `yield from` по Future ([07 · Итераторы и генераторы](../07-iterators-and-generators/expert.ru.md)).

```python
import asyncio


async def main() -> None:
    loop = asyncio.get_running_loop()
    print(type(loop).__name__)
    fut = loop.create_future()
    loop.call_later(0.05, fut.set_result, "set by a callback")
    print(await fut)
    task = asyncio.current_task()
    print(type(task).__name__, isinstance(task, asyncio.Future))


asyncio.run(main())
```

```text
ProactorEventLoop
set by a callback
Task True
```

На Windows цикл по умолчанию — `ProactorEventLoop` (IOCP), на Linux и macOS — `SelectorEventLoop` (epoll/kqueue).

- **Переключение происходит только на `await`**, который действительно приостанавливает задачу. `await asyncio.sleep(0)` — явная уступка:

```python
import asyncio


async def worker(name: str) -> None:
    for i in range(2):
        print(f"{name}{i}", end=" ")
        await asyncio.sleep(0)                     # a suspension point: switch here


async def main() -> None:
    await asyncio.gather(worker("a"), worker("b"), worker("c"))
    print()


asyncio.run(main())
```

```text
a0 b0 c0 a1 b1 c1 
```

- **Eager tasks** (3.12+) выполняют корутину синхронно до первой настоящей приостановки — если она завершилась сразу (кэш), задача не попадает в планировщик:

```python
import asyncio


async def cached() -> str:
    return "from cache"                            # completes without suspending


async def main() -> None:
    loop = asyncio.get_running_loop()
    loop.set_task_factory(asyncio.eager_task_factory)   # 3.12+
    task = asyncio.create_task(cached())
    print("done before the first await:", task.done(), task.result())


asyncio.run(main())
```

```text
done before the first await: True from cache
```

- В Python 3.14 появилась интроспекция работающей программы: `python -m asyncio ps PID` и `python -m asyncio pstree PID` показывают дерево задач.

## Подвохи

### Гонки без потоков

```python
import asyncio

balance = 100


async def withdraw(amount: int) -> None:
    global balance
    if balance >= amount:
        await asyncio.sleep(0)                     # a switch between check and act
        balance -= amount


async def main() -> None:
    await asyncio.gather(withdraw(80), withdraw(80))
    print("balance:", balance)


asyncio.run(main())
```

```text
balance: -60
```

Обе задачи проверили баланс до того, как кто-то списал деньги: между проверкой и действием был `await`. С блокировкой:

```python
import asyncio

balance = 100
lock = asyncio.Lock()


async def withdraw(amount: int) -> None:
    global balance
    async with lock:                               # check-and-act is atomic now
        if balance >= amount:
            await asyncio.sleep(0)
            balance -= amount


async def main() -> None:
    await asyncio.gather(withdraw(80), withdraw(80))
    print("balance:", balance)


asyncio.run(main())
```

```text
balance: 20
```

### Забытый await

```python
import asyncio


async def save() -> None:
    print("saved")


async def main() -> None:
    save()                      # forgot await: nothing happens
    print("main finished")


asyncio.run(main())
```

```text
main finished
snippet.py:9: RuntimeWarning: coroutine 'save' was never awaited
  save()                      # forgot await: nothing happens
RuntimeWarning: Enable tracemalloc to get the object allocation traceback
```

### Ссылки на фоновые задачи

```python
import asyncio

background: set[asyncio.Task] = set()


async def job(n: int) -> None:
    await asyncio.sleep(0.01)
    print("job", n, "done")


async def main() -> None:
    for n in range(2):
        task = asyncio.create_task(job(n))
        background.add(task)                       # keep a strong reference
        task.add_done_callback(background.discard)
    await asyncio.sleep(0.05)


asyncio.run(main())
```

```text
job 0 done
job 1 done
```

Цикл событий хранит на задачи только слабые ссылки. Задача, на которую никто не ссылается, может быть удалена сборщиком мусора посреди работы. Храните ссылки (множество + `add_done_callback`) или используйте `TaskGroup`.

### Проглоченная отмена

```python
import asyncio


async def stubborn() -> str:
    try:
        await asyncio.sleep(10)
    except asyncio.CancelledError:
        return "swallowed"                         # cancellation is lost


async def main() -> None:
    try:
        async with asyncio.timeout(0.1):
            print("result:", await stubborn())
    except TimeoutError:
        print("timed out")
    print("no TimeoutError: the block finished as if nothing happened")


asyncio.run(main())
```

```text
result: swallowed
no TimeoutError: the block finished as if nothing happened
```

Тайм-аут отменил задачу, но корутина поймала `CancelledError` и вернула значение — `asyncio.timeout` не превратил отмену в `TimeoutError`, и код продолжил работу, как будто ничего не произошло. `CancelledError` наследует `BaseException` (с 3.8), поэтому `except Exception` его не ловит, но явный `except CancelledError` без `raise` ломает отмену и тайм-ауты.

### Режим отладки

```python
import asyncio
import logging
import time

logging.basicConfig(level=logging.WARNING, format="%(levelname)s %(message)s")


async def main() -> None:
    asyncio.get_running_loop().slow_callback_duration = 0.05
    time.sleep(0.1)                                # blocking call


asyncio.run(main(), debug=True)
```

```text
WARNING Executing <Task finished name='Task-1' coro=<main() done, defined at snippet.py:8> result=None created at .../Lib/asyncio/runners.py:110> took 0.10… seconds
```

В режиме отладки цикл логирует колбэки и шаги задач, выполнявшиеся дольше `slow_callback_duration` (по умолчанию 0.1 с), и предупреждает о корутинах без `await`. Путь и время в выводе сокращены.

### contextvars

```python
import asyncio
import contextvars

request_id = contextvars.ContextVar("request_id", default="-")


async def log(msg: str) -> None:
    await asyncio.sleep(0.01)
    print(f"[{request_id.get()}] {msg}")


async def handle(rid: str) -> None:
    request_id.set(rid)                            # each task has its own context copy
    await log("start")
    await log("end")


async def main() -> None:
    await asyncio.gather(handle("req-1"), handle("req-2"))
    print("outside:", request_id.get())


asyncio.run(main())
```

```text
[req-1] start
[req-2] start
[req-1] end
[req-2] end
outside: -
```

Каждая задача получает копию контекста при создании, поэтому значения `ContextVar` не смешиваются между конкурентными запросами — так работают идентификаторы запросов в логах и транзакции.

## Компромиссы и альтернативы

- **asyncio или потоки**: asyncio масштабируется до тысяч соединений и делает точки переключения явными; потоки проще со сторонним синхронным кодом.
- **«Цветные» функции**: асинхронный код заражает вызывающих — `async` распространяется вверх. Смешивать проще через `to_thread` и отдельные синхронные/асинхронные API.
- **Библиотеки**: `anyio` и `trio` — альтернативы со строгой структурной конкурентностью; `uvloop` — более быстрый цикл событий для Linux/macOS.
- **Свободные потоки (free-threaded Python 3.13+)**: снимают GIL для потоков, но не заменяют asyncio для огромного числа соединений.

## Вопросы с собеседований

<details><summary>1. Чем конкурентность отличается от параллелизма?</summary>

Конкурентность — несколько задач выполняются вперемешку, переключаясь в точках ожидания (один поток, asyncio). Параллелизм — одновременно на нескольких ядрах (процессы, потоки без GIL). asyncio ускоряет ввод-вывод, а не вычисления.

→ [basics](basics.ru.md#конкурентность-без-потоков)

</details>

<details><summary>2. Что происходит при вызове `async def` функции?</summary>

Создаётся объект корутины, тело не выполняется. Выполняет его цикл событий: через `await`, `asyncio.run` или задачу.

→ [basics](basics.ru.md#корутины)

</details>

<details><summary>3. Чем `await coro` отличается от `create_task(coro)`?</summary>

`await` выполняет корутину сейчас и ждёт результата; `create_task` планирует её параллельно с текущим кодом и сразу возвращает задачу.

→ [basics](basics.ru.md#задачи)

</details>

<details><summary>4. Почему `time.sleep` в корутине — ошибка?</summary>

Он блокирует единственный поток, и цикл событий не может выполнять другие задачи. Нужно `await asyncio.sleep` или `asyncio.to_thread` для блокирующего кода.

→ [basics](basics.ru.md#блокирующие-вызовы)

</details>

<details><summary>5. Чем `TaskGroup` лучше `gather`?</summary>

Структурная конкурентность: при ошибке одной задачи остальные отменяются, все ошибки собираются в `ExceptionGroup`, задачи не «утекают» за пределы блока.

→ [advanced](advanced.ru.md#taskgroup)

</details>

<details><summary>6. Как ограничить число одновременных запросов?</summary>

`asyncio.Semaphore(n)` и `async with sem:` вокруг запроса; для HTTP — ещё лимиты пула соединений клиента.

→ [advanced](advanced.ru.md#semaphore)

</details>

<details><summary>7. Как работает отмена?</summary>

`task.cancel()` поднимает `CancelledError` в точке `await` задачи. Задача может выполнить очистку, но должна пробросить исключение дальше.

→ [advanced](advanced.ru.md#отмена)

</details>

<details><summary>8. Почему `CancelledError` не наследует `Exception`?</summary>

С Python 3.8 он наследует `BaseException`, чтобы `except Exception` случайно не глотал отмену.

→ [expert](expert.ru.md#проглоченная-отмена)

</details>

<details><summary>9. Бывают ли гонки в asyncio?</summary>

Да: между проверкой и действием может стоять `await`, и другая задача изменит состояние. Защита — `asyncio.Lock` или отсутствие `await` в критической секции.

→ [expert](expert.ru.md#гонки-без-потоков)

</details>

<details><summary>10. Зачем хранить ссылку на задачу из `create_task`?</summary>

Цикл событий держит только слабые ссылки; задача без сильной ссылки может быть собрана сборщиком мусора до завершения.

→ [expert](expert.ru.md#ссылки-на-фоновые-задачи)

</details>

<details><summary>11. Как найти блокирующий код в асинхронном приложении?</summary>

Режим отладки (`asyncio.run(..., debug=True)` или `PYTHONASYNCIODEBUG=1`) логирует колбэки, которые выполнялись дольше `slow_callback_duration`.

→ [expert](expert.ru.md#режим-отладки)

</details>

<details><summary>12. Как передать «контекст запроса» без параметров?</summary>

`contextvars.ContextVar`: каждая задача получает копию контекста, значения не смешиваются между задачами.

→ [expert](expert.ru.md#contextvars)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [C#: async/await](../../../csharp/modules/10-async-await/expert.ru.md)
- [JavaScript: цикл событий и конкурентность](../../../javascript/modules/13-event-loop-and-concurrency/overview.ru.md)

## Источники

- [asyncio: Event Loop](https://docs.python.org/3/library/asyncio-eventloop.html)
- [asyncio: Futures](https://docs.python.org/3/library/asyncio-future.html)
- [asyncio.create_task (keep references)](https://docs.python.org/3/library/asyncio-task.html#asyncio.create_task)
- [asyncio: Debug mode](https://docs.python.org/3/library/asyncio-dev.html#debug-mode)
- [asyncio.eager_task_factory](https://docs.python.org/3/library/asyncio-task.html#asyncio.eager_task_factory)
- [contextvars: asyncio support](https://docs.python.org/3/library/contextvars.html#asyncio-support)
- [asyncio introspection (python -m asyncio ps)](https://docs.python.org/3/library/asyncio.html)
