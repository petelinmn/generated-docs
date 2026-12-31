---
title: "11 · Производительность ORM: продвинутая теория"
lang: ru
track: django
kind: module
doc: advanced
slug: 11-orm-performance
part: 3
tags: [django, orm, performance, database-indexes, n-plus-one, transactions]
versions: "Django 6.1, PostgreSQL 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · Производительность ORM: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [индексы PostgreSQL](../../../postgresql/modules/05-indexes/basics.ru.md) · **Время:** ~1,5 ч

## Индекс под запрос

Продавец весь день смотрит десять последних новых заказов:

```python
import project  # noqa: F401

from django.db import connection, models

from shop.models import Order


def plan(title, queryset):
    lines = queryset.explain(analyze=True, costs=False, timing=False, summary=False, buffers=False).splitlines()
    print(title)
    for line in lines:
        print("   ", line)


new_orders = Order.objects.filter(status="new").order_by("-created_at")[:10]
plan("without an index:", new_orders)

index = models.Index(fields=["-created_at"], name="new_orders", condition=models.Q(status="new"))
with connection.schema_editor() as editor:  # in a project: Meta.indexes and a migration
    editor.add_index(Order, index)
plan("a partial index:", new_orders)
```

Разбор:

- Без индекса база прочитала все заказы и отсортировала подходящие (`Seq Scan`, `Sort`).
- **Частичный индекс** (partial index) содержит только новые заказы в нужном порядке. База берёт первые десять и останавливается: сортировка исчезла.
- Маленькая таблица не покажет разницы: планировщик и с индексом выберет полный просмотр. Проверяйте на данных рабочего размера.

| Запрос | Индекс |
|---|---|
| `filter(customer=c).order_by("-created_at")` | `fields=["customer", "-created_at"]` |
| `filter(email__iexact=…)` | `Index(Upper("email"), name=…)` |
| `name__icontains` | триграммы `GinIndex` с `gin_trgm_ops` |
| редкое значение статуса | `condition=Q(...)` |

`ForeignKey` получает индекс сам. Каждый индекс замедляет запись, поэтому неиспользуемые удаляют. На рабочей базе создают `AddIndexConcurrently` в миграции с `atomic = False`.

## Страницы

```python
import time

import project  # noqa: F401

from shop.models import Order

orders = Order.objects.order_by("id")

for title, make in (
    ("offset 0", lambda: list(orders[:20])),
    ("offset 199000", lambda: list(orders[199_000:199_020])),
    ("after id 199000", lambda: list(orders.filter(id__gt=199_000)[:20])),
):
    make()  # warm up
    started = time.perf_counter()
    page = make()
    print(f"{title}: starts with {page[0].id}, {(time.perf_counter() - started) * 1000:.1f} ms")
```

`OFFSET` читает и выбрасывает все пропущенные строки. Отбор «после последнего показанного» идёт по индексу сразу к месту. Плата: нельзя прыгнуть на страницу 500, порядок должен быть однозначным.

## Потерянное изменение

Два потока добавляют по 100 к одной сумме 1000:

```python
from threading import Barrier, Thread

import project  # noqa: F401

from django.db import connection, transaction
from django.db.models import F

from shop.models import Order

start = Barrier(2)


def careless(pk):
    order = Order.objects.get(pk=pk)
    start.wait()  # both threads have read the same value
    order.total += 100
    order.save()


def in_database(pk):
    start.wait()
    Order.objects.filter(pk=pk).update(total=F("total") + 100)


def locked(pk):
    start.wait()
    with transaction.atomic():
        order = Order.objects.select_for_update().get(pk=pk)
        order.total += 100
        order.save(update_fields=["total"])


def run(change):
    def work():
        change(1)
        connection.close()  # every thread has its own connection

    Order.objects.filter(pk=1).update(total=1000)
    threads = [Thread(target=work) for _ in range(2)]
    for thread in threads:
        thread.start()
    for thread in threads:
        thread.join()
    print(change.__name__, Order.objects.get(pk=1).total)


for change in (careless, in_database, locked):
    run(change)
```

- `careless`: оба прочитали 1000 и оба записали 1100. Одно изменение **потеряно**, ошибки нет.
- `F` поручает сложение базе, одним запросом.
- `select_for_update` ставит блокировку: второй поток ждёт и читает уже новое значение. Нужен, когда решение принимает Python.

## Связанные материалы

- [QuerySet и запросы](../04-querysets/overview.ru.md)
- [Тестирование](../08-testing/overview.ru.md)
- [Стратегии загрузки SQLAlchemy](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)

## Источники

- [Django: indexes](https://docs.djangoproject.com/en/6.1/ref/models/indexes/)
- [Django: select_for_update](https://docs.djangoproject.com/en/6.1/ref/models/querysets/#select-for-update)
- [PostgreSQL: partial indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
