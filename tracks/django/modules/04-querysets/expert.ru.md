---
title: "04 · QuerySet и запросы: экспертная теория"
lang: ru
track: django
kind: module
doc: expert
slug: 04-querysets
part: 1
tags: [django, orm, queryset, n-plus-one, sql]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · QuerySet и запросы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Кэш QuerySet

```python
from bootstrap import Product, queries

products = Product.objects.order_by("name")
products[0]
products[0]
print("index before evaluation:", queries())
list(products)
products[0]
print("list, then index:", queries())

if products.filter(stock=0):  # a new QuerySet, loads all matching rows
    pass
print("if queryset:", queries())

fresh = Product.objects.all()
fresh.count()
list(fresh)
fresh.count()
print("count, list, count:", queries())

sencha = Product.objects.get(name="Sencha")
Product.objects.filter(pk=sencha.pk).update(stock=100)
print(sencha.stock, end=" ")
sencha.refresh_from_db()
print(sencha.stock)
```

```bash
python cache.py
```

```text
index before evaluation: 2
list, then index: 1
if queryset: 1
count, list, count: 2
10 100
```

- Индекс у невычисленного `QuerySet` — отдельный запрос каждый раз; после `list` берётся из кэша.
- `if queryset` загружает все строки: для проверки есть `exists()`.
- `count()` до загрузки идёт в базу, после загрузки берёт длину кэша.
- Объект в памяти не обновляется сам после `update`: нужен `refresh_from_db`.

## Соединения, дубликаты и подзапросы

```python
from django.db.models import Count, Exists, OuterRef, Q, Subquery, Sum

from bootstrap import Category, Product

# a join over a reverse relation repeats the parent
rows = Category.objects.filter(products__price__gt=300)
print(rows.count(), sorted(c.name for c in rows))
print(rows.distinct().count())

# Exists asks a yes/no question and does not multiply rows
expensive = Product.objects.filter(category=OuterRef("pk"), price__gt=300)
print(list(Category.objects.filter(Exists(expensive)).order_by("name")))

# one filter() call: the same product; two calls: any products
same = Category.objects.filter(products__price__lt=500, products__stock=0)
any_ = Category.objects.filter(products__price__lt=500).filter(products__stock=0)
print(list(same), list(any_))

cheapest = Product.objects.filter(category=OuterRef("pk")).order_by("price")
for c in Category.objects.annotate(cheapest=Subquery(cheapest.values("name")[:1])).order_by("name"):
    print(c.name, c.cheapest)

# two joins in one annotate multiply each other
stats = Category.objects.annotate(n=Count("products"), stock=Sum("products__stock")).get(name="Green")
print(stats.n, stats.stock)
```

```bash
python joins.py
```

```text
4 ['Black', 'Black', 'Green', 'Green']
2
[<Category: Black>, <Category: Green>]
[] [<Category: Green>]
Black Assam
Green Sencha
Herbal None
2 10
```

- Фильтр по обратной связи повторяет родителя по числу совпадений: `distinct` или `Exists`.
- Два условия в одном `filter` относятся к одной связанной строке, в двух вызовах — к любым.
- `Subquery` с `OuterRef` выбирает значение для каждой внешней строки.
- Несколько агрегатов по разным связям в одном `annotate` перемножают строки: считают подзапросами или с `distinct=True` для `Count`. Здесь связь одна, и числа верны.

## Справочник

| Группа | Методы |
|---|---|
| возвращают `QuerySet` | `filter`, `exclude`, `annotate`, `alias`, `order_by`, `distinct`, `values`, `values_list`, `select_related`, `prefetch_related`, `only`, `defer`, `union`, `select_for_update`, `using`, `none` |
| выполняют запрос | `get`, `first`, `last`, `count`, `exists`, `aggregate`, `in_bulk`, `iterator`, `explain`, `contains` |
| меняют данные | `create`, `get_or_create`, `update_or_create`, `bulk_create`, `bulk_update`, `update`, `delete` |

У асинхронных вариантов префикс `a`: `aget`, `acount`, `async for`.

## Подвохи

- `order_by` по умолчанию из `Meta.ordering` участвует в `GROUP BY`-запросах и может менять группы; сбрасывают пустым `order_by()`.
- Без `order_by` порядок строк не гарантирован.
- `exclude` по обратной связи с несколькими условиями не всегда означает «ни одной такой строки» так, как ожидается: надёжнее `~Exists`.
- Обращение к полю, исключённому `only`/`defer`, делает запрос на каждый объект.
- `iterator()` читает порциями и не кэширует.

## Вопросы с собеседований

<details>
<summary>Когда выполняется `QuerySet`?</summary>


При переборе, `len`, `list`, проверке истинности, `repr`, срезе с шагом и методах вроде `count`.


</details>

<details>
<summary>Чем `select_related` отличается от `prefetch_related`?</summary>


Соединение в одном запросе против отдельных запросов со склейкой в Python.


</details>

<details>
<summary>Что такое N+1 и как найти?</summary>


Запрос на каждый элемент списка; видно по числу запросов.


</details>

<details>
<summary>Зачем `F`?</summary>


Вычислить на стороне базы без гонки «прочитал — записал».


</details>

<details>
<summary>`aggregate` или `annotate`?</summary>


Одно значение на весь набор или поле на каждую строку.


</details>

<details>
<summary>Вызывает ли `update()` метод `save()`?</summary>


Нет.


</details>

<details>
<summary>Как получить один объект безопасно?</summary>


`filter(...).first()` или `get` с обработкой `DoesNotExist`.


</details>

<details>
<summary>Почему появились дубликаты?</summary>


Соединение по связи «ко многим».


</details>

<details>
<summary>Что делает `select_for_update`?</summary>


Блокирует выбранные строки до конца транзакции.


</details>

<details>
<summary>Как защититься от гонки в `get_or_create`?</summary>


Уникальное ограничение в базе.


</details>

## Чек-лист code review

- Нет обращения к связям в цикле без предзагрузки.
- Счётчики меняются через `F`.
- Для проверки наличия — `exists`.
- Есть явный `order_by` там, где важен порядок.
- Изменения нескольких объектов обёрнуты в `atomic`.
- SQL из строк с данными пользователя не склеивается.

## Связанные материалы

- [Модели и миграции](../03-models-and-migrations/overview.ru.md)
- [Агрегация в SQL](../../../sql/modules/04-aggregation/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [SQLAlchemy](../../../sqlalchemy/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)

## Источники

- [QuerySets are lazy](https://docs.djangoproject.com/en/6.1/topics/db/queries/#querysets-are-lazy)
- [Spanning multi-valued relationships](https://docs.djangoproject.com/en/6.1/topics/db/queries/#spanning-multi-valued-relationships)
- [Query expressions](https://docs.djangoproject.com/en/6.1/ref/models/expressions/)
