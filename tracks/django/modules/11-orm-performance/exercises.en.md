---
title: "Exercises: 11 · ORM performance"
lang: en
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

# Exercises: 11 · ORM performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. The last order

**Task:** show 100 customers with the total of the last order with one query.

<details>
<summary>Hint</summary>


`Subquery` and `OuterRef`.


</details>

<details>
<summary>Solution</summary>


```python
last = Order.objects.filter(customer=OuterRef("pk")).order_by("-created_at").values("total")[:1]
Customer.objects.annotate(last_total=Subquery(last)).defer("about")[:100]
```

The index `["customer", "-created_at"]` helps.


</details>

## 2. A stock without a minus

**Task:** write goods off so that the stock does not become negative with simultaneous purchases.

<details>
<summary>Solution</summary>


```python
updated = Product.objects.filter(pk=pk, stock__gte=count).update(stock=F("stock") - count)
if not updated:
    raise OutOfStock
```

The check and the change are one query. Add `CheckConstraint(condition=Q(stock__gte=0), name="stock_not_negative")` to the model as the last protection.


</details>

## 3. A queue in a table

**Task:** several workers take new orders without disturbing each other.

<details>
<summary>Solution</summary>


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

`skip_locked` passes over the orders taken by others.


</details>
