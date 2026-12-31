---
title: "04 · QuerySet и запросы: продвинутая теория"
lang: ru
track: django
kind: module
doc: advanced
slug: 04-querysets
part: 1
tags: [django, orm, queryset, n-plus-one, sql]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · QuerySet и запросы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## N+1

**N+1** — один запрос за списком и ещё по одному на каждый элемент. Возникает, когда связанный объект читают в цикле.

```python
from django.db.models import Prefetch

from bootstrap import Category, Product, queries

for product in Product.objects.all():
    product.category.name
print("plain:", queries())

for product in Product.objects.select_related("category"):
    product.category.name
print("select_related:", queries())

for category in Category.objects.all():
    list(category.products.all())
print("reverse, plain:", queries())

for category in Category.objects.prefetch_related("products"):
    list(category.products.all())
print("prefetch_related:", queries())

in_stock = Prefetch("products", queryset=Product.objects.filter(stock__gt=0), to_attr="available")
for category in Category.objects.prefetch_related(in_stock).order_by("name"):
    print(category.name, category.available)
print("Prefetch:", queries())
```

```bash
python nplus.py
```

```text
plain: 5
select_related: 1
reverse, plain: 4
prefetch_related: 2
Black [<Product: Assam>, <Product: Keemun>]
Green [<Product: Sencha>]
Herbal []
Prefetch: 2
```

| Метод | Как | Для каких связей |
|---|---|---|
| `select_related` | `JOIN` в том же запросе | `ForeignKey`, `OneToOneField` (к одному объекту) |
| `prefetch_related` | второй запрос с `IN`, склейка в Python | обратные связи и `ManyToManyField` |

- `Prefetch` задаёт свой `QuerySet` для связанных объектов и имя атрибута.
- Вызов `category.products.filter(...)` после `prefetch_related` делает новый запрос: кэш относится только к `all()`.

## Массовые операции и транзакции

```python
from django.db import transaction

from bootstrap import Category, Product, queries

herbal = Category.objects.get(name="Herbal")
Product.objects.bulk_create([Product(category=herbal, name=n, price=200) for n in ("Mint", "Lime")])
queries()

changed = Product.objects.filter(category=herbal).update(price=250)
print(changed, "rows,", queries(), "query")

obj, created = Product.objects.get_or_create(name="Mint", category=herbal, defaults={"price": 999})
print(obj.price, created)
obj, created = Product.objects.update_or_create(name="Mint", category=herbal, defaults={"price": 270})
print(obj.price, created)

deleted, by_model = Product.objects.filter(category=herbal).delete()
print(deleted, by_model)

try:
    with transaction.atomic():
        product = Product.objects.select_for_update().get(name="Assam")
        product.stock -= 1
        product.save(update_fields=["stock"])
        raise RuntimeError("payment failed")
except RuntimeError as error:
    print(error, "-> stock", Product.objects.get(name="Assam").stock)
```

```bash
python bulk.py
```

```text
2 rows, 1 query
250 False
270 False
2 {'shop.Product': 2}
payment failed -> stock 25
```

- `update`, `delete` и `bulk_create` выполняются на стороне базы и **не вызывают** `save()` моделей; `update` и `bulk_create` не посылают сигналы сохранения.
- `get_or_create` использует `defaults` только при создании. Без ограничения уникальности в базе два параллельных вызова могут создать два объекта.
- `transaction.atomic` откатывает всё при исключении.
- `select_for_update` блокирует строки до конца транзакции; вне транзакции он не имеет смысла. SQLite такую блокировку не поддерживает и игнорирует её.

## Отладка запросов

- `connection.queries` при `DEBUG=True`;
- `QuerySet.explain()` — план выполнения;
- логгер `django.db.backends`;
- в тестах — `assertNumQueries`.

## Связанные материалы

- [Модели и миграции](../03-models-and-migrations/overview.ru.md)
- [Агрегация в SQL](../../../sql/modules/04-aggregation/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [SQLAlchemy](../../../sqlalchemy/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)

## Источники

- [Database access optimization](https://docs.djangoproject.com/en/6.1/topics/db/optimization/)
- [Database transactions](https://docs.djangoproject.com/en/6.1/topics/db/transactions/)
- [select_for_update](https://docs.djangoproject.com/en/6.1/ref/models/querysets/#select-for-update)
