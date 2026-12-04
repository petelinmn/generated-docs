---
title: "Потоки и процессы: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 15-concurrency
part: 2
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Потоки и процессы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2.

## Гонки и Lock

```python
import threading
import time

counter = 0


def increment(times: int) -> None:
    global counter
    for _ in range(times):
        value = counter
        time.sleep(0)               # a thread switch between read and write
        counter = value + 1


threads = [threading.Thread(target=increment, args=(1000,)) for _ in range(4)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print("expected 4000, got", counter, "| lost updates:", counter < 4000)
```

```text
expected 4000, got 1238 | lost updates: True
```

`time.sleep(0)` здесь лишь делает переключение между чтением и записью гарантированным; в реальном коде оно случается реже, но случается. Защита — блокировка вокруг всей операции «прочитать — изменить — записать»:

```python
import threading
import time

counter = 0
lock = threading.Lock()


def increment(times: int) -> None:
    global counter
    for _ in range(times):
        with lock:                  # read-modify-write is atomic now
            value = counter
            time.sleep(0)
            counter = value + 1


threads = [threading.Thread(target=increment, args=(1000,)) for _ in range(4)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print("expected 4000, got", counter)
```

```text
expected 4000, got 4000
```

| Примитив `threading` | Назначение |
|---|---|
| `Lock` | взаимное исключение |
| `RLock` | повторно захватываемая тем же потоком |
| `Semaphore(n)` | не больше `n` потоков |
| `Event` | флаг-сигнал между потоками |
| `Condition` | ожидание условия с уведомлением |
| `Barrier(n)` | дождаться, пока `n` потоков дойдут до точки |

## Очереди

```python
import queue
import threading

tasks: queue.Queue[int | None] = queue.Queue(maxsize=5)
results: list[int] = []
results_lock = threading.Lock()


def worker() -> None:
    while (n := tasks.get()) is not None:       # None is the stop signal
        with results_lock:
            results.append(n * n)
        tasks.task_done()
    tasks.task_done()


workers = [threading.Thread(target=worker) for _ in range(3)]
for w in workers:
    w.start()
for n in range(10):
    tasks.put(n)
for _ in workers:
    tasks.put(None)
tasks.join()
print(sorted(results))
```

```text
[0, 1, 4, 9, 16, 25, 36, 49, 64, 81]
```

`queue.Queue` потокобезопасна и даёт обратное давление (`maxsize`). Передавать данные через очередь проще и надёжнее, чем делить их под блокировками. `None` (или специальный объект) — сигнал остановки воркеров.

## Event

```python
import threading
import time

stop = threading.Event()


def heartbeat() -> None:
    beats = 0
    while not stop.wait(timeout=0.05):          # sleeps, but wakes up on stop.set()
        beats += 1
    print("heartbeat stopped after", "several" if beats >= 2 else beats, "beats")


t = threading.Thread(target=heartbeat)
t.start()
time.sleep(0.2)
stop.set()
t.join()
```

```text
heartbeat stopped after several beats
```

`Event.wait(timeout)` одновременно и пауза, и проверка флага остановки — поток реагирует на `set()` сразу, а не после полного `sleep`. Так корректно останавливают фоновые потоки.

## thread-local

```python
import threading
from concurrent.futures import ThreadPoolExecutor

ctx = threading.local()                         # each thread sees its own attributes


def handle(request_id: int) -> str:
    ctx.request_id = request_id
    return f"thread handled {ctx.request_id}"


with ThreadPoolExecutor(max_workers=2) as pool:
    print(list(pool.map(handle, [1, 2, 3])))
```

```text
['thread handled 1', 'thread handled 2', 'thread handled 3']
```

`threading.local()` хранит значения отдельно для каждого потока — например, соединение с БД на поток. В asyncio для того же используют `contextvars`.

## Ошибки и тайм-ауты в пулах

```python
from concurrent.futures import ThreadPoolExecutor, TimeoutError
import time


def parse(x: str) -> int:
    return int(x)


with ThreadPoolExecutor() as pool:
    results = pool.map(parse, ["1", "2", "x", "4"])
    try:
        for r in results:                       # the error surfaces when its result is reached
            print("got", r)
    except ValueError as e:
        print("ValueError:", e)

with ThreadPoolExecutor() as pool:
    slow = pool.submit(time.sleep, 1)
    try:
        slow.result(timeout=0.1)
    except TimeoutError:
        print("result() timed out; cancel ->", slow.cancel())
```

