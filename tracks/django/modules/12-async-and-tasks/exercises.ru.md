---
title: "Упражнения: 12 · Асинхронность и фоновые задачи"
lang: ru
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

# Упражнения: 12 · Асинхронность и фоновые задачи

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Одна служба молчит

**Задача:** ответьте покупателю за полсекунды, даже если одна служба доставки не отвечает.

<details>
<summary>Подсказка</summary>


`asyncio.timeout` вокруг каждого вызова.


</details>

<details>
<summary>Решение</summary>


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

## 2. Повтор с паузой

**Задача:** почта иногда недоступна. Повторите отправку до пяти раз с растущей паузой. Бэкенд поддерживает `run_after`.

<details>
<summary>Решение</summary>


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

`run_after` принимает момент времени с часовым поясом. Немедленный бэкенд из базовой теории отложенный запуск не поддерживает.


</details>

## 3. Транзакция в асинхронном коде

**Задача:** спишите товар и создайте заказ атомарно из `async def`.

<details>
<summary>Решение</summary>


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

Весь блок идёт в одном потоке, а значит, в одном соединении.


</details>
