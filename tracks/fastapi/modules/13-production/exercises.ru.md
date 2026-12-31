---
title: "Упражнения: 13 · Эксплуатация"
lang: ru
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

# Упражнения: 13 · Эксплуатация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Готовность с базой

**Задача:** `/health/ready` должна проверять базу, но не дольше половины секунды.

<details>
<summary>Решение</summary>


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

## 2. Лимит одновременных обращений

**Задача:** к поставщику допустимо не больше пяти обращений сразу; ждущий дольше секунды получает `503`.

<details>
<summary>Подсказка</summary>


`asyncio.Semaphore` и `asyncio.timeout` вокруг `acquire`.


</details>

<details>
<summary>Решение</summary>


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

Предел действует на процесс: при четырёх процессах обращений будет до двадцати.


</details>

## 3. План выпуска

**Задача:** опишите обновление без простоя, если столбец `price` заменяется на `price_cents`.

<details>
<summary>Решение</summary>


Первый выпуск: миграция добавляет `price_cents`, код пишет оба столбца и читает старый. Затем фоновая задача заполняет новый порциями. Второй выпуск: читать новый. Третий: не писать старый. Четвёртый: удалить его миграцией. На каждом шаге старый и новый код работают одновременно.


</details>
