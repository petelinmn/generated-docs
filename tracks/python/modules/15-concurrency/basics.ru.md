---
title: "Потоки и процессы: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 15-concurrency
part: 2
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Потоки и процессы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [14 · Asyncio](../14-asyncio/basics.ru.md#конкурентность-без-потоков). Примеры запускались на Python 3.15.2 (обычная сборка с GIL, Windows, 12 логических ядер); время округлено.

## GIL

CPython выполняет байт-код под **глобальной блокировкой интерпретатора** (GIL): в обычной сборке в каждый момент Python-код выполняет один поток. Поток отпускает GIL, когда ждёт ввода-вывода (`sleep`, сокеты, файлы) или работает в C-коде, который его освобождает (NumPy, `hashlib` на больших данных, сжатие).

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

Пять «загрузок» по 0.3 с заняли около 0.3 с: пока потоки ждут, GIL свободен. С вычислениями иначе:

```python
import time
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor


def count_primes(limit: int) -> int:
    return sum(all(n % d for d in range(2, int(n ** 0.5) + 1)) for n in range(2, limit))


def timed(executor_cls) -> float:
    start = time.perf_counter()
    with executor_cls(max_workers=4) as pool:
        results = list(pool.map(count_primes, [300_000] * 4))
    assert len(set(results)) == 1
    return time.perf_counter() - start


if __name__ == "__main__":                       # required for processes on Windows/macOS
    start = time.perf_counter()
    for _ in range(4):
        count_primes(300_000)
    sequential = time.perf_counter() - start
    threads, processes = timed(ThreadPoolExecutor), timed(ProcessPoolExecutor)
    print("threads faster than sequential:", threads < sequential * 0.7)
    print("processes faster than sequential:", processes < sequential * 0.7)
```

```text
threads faster than sequential: False
processes faster than sequential: True
```

Потоки не ускорили подсчёт простых чисел, процессы — ускорили: у каждого процесса свой интерпретатор и свой GIL.

## Потоки

```python
import threading
import time


def worker(name: str, delay: float) -> None:
    time.sleep(delay)
    print(f"{name} finished in thread {threading.current_thread().name}")


threads = [threading.Thread(target=worker, args=(f"job{i}", 0.1 * (3 - i)), name=f"T{i}") for i in range(3)]
for t in threads:
    t.start()
for t in threads:
    t.join()                        # wait for all
print("all done, active threads:", threading.active_count())
```

```text
job2 finished in thread T2
job1 finished in thread T1
job0 finished in thread T0
all done, active threads: 1
```

`Thread(target=f, args=...)`, `start()` — запустить, `join()` — дождаться. Обычно вместо ручного управления используют пул.

## concurrent.futures

```python
import time
from concurrent.futures import ThreadPoolExecutor, as_completed


DELAYS = {"a.com": 0.2, "bad.org": 0.1, "xyz.io": 0.0}


def fetch(url: str) -> str:
    time.sleep(DELAYS[url])
    if "bad" in url:
        raise ConnectionError(url)
    return url.upper()


urls = ["a.com", "bad.org", "xyz.io"]
with ThreadPoolExecutor() as pool:
    futures = {pool.submit(fetch, u): u for u in urls}     # submit returns a Future
    for fut in as_completed(futures):                        # in completion order
        url = futures[fut]
        try:
            print(url, "->", fut.result())
        except ConnectionError as e:
            print(url, "-> failed:", e)
```

```text
xyz.io -> XYZ.IO
bad.org -> failed: bad.org
a.com -> A.COM
```

| Метод | Что делает |
|---|---|
| `pool.submit(f, *args)` | запланировать вызов, вернуть `Future` |
| `pool.map(f, iterable)` | результаты в порядке входа |
| `future.result(timeout=)` | дождаться результата или исключения |
| `as_completed(futures)` | `Future` в порядке завершения |
| `with Executor() as pool` | при выходе дождаться всех задач |

Исключение из задачи поднимается при вызове `result()`.

## Процессы

```python
from concurrent.futures import ProcessPoolExecutor


def square(x: int) -> int:
    return x * x


if __name__ == "__main__":
    with ProcessPoolExecutor() as pool:
        print(list(pool.map(square, range(6))))
```

```text
[0, 1, 4, 9, 16, 25]
```

`ProcessPoolExecutor` запускает отдельные процессы. На Windows и macOS они стартуют методом `spawn`: новый интерпретатор импортирует ваш модуль заново. Поэтому код запуска пула должен быть под `if __name__ == "__main__":`, а функции — на уровне модуля.

## Что выбрать

| | Потоки | Процессы | asyncio |
|---|---|---|---|
| Ускоряют | ввод-вывод | вычисления | ввод-вывод |
| Память | общая | раздельная | общая (один поток) |
| Стоимость | средняя | высокая (запуск, сериализация) | низкая |
| Синхронизация | `Lock`, `Queue` | `Queue`, `Manager`, общая память | `asyncio.Lock` |
| Подходит для | блокирующих библиотек | CPU-задач на чистом Python | тысяч соединений |

## Частые ошибки

- Потоки для вычислений на чистом Python — ускорения нет.
- `ProcessPoolExecutor` без `if __name__ == "__main__":`.
- `lambda` или локальная функция в пуле процессов — не сериализуется.
- Общие изменяемые данные между потоками без блокировки.
- Процессы для мелких задач — накладные расходы больше выигрыша.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): блокировки, очереди, обмен данными
- [C#: многопоточность](../../../csharp/modules/18-concurrency/basics.ru.md)

## Источники

- [threading](https://docs.python.org/3/library/threading.html)
- [concurrent.futures](https://docs.python.org/3/library/concurrent.futures.html)
- [multiprocessing](https://docs.python.org/3/library/multiprocessing.html)
- [Glossary: global interpreter lock](https://docs.python.org/3/glossary.html#term-global-interpreter-lock)
- [multiprocessing: The spawn and forkserver start methods](https://docs.python.org/3/library/multiprocessing.html#the-spawn-and-forkserver-start-methods)
