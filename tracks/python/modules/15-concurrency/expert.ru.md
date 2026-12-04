---
title: "Потоки и процессы: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 15-concurrency
part: 2
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Потоки и процессы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Справочник

| Класс | Параметры по умолчанию |
|---|---|
| `ThreadPoolExecutor(max_workers=None)` | `min(32, os.process_cpu_count() + 4)` потоков |
| `ProcessPoolExecutor(max_workers=None, mp_context=None, max_tasks_per_child=None)` | `os.process_cpu_count()` процессов |
| `InterpreterPoolExecutor(max_workers=None)` (3.14+) | субинтерпретаторы в одном процессе |
| `Executor.map(fn, *it, timeout=None, chunksize=1, buffersize=None)` | `buffersize` (3.14+) ограничивает число заранее запланированных задач |
| `Executor.shutdown(wait=True, cancel_futures=False)` | — |

| Метод запуска (`multiprocessing`) | Где по умолчанию |
|---|---|
| `spawn` — новый интерпретатор | Windows, macOS |
| `forkserver` — форк от чистого сервер-процесса | Linux и другие POSIX с Python 3.14 |
| `fork` — копия текущего процесса | был по умолчанию на Linux до 3.14; опасен с потоками |

```python
import multiprocessing as mp

print(mp.get_start_method(), sorted(mp.get_all_start_methods()))
```

```text
spawn ['spawn']
```

## Внутреннее устройство

### GIL и free-threaded сборка

```python
import sys
import sysconfig

print("GIL enabled:", sys._is_gil_enabled())
print("free-threaded build:", bool(sysconfig.get_config_var("Py_GIL_DISABLED")))
print("switch interval:", sys.getswitchinterval())
```

```text
GIL enabled: True
free-threaded build: False
switch interval: 0.005
```

- В обычной сборке поток держит GIL и отдаёт его по запросу других потоков раз в «интервал переключения» (5 мс) или при блокирующем вызове.
- **Free-threaded сборка** (PEP 703; экспериментальная в 3.13, официально поддерживаемая с 3.14 по PEP 779) собирается без GIL (`python3.14t`): потоки выполняют Python-код параллельно, а встроенные типы защищены внутренними блокировками. Цена — немного более медленный однопоточный код и совместимость C-расширений.

### Субинтерпретаторы

```python
import time
from concurrent.futures import InterpreterPoolExecutor


def count_primes(limit: int) -> int:
    return sum(all(n % d for d in range(2, int(n ** 0.5) + 1)) for n in range(2, limit))


if __name__ == "__main__":
    start = time.perf_counter()
    for _ in range(4):
        count_primes(300_000)
    sequential = time.perf_counter() - start
    start = time.perf_counter()
    with InterpreterPoolExecutor(max_workers=4) as pool:     # 3.14+: one GIL per interpreter
        results = list(pool.map(count_primes, [300_000] * 4))
    print(len(set(results)) == 1, "interpreters faster:", time.perf_counter() - start < sequential * 0.7)
```

```text
True interpreters faster: True
```

Модуль `concurrent.interpreters` (3.14+, PEP 734) и `InterpreterPoolExecutor` запускают несколько интерпретаторов в одном процессе, у каждого свой GIL. Это параллелизм с изоляцией, как у процессов, но с меньшими затратами на запуск. Данные между интерпретаторами передаются копированием (через `pickle` или очереди `concurrent.interpreters`).

### Атомарность операций

```python
import threading

items: list[int] = []
counts = {"n": 0}


def work() -> None:
    for i in range(10_000):
        items.append(i)             # one bytecode-level call: safe with the GIL
        counts["n"] += 1            # read-modify-write: NOT guaranteed atomic


threads = [threading.Thread(target=work) for _ in range(4)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print(len(items), counts["n"] <= 40_000)
```

```text
40000 True
```

Отдельные операции встроенных типов (`list.append`, `dict[key] = v`) атомарны в CPython, но составные (`d[k] += 1`, проверка-и-действие) — нет. В free-threaded сборке гарантии те же, но рассчитывать на неочевидную атомарность — плохая практика: используйте блокировки или `queue`.

## Подвохи

### Lock и RLock

```python
import threading

lock = threading.Lock()
rlock = threading.RLock()


def nested(lk) -> str:
    with lk:
        if lk.acquire(timeout=0.1):        # the same thread takes it again
            lk.release()
            return "re-entered"
        return "blocked by itself"


print("Lock:", nested(lock))
print("RLock:", nested(rlock))
```

```text
Lock: blocked by itself
RLock: re-entered
```

### Взаимная блокировка

```python
import threading

a, b = threading.Lock(), threading.Lock()


ready = threading.Barrier(2)


def t1():
    with a:
        ready.wait()
        if not b.acquire(timeout=0.2):
            print("t1: deadlock detected")
        else:
            b.release()


def t2():
    with b:
        ready.wait()
        if not a.acquire(timeout=0.2):
            print("t2: deadlock detected")
        else:
            a.release()


threads = [threading.Thread(target=t1), threading.Thread(target=t2)]
for t in threads:
    t.start()
for t in threads:
    t.join()
```

```text
t1: deadlock detected
t2: deadlock detected
```

Каждый поток держит одну блокировку и ждёт другую. Без тайм-аута программа зависла бы навсегда. Правило — захватывать блокировки в одном глобальном порядке.

### Демон-потоки

```python
import threading
import time


def forever() -> None:
    while True:
        time.sleep(0.05)


threading.Thread(target=forever, daemon=True).start()   # killed at interpreter exit
print("main exits; the daemon thread does not keep the process alive")
```

```text
main exits; the daemon thread does not keep the process alive
```

