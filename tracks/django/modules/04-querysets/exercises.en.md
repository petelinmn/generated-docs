---
title: "Exercises: 04 · QuerySets and queries"
lang: en
track: django
kind: module
doc: exercises
slug: 04-querysets
part: 1
tags: [django, orm, queryset, n-plus-one, sql]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Exercises: 04 · QuerySets and queries

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The module's `bootstrap.py` and models are used.

## 1. A report by category

**Task:** for categories with products print the name, the number of products and the number out of stock.

<details>
<summary>Hint</summary>


`Count` with a `filter` argument.


</details>

<details>
<summary>Solution</summary>


```python
from django.db.models import Count, Q

from bootstrap import Category

report = (
    Category.objects.annotate(total=Count("products"), sold_out=Count("products", filter=Q(products__stock=0)))
    .filter(total__gt=0)
    .order_by("name")
)
for row in report.values_list("name", "total", "sold_out"):
    print(row)
```

```bash
python ex1.py
```

```text
('Black', 2, 0)
('Green', 2, 1)
```


</details>

## 2. The most expensive

**Task:** the three most expensive products in stock with the category name, in one query.

<details>
<summary>Hint</summary>


`select_related` and a slice.


</details>

<details>
<summary>Solution</summary>


```python
Product.objects.select_related("category").filter(stock__gt=0).order_by("-price")[:3]
```


</details>

## 3. Taking from stock

**Task:** a function takes `n` units only if there are enough, without a race.

<details>
<summary>Hint</summary>


The condition in `filter`, the change through `F`; `update` returns the number of rows.


</details>

<details>
<summary>Solution</summary>


```python
def take(product_id: int, n: int) -> bool:
    changed = Product.objects.filter(pk=product_id, stock__gte=n).update(stock=F("stock") - n)
    return changed == 1
```


</details>

## 4. Empty categories

**Task:** categories without products.

<details>
<summary>Hint</summary>


`products__isnull` or `~Exists`.


</details>

<details>
<summary>Solution</summary>


```python
Category.objects.filter(~Exists(Product.objects.filter(category=OuterRef("pk"))))
```


</details>
