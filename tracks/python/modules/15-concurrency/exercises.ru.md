---
title: "Упражнения: Потоки и процессы"
lang: ru
track: python
kind: module
doc: exercises
slug: 15-concurrency
part: 2
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Упражнения: Потоки и процессы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Параллельная проверка ссылок

**Задача:** функция `check_all(urls, check)` проверяет «ссылки» в пуле из 8 потоков и возвращает словарь url → статус в исходном порядке; проверка имитирована `time.sleep(0.1)`.

**Ожидаемый результат:** словарь из 8 ссылок и `≈ 0.1s`.

<details><summary>Подсказка</summary>

`dict(zip(urls, pool.map(check, urls)))`.

</details>

<details><summary>Решение</summary>

```python
import time
from concurrent.futures import ThreadPoolExecutor


def check(url: str) -> int:
    time.sleep(0.1)
    return 404 if "old" in url else 200


def check_all(urls: list[str], check) -> dict[str, int]:
    with ThreadPoolExecutor(max_workers=8) as pool:
        return dict(zip(urls, pool.map(check, urls)))


urls = [f"https://site/{p}" for p in ["a", "b", "old-c", "d", "e", "old-f", "g", "h"]]
start = time.perf_counter()
result = check_all(urls, check)
print(sum(s == 200 for s in result.values()), "ok,", sum(s == 404 for s in result.values()), "missing")
print(f"≈ {time.perf_counter() - start:.1f}s")
```

```text
6 ok, 2 missing
≈ 0.1s
```

</details>

## 2. 🟡 Потокобезопасный счётчик

**Задача:** класс `Stats` считает события по типам из нескольких потоков: метод `record(kind)` и `snapshot()` (копия словаря); 8 потоков по 1000 событий.

**Ожидаемый результат:** `{'click': 4000, 'view': 4000}`.

<details><summary>Подсказка</summary>

`threading.Lock` в `record` и в `snapshot`.

</details>

<details><summary>Решение</summary>

```python
import threading
from collections import Counter


class Stats:
    def __init__(self) -> None:
        self._lock = threading.Lock()
        self._counts: Counter[str] = Counter()

    def record(self, kind: str) -> None:
        with self._lock:
            self._counts[kind] += 1

    def snapshot(self) -> dict[str, int]:
        with self._lock:
            return dict(self._counts)


stats = Stats()


def emit(kind: str) -> None:
    for _ in range(1000):
        stats.record(kind)


threads = [threading.Thread(target=emit, args=("click" if i % 2 else "view",)) for i in range(8)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print(dict(sorted(stats.snapshot().items())))
```

```text
{'click': 4000, 'view': 4000}
```

</details>

## 3. 🟡 Вычисления в процессах

**Задача:** посчитайте SHA-256 «тяжёлым» способом (10 000 итераций хеширования) для 8 входов в `ProcessPoolExecutor` с `chunksize=2`; результат совпадает с последовательным.

**Ожидаемый результат:** `True 8`.

<details><summary>Подсказка</summary>

Функция на уровне модуля и `if __name__ == "__main__":`.

</details>

<details><summary>Решение</summary>

```python
import hashlib
from concurrent.futures import ProcessPoolExecutor


def stretch(seed: str) -> str:
    h = seed.encode()
    for _ in range(10_000):
        h = hashlib.sha256(h).digest()
    return h.hex()[:12]


if __name__ == "__main__":
    seeds = [f"user{i}" for i in range(8)]
    with ProcessPoolExecutor(max_workers=4) as pool:
        parallel = list(pool.map(stretch, seeds, chunksize=2))
    print(parallel == [stretch(s) for s in seeds], len(parallel))
```

```text
True 8
```

</details>

## 4. 🔴 Пул воркеров с остановкой

**Задача:** класс `WorkerPool(n, handler)`: `submit(item)` кладёт в очередь, воркеры обрабатывают, `close()` корректно останавливает всех (сигналы остановки) и возвращает результаты; ошибки обработчика собираются отдельно и не убивают воркеров.

**Ожидаемый результат:** `results: [1, 4, 16, 25]`, `errors: ['bad input: 3']`.

<details><summary>Подсказка</summary>

Объект-сигнал `_STOP = object()`, `queue.Queue`, `try/except` внутри цикла воркера.

</details>

<details><summary>Решение</summary>

```python
import queue
import threading

_STOP = object()


class WorkerPool:
    def __init__(self, n: int, handler) -> None:
        self.handler = handler
        self.tasks: queue.Queue = queue.Queue()
        self.results: list = []
        self.errors: list[str] = []
        self._lock = threading.Lock()
        self.workers = [threading.Thread(target=self._run) for _ in range(n)]
        for w in self.workers:
            w.start()

    def _run(self) -> None:
        while (item := self.tasks.get()) is not _STOP:
            try:
                value = self.handler(item)
            except Exception as e:
                with self._lock:
                    self.errors.append(str(e))
            else:
                with self._lock:
                    self.results.append(value)

    def submit(self, item) -> None:
        self.tasks.put(item)

    def close(self) -> tuple[list, list[str]]:
        for _ in self.workers:
            self.tasks.put(_STOP)
        for w in self.workers:
            w.join()
        return sorted(self.results), self.errors


def square(x: int) -> int:
    if x == 3:
        raise ValueError(f"bad input: {x}")
    return x * x


pool = WorkerPool(3, square)
for i in range(1, 6):
    pool.submit(i)
results, errors = pool.close()
print("results:", results)
print("errors:", errors)
```

```text
results: [1, 4, 16, 25]
errors: ['bad input: 3']
```

</details>
