---
title: "Упражнения: ввод-вывод и асинхронность"
lang: ru
track: operating-systems
kind: module
doc: exercises
slug: 09-io-and-async
part: 3
tags: [computer-science, operating-systems, non-blocking-io, epoll, io-uring, iocp, event-loop]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: ввод-вывод и асинхронность

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Строки из кусков

**Задача:** собери строки из произвольно нарезанных данных.

**Ожидаемый результат:**

```text
([b'abc', b'def', b''], b'g')
```

<details><summary>Подсказка</summary>

Последний кусок после `split` — неполный.

</details>

<details><summary>Решение</summary>

```python
def read_lines(chunks):
    buffer, lines = b"", []
    for chunk in chunks:
        buffer += chunk
        *complete, buffer = buffer.split(b"\n")
        lines += complete
    return lines, buffer

print(read_lines([b"ab", b"c\nde", b"f\n\ng"]))
```

```text
([b'abc', b'def', b''], b'g')
```

Так работает любой протокол с разделителями.

</details>

## 2. 🟡 Ограничить параллелизм

**Задача:** выполни 10 заданий, не более трёх одновременно.

**Ожидаемый результат:**

```text
(285, 3)
```

<details><summary>Подсказка</summary>

`asyncio.Semaphore`.

</details>

<details><summary>Решение</summary>

```python
import asyncio

async def limited(items, limit):
    gate, active, peak = asyncio.Semaphore(limit), 0, 0
    async def job(x):
        nonlocal active, peak
        async with gate:
            active += 1
            peak = max(peak, active)
            await asyncio.sleep(0.01)
            active -= 1
            return x * x
    results = await asyncio.gather(*map(job, items))
    return sum(results), peak

print(asyncio.run(limited(range(10), 3)))
```

```text
(285, 3)
```

`gather` сохраняет порядок результатов.

</details>

## 3. 🔴 Тайм-аут

**Задача:** прерви медленную операцию.

**Ожидаемый результат:**

```text
timed out
```

<details><summary>Подсказка</summary>

`asyncio.timeout`.

</details>

<details><summary>Решение</summary>

```python
import asyncio

async def slow():
    await asyncio.sleep(1)
    return "done"

async def main():
    try:
        async with asyncio.timeout(0.05):
            return await slow()
    except TimeoutError:
        return "timed out"

print(asyncio.run(main()))
```

```text
timed out
```

Отмена приходит в корутину как `CancelledError` в точке ожидания.

</details>
