---
title: "Упражнения: Фоновые задачи"
lang: ru
track: python
kind: recipe
doc: exercises
slug: background-tasks
part: 2
tags: [background-tasks,task-queue,fastapi,asyncio,idempotency,outbox]
versions: "Python 3.15, FastAPI 0.165"
status: draft
updated: 2026-12-04
---

# Упражнения: Фоновые задачи

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Журнал после ответа

**Задача:** эндпоинт `POST /ping` отвечает `{"pong": true}` и добавляет в журнал `after response`; убедитесь, что запись сделана после обработчика.

**Ожидаемый результат:** `{'pong': True}` и `['handler', 'after response']`.

<details><summary>Подсказка</summary>

`BackgroundTasks.add_task`.

</details>

<details><summary>Решение</summary>

```python
from fastapi import BackgroundTasks, FastAPI
from fastapi.testclient import TestClient

log: list[str] = []
app = FastAPI()


@app.post("/ping")
def ping(background: BackgroundTasks) -> dict:
    log.append("handler")
    background.add_task(log.append, "after response")
    return {"pong": True}


with TestClient(app) as client:
    print(client.post("/ping").json())
print(log)
```

```text
{'pong': True}
['handler', 'after response']
```

</details>

## 2. 🟡 Воркеры считают

**Задача:** очередь `asyncio.Queue` и 3 воркера обрабатывают числа 1..9 (удвоение); после `join()` выведите отсортированные результаты и число обработанных каждым воркером в сумме.

**Ожидаемый результат:** `[2, 4, 6, 8, 10, 12, 14, 16, 18]` и `9`.

<details><summary>Подсказка</summary>

`queue.task_done()` в `finally`; отмена воркеров после `join()`.

</details>

<details><summary>Решение</summary>

```python
import asyncio


async def worker(queue: asyncio.Queue, results: list[int], counts: dict[str, int], name: str) -> None:
    while True:
        n = await queue.get()
        try:
            await asyncio.sleep(0)
            results.append(n * 2)
            counts[name] = counts.get(name, 0) + 1
        finally:
            queue.task_done()


async def main() -> None:
    queue: asyncio.Queue[int] = asyncio.Queue()
    results: list[int] = []
    counts: dict[str, int] = {}
    workers = [asyncio.create_task(worker(queue, results, counts, f"w{i}")) for i in range(3)]
    for n in range(1, 10):
        queue.put_nowait(n)
    await queue.join()
    for w in workers:
        w.cancel()
    print(sorted(results), sum(counts.values()))


asyncio.run(main())
```

```text
[2, 4, 6, 8, 10, 12, 14, 16, 18] 9
```

</details>

## 3. 🔴 Идемпотентная оплата

**Задача:** функция `pay(key, amount)` списывает деньги один раз для одного `key` и при повторе возвращает прежний результат. Вызовите её параллельно 5 раз с одним ключом и убедитесь, что баланс списан один раз.

**Ожидаемый результат:** `balance 90`, `charges 1`.

<details><summary>Подсказка</summary>

Нужен `asyncio.Lock` или словарь задач по ключу: проверка и запись должны быть атомарны.

</details>

<details><summary>Решение</summary>

```python
import asyncio

balance = 100
charges = 0
results: dict[str, str] = {}
lock = asyncio.Lock()


async def pay(key: str, amount: int) -> str:
    global balance, charges
    async with lock:                       # check-and-record must not interleave
        if key in results:
            return results[key]
        await asyncio.sleep(0.01)          # a call to the payment provider
        balance -= amount
        charges += 1
        results[key] = "paid"
        return results[key]


async def main() -> None:
    print(await asyncio.gather(*(pay("order-7", 10) for _ in range(5))))
    print("balance", balance)
    print("charges", charges)


asyncio.run(main())
```

```text
['paid', 'paid', 'paid', 'paid', 'paid']
balance 90
charges 1
```

</details>
