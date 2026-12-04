---
title: "Упражнения: Asyncio"
lang: ru
track: python
kind: module
doc: exercises
slug: 14-asyncio
part: 2
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Упражнения: Asyncio

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Конкурентная загрузка

**Задача:** функция `download_all(names)` «скачивает» файлы (`asyncio.sleep(0.1)`) конкурентно через `gather` и возвращает словарь имя → размер (длина имени); замерьте время.

**Ожидаемый результат:** `{'a.txt': 5, 'bb.txt': 6, 'ccc.txt': 7}` и `≈ 0.1s`.

<details><summary>Подсказка</summary>

`dict(zip(names, await asyncio.gather(...)))`.

</details>

<details><summary>Решение</summary>

```python
import asyncio
import time


async def download(name: str) -> int:
    await asyncio.sleep(0.1)
    return len(name)


async def download_all(names: list[str]) -> dict[str, int]:
    sizes = await asyncio.gather(*(download(n) for n in names))
    return dict(zip(names, sizes))


start = time.perf_counter()
print(asyncio.run(download_all(["a.txt", "bb.txt", "ccc.txt"])))
print(f"≈ {time.perf_counter() - start:.1f}s")
```

```text
{'a.txt': 5, 'bb.txt': 6, 'ccc.txt': 7}
≈ 0.1s
```

</details>

## 2. 🟡 Тайм-ауты и ошибки

**Задача:** проверьте список «сервисов» с разной задержкой: каждый вызов с тайм-аутом 0.2 с; результат — словарь сервис → `ok`/`timeout`/`error: ...`. Используйте `TaskGroup`, но так, чтобы одна ошибка не отменяла остальные.

**Ожидаемый результат:** `{'api': 'ok', 'db': 'timeout', 'cache': 'error: refused'}`.

<details><summary>Подсказка</summary>

Обрабатывайте исключения внутри корутины-обёртки, а не снаружи группы.

</details>

<details><summary>Решение</summary>

```python
import asyncio

SERVICES = {"api": 0.05, "db": 1.0, "cache": -1}


async def ping(name: str, delay: float) -> None:
    if delay < 0:
        raise ConnectionError("refused")
    await asyncio.sleep(delay)


async def check(name: str, delay: float) -> str:
    try:
        async with asyncio.timeout(0.2):
            await ping(name, delay)
        return "ok"
    except TimeoutError:
        return "timeout"
    except ConnectionError as e:
        return f"error: {e}"


async def main() -> dict[str, str]:
    async with asyncio.TaskGroup() as tg:
        tasks = {name: tg.create_task(check(name, d)) for name, d in SERVICES.items()}
    return {name: t.result() for name, t in tasks.items()}


print(asyncio.run(main()))
```

```text
{'api': 'ok', 'db': 'timeout', 'cache': 'error: refused'}
```

</details>

## 3. 🟡 Ограниченный обход

**Задача:** обработайте 20 «страниц» с ограничением 4 одновременных через `Semaphore`; проверьте пик конкурентности и что все страницы обработаны.

**Ожидаемый результат:** `20 pages, peak 4`.

<details><summary>Подсказка</summary>

Счётчик активных задач внутри `async with sem`.

</details>

<details><summary>Решение</summary>

```python
import asyncio


class Crawler:
    def __init__(self, limit: int) -> None:
        self.sem = asyncio.Semaphore(limit)
        self.active = self.peak = 0

    async def fetch(self, page: int) -> int:
        async with self.sem:
            self.active += 1
            self.peak = max(self.peak, self.active)
            await asyncio.sleep(0.02)
            self.active -= 1
            return page


async def main() -> None:
    crawler = Crawler(limit=4)
    async with asyncio.TaskGroup() as tg:
        tasks = [tg.create_task(crawler.fetch(p)) for p in range(20)]
    print(f"{len({t.result() for t in tasks})} pages, peak {crawler.peak}")


asyncio.run(main())
```

```text
20 pages, peak 4
```

</details>

## 4. 🔴 Конвейер с очередью

**Задача:** конвейер: производитель кладёт числа 1..10 в очередь размером 3, три воркера возводят в квадрат и кладут во вторую очередь, агрегатор суммирует. Корректно завершите воркеров после обработки всех элементов.

**Ожидаемый результат:** `385`.

<details><summary>Подсказка</summary>

`await q.join()`, затем `cancel()` воркеров; или `Queue.shutdown()` (3.13+).

</details>

<details><summary>Решение</summary>

```python
import asyncio


async def producer(q: asyncio.Queue) -> None:
    for n in range(1, 11):
        await q.put(n)


async def worker(src: asyncio.Queue, dst: asyncio.Queue) -> None:
    while True:
        n = await src.get()
        await asyncio.sleep(0.005)
        await dst.put(n * n)
        src.task_done()


async def main() -> int:
    src: asyncio.Queue[int] = asyncio.Queue(maxsize=3)
    dst: asyncio.Queue[int] = asyncio.Queue()
    workers = [asyncio.create_task(worker(src, dst)) for _ in range(3)]
    await producer(src)
    await src.join()
    for w in workers:
        w.cancel()
    await asyncio.gather(*workers, return_exceptions=True)
    total = 0
    while not dst.empty():
        total += dst.get_nowait()
    return total


print(asyncio.run(main()))
```

```text
385
```

</details>
