---
title: "Упражнения: 04 · QuerySet и запросы"
lang: ru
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

# Упражнения: 04 · QuerySet и запросы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используются `bootstrap.py` и модели модуля.

## 1. Отчёт по категориям

**Задача:** для категорий с товарами выведите название, число товаров и число отсутствующих на складе.

<details>
<summary>Подсказка</summary>


`Count` с аргументом `filter`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Самые дорогие

**Задача:** три самых дорогих товара в наличии вместе с названием категории, одним запросом.

<details>
<summary>Подсказка</summary>


`select_related` и срез.


</details>

<details>
<summary>Решение</summary>


```python
Product.objects.select_related("category").filter(stock__gt=0).order_by("-price")[:3]
```


</details>

## 3. Списание со склада

**Задача:** функция списывает `n` единиц, только если их хватает, без гонки.

<details>
<summary>Подсказка</summary>


Условие в `filter`, изменение через `F`; `update` возвращает число строк.


</details>

<details>
<summary>Решение</summary>


```python
def take(product_id: int, n: int) -> bool:
    changed = Product.objects.filter(pk=product_id, stock__gte=n).update(stock=F("stock") - n)
    return changed == 1
```


</details>

## 4. Пустые категории

**Задача:** категории без товаров.

<details>
<summary>Подсказка</summary>


`products__isnull` или `~Exists`.


</details>

<details>
<summary>Решение</summary>


```python
Category.objects.filter(~Exists(Product.objects.filter(category=OuterRef("pk"))))
```


</details>