Демон-поток обрывается при выходе интерпретатора без `finally` и сброса буферов — не используйте их для записи данных.

### fork и потоки

Метод `fork` копирует процесс вместе с состоянием блокировок, но только с одним потоком: если другой поток держал блокировку (например, внутри `logging`), в дочернем процессе она останется захваченной навсегда. Поэтому с Python 3.14 по умолчанию на Linux используется `forkserver`, а `fork` при наличии потоков выдаёт `DeprecationWarning`.

## Компромиссы и альтернативы

- **Потоки, процессы или asyncio** — см. [таблицу](basics.ru.md#что-выбрать); часто комбинируют: asyncio + `to_thread` для блокирующих вызовов + пул процессов для вычислений.
- **Свои потоки или готовая инфраструктура**: для фоновых задач веб-приложений — очереди задач (Celery, RQ, Dramatiq, arq); для распределённых вычислений — Dask, Ray.
- **NumPy/Numba/Cython**: часто выгоднее ускорить вычисления векторизацией или компиляцией, чем распараллеливать медленный Python ([18 · Производительность](../18-performance/overview.ru.md)).
- **Free-threading** перспективен для CPU-задач с общими данными, но экосистема C-расширений ещё адаптируется.

## Вопросы с собеседований

<details><summary>1. Что такое GIL?</summary>

Глобальная блокировка интерпретатора CPython: в обычной сборке байт-код Python в один момент выполняет только один поток. Она освобождается при вводе-выводе и в C-расширениях, поэтому потоки ускоряют ожидание, но не вычисления на чистом Python.

→ [basics](basics.ru.md#gil)

</details>

<details><summary>2. Когда потоки, а когда процессы?</summary>

Потоки — для ввода-вывода (сеть, диск, блокирующие библиотеки); процессы — для вычислений на CPU. Для тысяч сетевых соединений — asyncio.

→ [basics](basics.ru.md#что-выбрать)

</details>

<details><summary>3. Зачем `if __name__ == "__main__":` с процессами?</summary>

При методе `spawn` (Windows, macOS) дочерний процесс заново импортирует главный модуль; без проверки он снова запустит пул — рекурсия и ошибка.

→ [basics](basics.ru.md#процессы)

</details>

<details><summary>4. Бывают ли гонки при GIL?</summary>

Да. GIL защищает внутренние структуры интерпретатора, но `x += 1` — это чтение, вычисление и запись, и поток может переключиться между ними. Нужен `Lock`.

→ [advanced](advanced.ru.md#гонки-и-lock)

</details>

<details><summary>5. Чем `Lock` отличается от `RLock`?</summary>

`RLock` может быть повторно захвачен тем же потоком (счётчик владения); обычный `Lock` при повторном захвате тем же потоком заблокирует его навсегда.

→ [expert](expert.ru.md#lock-и-rlock)

</details>

<details><summary>6. Как избежать взаимной блокировки?</summary>

Захватывать блокировки в одном и том же порядке, держать их минимальное время, использовать тайм-ауты и высокоуровневые средства (очереди).

→ [expert](expert.ru.md#взаимная-блокировка)

</details>

<details><summary>7. Что должно передаваться в процесс?</summary>

Аргументы и результаты сериализуются `pickle`; функции должны быть определены на уровне модуля — `lambda` и вложенные функции не подходят.

→ [advanced](advanced.ru.md#что-можно-передать-в-процесс)

</details>

<details><summary>8. Зачем `chunksize` в `ProcessPoolExecutor.map`?</summary>

Каждый элемент — это передача между процессами; пачки уменьшают накладные расходы для множества мелких задач.

→ [advanced](advanced.ru.md#map-и-chunksize)

</details>

<details><summary>9. Что такое free-threaded Python?</summary>

Сборка CPython без GIL (PEP 703, экспериментально в 3.13, поддерживается с 3.14 по PEP 779): потоки выполняют Python-код параллельно. Проверка — `sys._is_gil_enabled()`.

→ [expert](expert.ru.md#gil-и-free-threaded-сборка)

</details>

<details><summary>10. Что такое `InterpreterPoolExecutor`?</summary>

Пул субинтерпретаторов (Python 3.14+): у каждого свой GIL, поэтому вычисления идут параллельно в одном процессе; данные передаются копированием.

→ [expert](expert.ru.md#субинтерпретаторы)

</details>

<details><summary>11. Сколько потоков у `ThreadPoolExecutor` по умолчанию?</summary>

`min(32, os.process_cpu_count() + 4)`.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>12. Как остановить поток?</summary>

Принудительно — никак. Поток проверяет флаг (`threading.Event`) и завершается сам; демон-потоки обрываются при выходе интерпретатора без очистки.

→ [advanced](advanced.ru.md#event)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [C#: многопоточность](../../../csharp/modules/18-concurrency/expert.ru.md)
- [14 · Asyncio](../14-asyncio/expert.ru.md)

## Источники

- [Python support for free threading](https://docs.python.org/3/howto/free-threading-python.html)
- [PEP 703: Making the GIL Optional](https://peps.python.org/pep-0703/)
- [PEP 779: Criteria for supported status for free-threaded Python](https://peps.python.org/pep-0779/)
- [PEP 734: Multiple Interpreters in the Stdlib](https://peps.python.org/pep-0734/)
- [concurrent.futures.InterpreterPoolExecutor](https://docs.python.org/3/library/concurrent.futures.html#interpreterpoolexecutor)
- [multiprocessing: Contexts and start methods](https://docs.python.org/3/library/multiprocessing.html#contexts-and-start-methods)
- [sys.setswitchinterval](https://docs.python.org/3/library/sys.html#sys.setswitchinterval)
