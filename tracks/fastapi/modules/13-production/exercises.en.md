---
title: "Exercises: 13 · Production"
lang: en
track: fastapi
kind: module
doc: exercises
slug: 13-production
part: 3
tags: [fastapi, uvicorn, deployment, graceful-shutdown, structured-logging, opentelemetry, health-check, docker]
versions: "FastAPI 0.170, Uvicorn 0.58; Python 3.12+; Linux"
status: draft
updated: 2026-12-31
---

# Exercises: 13 · Production

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Readiness with a database

**Task:** `/health/ready` must check the database, but for no longer than half a second.

<details>
<summary>Solution</summary>


```python
@app.get("/health/ready")
async def ready(response: Response):
    try:
        async with asyncio.timeout(0.5), engine.connect() as connection:
            await connection.execute(text("SELECT 1"))
    except (TimeoutError, SQLAlchemyError, OSError):
        response.status_code = 503
        return {"ready": False}
    return {"ready": True}
```


</details>

## 2. A limit on simultaneous calls

**Task:** no more than five simultaneous calls to the supplier are allowed; whoever waits longer than a second gets `503`.

<details>
<summary>Hint</summary>


`asyncio.Semaphore` and `asyncio.timeout` around `acquire`.


</details>

<details>
<summary>Solution</summary>


```python
slots = asyncio.Semaphore(5)


async def with_slot(call):
    try:
        async with asyncio.timeout(1):
            await slots.acquire()
    except TimeoutError:
        raise HTTPException(503, "the supplier is overloaded", headers={"Retry-After": "2"})
    try:
        return await call()
    finally:
        slots.release()
```

The limit applies to a process: with four processes there are up to twenty calls.


</details>

## 3. A release plan

**Task:** describe an update without downtime when the column `price` is replaced with `price_cents`.

<details>
<summary>Solution</summary>


The first release: a migration adds `price_cents`, the code writes both columns and reads the old one. Then a background task fills the new one in portions. The second release: read the new one. The third: do not write the old one. The fourth: drop it with a migration. At every step the old and new code work simultaneously.


</details>
