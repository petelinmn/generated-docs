---
title: "04 · QuerySet и запросы"
lang: ru
track: django
kind: module
doc: overview
slug: 04-querysets
part: 1
levels: [1, 2, 3, 4]
tags: [django, orm, queryset, n-plus-one, sql]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · QuerySet и запросы

🌐 **Русский** · [English](overview.en.md)

> `QuerySet` — это описание запроса. SQL выполняется только тогда, когда понадобились строки, поэтому запрос можно собирать по частям.

## Коротко

Модуль разбирает чтение данных через ORM Django: фильтры и переходы по связям, выражения `F` и `Q`, агрегаты, проблему N+1 и массовые операции.

## Ключевые идеи

- `QuerySet` ленив и кэширует результат после вычисления.
- `__` в имени аргумента переходит по связи или задаёт сравнение.
- `F` считает на стороне базы, `Q` объединяет условия.
- `select_related` делает соединение, `prefetch_related` — отдельный запрос.
- `update()` и `delete()` работают сразу со всеми строками и не вызывают `save()`.

## Минимальный пример

```python
from django.db import models


class Category(models.Model):
    name = models.CharField(max_length=50, unique=True)

    def __str__(self):
        return self.name


class Product(models.Model):
    category = models.ForeignKey(Category, on_delete=models.PROTECT, related_name="products")
    name = models.CharField(max_length=100)
    price = models.IntegerField()
    stock = models.IntegerField(default=0)

    def __str__(self):
        return self.name
```

```python
import django
from django.conf import settings

settings.configure(
    DEBUG=True,  # record executed SQL in connection.queries
    INSTALLED_APPS=["shop"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
)
django.setup()

from django.core.management import call_command
from django.db import connection, reset_queries

from shop.models import Category, Product

call_command("migrate", run_syncdb=True, verbosity=0)

green = Category.objects.create(name="Green")
black = Category.objects.create(name="Black")
Category.objects.create(name="Herbal")
Product.objects.create(category=green, name="Sencha", price=450, stock=10)
Product.objects.create(category=green, name="Gyokuro", price=900, stock=0)
Product.objects.create(category=black, name="Assam", price=320, stock=25)
Product.objects.create(category=black, name="Keemun", price=520, stock=5)
reset_queries()


def queries():
    """Return how many SQL queries ran since the last call."""
    count = len(connection.queries)
    reset_queries()
    return count
```

```python
from bootstrap import Product, connection, queries

products = Product.objects.filter(stock__gt=0)
cheap = products.filter(price__lt=500).order_by("price")
print("after building:", queries())

print([p.name for p in cheap])
print("after iteration:", queries())
print(str(cheap.query))

print(len(cheap), [p.name for p in cheap])
print("second time:", queries())
```

```bash
python lazy.py
```

```text
after building: 0
['Assam', 'Sencha']
after iteration: 1
SELECT "shop_product"."id", "shop_product"."category_id", "shop_product"."name", "shop_product"."price", "shop_product"."stock" FROM "shop_product" WHERE ("shop_product"."stock" > 0 AND "shop_product"."price" < 500) ORDER BY "shop_product"."price" ASC
2 ['Assam', 'Sencha']
second time: 0
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Выборки, фильтры, агрегаты по моделям | ORM |
| Сложный отчёт с оконными функциями и несколькими уровнями | ORM с выражениями или `raw()` |
| Миллионы изменений | `update()`, `bulk_create`, SQL |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ленивость, фильтры, связи, `F`, `Q`, агрегаты |
| [2. Продвинутая теория](advanced.ru.md) | N+1, `select_related` и `prefetch_related`, массовые операции, блокировки |
| [3. Экспертная теория](expert.ru.md) | кэш `QuerySet`, соединения и дубликаты, подзапросы, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 04-querysets level 5` |
| 6. Тесты | пока не создан — `/learn django 04-querysets level 6` |

## Связанные материалы

- [Модели и миграции](../03-models-and-migrations/overview.ru.md)
- [Агрегация в SQL](../../../sql/modules/04-aggregation/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [SQLAlchemy](../../../sqlalchemy/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [06 · Стратегии загрузки (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)
- [11 · Производительность ORM (Django)](../11-orm-performance/overview.ru.md)