```text
got 1
got 2
ValueError: invalid literal for int() with base 10: 'x'
result() timed out; cancel -> False
```

`map` поднимает исключение, когда итерация доходит до упавшего элемента; результаты до него уже получены. `result(timeout=)` ограничивает ожидание, но не останавливает уже запущенную задачу: `cancel()` отменяет только ещё не начатые.

## map и chunksize

```python
import time
from concurrent.futures import ProcessPoolExecutor


def tiny(x: int) -> int:
    return x + 1


if __name__ == "__main__":
    data = range(20_000)
    with ProcessPoolExecutor(max_workers=4) as pool:
        start = time.perf_counter()
        list(pool.map(tiny, data))                     # chunksize=1: a round trip per item
        one = time.perf_counter() - start
        start = time.perf_counter()
        list(pool.map(tiny, data, chunksize=2_000))    # far fewer round trips
        big = time.perf_counter() - start
    print("chunksize=2000 faster:", big < one)
```

```text
chunksize=2000 faster: True
```

Для пула процессов каждый элемент — это сериализация и передача между процессами. `chunksize` отправляет элементы пачками и резко уменьшает накладные расходы на мелких задачах.

## Что можно передать в процесс

```python
from concurrent.futures import ProcessPoolExecutor

if __name__ == "__main__":
    with ProcessPoolExecutor() as pool:
        try:
            print(list(pool.map(lambda x: x * 2, [1, 2])))
        except Exception as e:
            print(type(e).__name__ + ":", str(e).split(" at 0x")[0])
```

```text
PicklingError: Can't pickle <function <lambda>
```

Аргументы, функции и результаты передаются через `pickle`. Функции должны быть доступны по имени на уровне модуля; большие данные лучше не передавать, а читать в процессе (файл, общая память).

## Обмен данными между процессами

```python
from multiprocessing import Manager, Pool, Process, Value


def add(total, numbers) -> None:
    for n in numbers:
        with total.get_lock():                 # a shared integer with its own lock
            total.value += n


def collect(args) -> None:
    store, key = args
    store[key] = key * key                     # a dict proxy living in a manager process


if __name__ == "__main__":
    total = Value("i", 0)                      # passed to Process at creation
    procs = [Process(target=add, args=(total, range(i, 101, 4))) for i in range(1, 5)]
    for p in procs:
        p.start()
    for p in procs:
        p.join()
    print("Value:", total.value)

    with Manager() as manager:
        store = manager.dict()
        with Pool(4) as pool:
            pool.map(collect, [(store, k) for k in range(5)])
        print("Manager dict:", dict(sorted(store.items())))
```

```text
Value: 5050
Manager dict: {0: 0, 1: 1, 2: 4, 3: 9, 4: 16}
```

| Средство | Назначение |
|---|---|
| `multiprocessing.Queue`, `Pipe` | передача сообщений |
| `Value`, `Array` | общие примитивы в разделяемой памяти (с блокировкой) |
| `shared_memory.SharedMemory` | общий буфер байтов (например, под массив NumPy) |
| `Manager()` | прокси-объекты (`dict`, `list`) в отдельном процессе — удобно, но медленно |

## Best practices

- Пулы (`concurrent.futures`) вместо ручных потоков и процессов.
- Минимум общего изменяемого состояния; обмен через очереди.
- Блокировки — с `with`, короткие, в одном порядке.
- Для процессов — крупные задачи и `chunksize`, функции на уровне модуля.
- Корректная остановка: `Event`, сигнал в очередь, `shutdown(wait=True)`.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [C#: примитивы синхронизации](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md)
- [Linux: процессы](../../../linux/overview.ru.md)

## Источники

- [threading: Lock Objects](https://docs.python.org/3/library/threading.html#lock-objects)
- [queue](https://docs.python.org/3/library/queue.html)
- [concurrent.futures: Executor.map](https://docs.python.org/3/library/concurrent.futures.html#concurrent.futures.Executor.map)
- [multiprocessing: Sharing state between processes](https://docs.python.org/3/library/multiprocessing.html#sharing-state-between-processes)
- [multiprocessing.shared_memory](https://docs.python.org/3/library/multiprocessing.shared_memory.html)
- [multiprocessing: Programming guidelines](https://docs.python.org/3/library/multiprocessing.html#programming-guidelines)
