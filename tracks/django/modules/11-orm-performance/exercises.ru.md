---
title: "Упражнения: 11 · Производительность ORM"
lang: ru
track: django
kind: module
doc: exercises
slug: 11-orm-performance
part: 3
tags: [django, orm, performance, database-indexes, n-plus-one, transactions]
versions: "Django 6.1, PostgreSQL 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Упражнения: 11 · Производительность ORM

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Последний заказ

**Задача:** покажите 100 покупателей с суммой последнего заказа за один запрос.

<details>
<summary>Подсказка</summary>


`Subquery` и `OuterRef`.


</details>

<details>
<summary>Решение</summary>


```python
last = Order.objects.filter(customer=OuterRef("pk")).order_by("-created_at").values("total")[:1]
Customer.objects.annotate(last_total=Subquery(last)).defer("about")[:100]
```

Поможет индекс `["customer", "-created_at"]`.


</details>

## 2. Склад без минуса

**Задача:** спишите товар так, чтобы остаток не стал отрицательным при одновременных покупках.

<details>
<summary>Решение</summary>


```python
updated = Product.objects.filter(pk=pk, stock__gte=count).update(stock=F("stock") - count)
if not updated:
    raise OutOfStock
```

Проверка и изменение — один запрос. В модель добавьте `CheckConstraint(condition=Q(stock__gte=0), name="stock_not_negative")` как последнюю защиту.


</details>

## 3. Очередь в таблице

**Задача:** несколько обработчиков берут новые заказы, не мешая друг другу.

<details>
<summary>Решение</summary>


```python
with transaction.atomic():
    order = (
        Order.objects.select_for_update(skip_locked=True)
        .filter(status="new").order_by("id").first()
    )
    if order:
        process(order)
        order.status = "done"
        order.save(update_fields=["status"])
```

`skip_locked` пропускает заказы, взятые другими.


</details>
