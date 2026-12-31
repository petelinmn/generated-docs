---
title: "Exercises: 12 · Asynchrony and background tasks"
lang: en
track: django
kind: module
doc: exercises
slug: 12-async-and-tasks
part: 3
tags: [django, asgi, async-await, background-tasks, message-queue]
versions: "Django 6.1, django-tasks-db 0.13; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 12 · Asynchrony and background tasks

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. One service is silent

**Task:** answer the customer within half a second even if one delivery service does not respond.

<details>
<summary>Hint</summary>


`asyncio.timeout` around every call.


</details>

<details>
<summary>Solution</summary>


```python
async def ask_or_none(service, seconds):
    try:
        async with asyncio.timeout(0.5):
            return await ask(service, seconds)
    except TimeoutError:
        return None


offers = [o for o in await asyncio.gather(*calls) if o is not None]
```


</details>

## 2. A retry with a pause

**Task:** the mail is sometimes unavailable. Repeat the sending up to five times with a growing pause. The backend supports `run_after`.

<details>
<summary>Solution</summary>


```python
@task
def send_receipt(order_id, attempt=1):
    try:
        deliver(order_id)
    except SMTPException:
        if attempt == 5:
            raise
        later = timezone.now() + timedelta(seconds=30 * 2**attempt)
        send_receipt.using(run_after=later).enqueue(order_id, attempt + 1)
```

`run_after` takes a moment with a time zone. The immediate backend from the basics does not support a postponed run.


</details>

## 3. A transaction in asynchronous code

**Task:** write goods off and create an order atomically from an `async def`.

<details>
<summary>Solution</summary>


```python
def _place(tea_id, count):
    with transaction.atomic():
        changed = Tea.objects.filter(pk=tea_id, stock__gte=count).update(stock=F("stock") - count)
        if not changed:
            raise OutOfStock
        return Order.objects.create(tea_id=tea_id, count=count)


async def place(request):
    order = await sync_to_async(_place)(1, 2)
```

The whole block goes in one thread and therefore in one connection.


</details>
