---
title: "04 · QuerySet и запросы: базовая теория"
lang: ru
track: django
kind: module
doc: basics
slug: 04-querysets
part: 1
tags: [django, orm, queryset, n-plus-one, sql]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · QuerySet и запросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-models-and-migrations/basics.ru.md), [SELECT и JOIN в SQL](../../../sql/modules/03-joins/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 03](../03-models-and-migrations/basics.ru.md) описаны модели каталога «Лавки чая» и созданы таблицы. Теперь из них нужно доставать данные: товары в наличии, дешевле пятисот рублей, по категориям, с суммами. Django делает это без ручного SQL — через объект **`QuerySet`**. К концу модуля читатель умеет:

- строить фильтры и переходить по связям;
- получать один объект, список, словари или отдельные значения;
- считать суммы и количества;
- понимать, когда именно выполняется запрос.

## Модель: бланк заказа на склад

`QuerySet` похож на бланк заявки: пока в него вписывают условия, на склад никто не идёт. Идут, только когда понадобился сам товар.

```mermaid
flowchart LR
  A["Product.objects"] --> B["filter / exclude / order_by<br/>new QuerySet each time"]
  B --> C{"rows needed?"}
  C -->|"no"| B
  C -->|"iteration, list, len, if"| D["SQL query"] --> E["objects + cache"]
```

- **Менеджер** `Product.objects` — точка входа к запросам модели.
- Каждый вызов `filter` возвращает **новый** `QuerySet`, исходный не меняется.
- **Вычисление** (evaluation) — момент, когда SQL уходит в базу: перебор, `list()`, `len()`, проверка в `if`, срез с шагом.

## Подготовка

Приложение из двух файлов. Модели, `shop/models.py` (рядом пустой `shop/__init__.py`):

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

Настройка и тестовые данные, `bootstrap.py`. Функция `queries` считает выполненные запросы: это возможно при `DEBUG=True`.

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

`run_syncdb=True` создаёт таблицы приложения без файлов миграций — удобно для опытов. Выводы получены на Django 6.1 и SQLite.

## Ленивость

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

Разбор:

- Два `filter` и `order_by` не выполнили ни одного запроса.
- Перебор выполнил один запрос; условия обоих `filter` объединены через `AND`.
- `str(queryset.query)` показывает SQL — для чтения, а не для выполнения: значения в нём не экранированы.
- Повторный перебор запросов не сделал: результат **закэширован** в объекте `cheap`.

## Фильтры и формы результата

```python
from bootstrap import Product

print(list(Product.objects.filter(name__icontains="KU")))
print(list(Product.objects.filter(price__range=(300, 500)).values_list("name", flat=True)))
print(list(Product.objects.filter(category__name="Green").values("name", "price")))
print(list(Product.objects.exclude(stock=0).order_by("-price")[:2]))
print(Product.objects.filter(name="Assam").exists(), Product.objects.count())

for lookup in ({"name": "Puer"}, {"price__gt": 100}):
    try:
        Product.objects.get(**lookup)
    except Product.DoesNotExist:
        print("DoesNotExist")
    except Product.MultipleObjectsReturned:
        print("MultipleObjectsReturned")
print(Product.objects.filter(name="Puer").first())
```

```bash
python lookups.py
```

```text
[<Product: Gyokuro>]
['Sencha', 'Assam']
[{'name': 'Sencha', 'price': 450}, {'name': 'Gyokuro', 'price': 900}]
[<Product: Keemun>, <Product: Sencha>]
True 4
DoesNotExist
MultipleObjectsReturned
None
```

Разбор:

- После двойного подчёркивания идёт **lookup** — вид сравнения: `icontains` (без учёта регистра), `range`, `lt`, `gt`, `in`, `isnull`, `startswith`.
- `category__name` переходит по внешнему ключу: ORM сам добавит `JOIN`.
- `values` даёт словари, `values_list(flat=True)` — плоский список: объекты моделей не создаются.
- Срез `[:2]` превращается в `LIMIT`; отрицательные индексы не поддерживаются.
- `get` ждёт ровно одну строку и бросает исключение иначе; `first` вернёт `None`.
- `exists` и `count` спрашивают базу, не загружая строки.

## F, Q и агрегаты

`filter(a, b)` соединяет условия через «и». Для «или» нужен объект **`Q`**. Объект **`F`** — ссылка на значение столбца в самой базе.

```python
from django.db.models import Avg, Count, F, Q, Sum

from bootstrap import Category, Product

print(list(Product.objects.filter(Q(price__lt=400) | Q(stock=0)).order_by("name")))

Product.objects.filter(name="Sencha").update(stock=F("stock") - 1)
print(Product.objects.get(name="Sencha").stock)

print(Product.objects.aggregate(total=Sum("stock"), average=Avg("price")))

for category in Category.objects.annotate(n=Count("products")).order_by("name"):
    print(category.name, category.n)

rows = Product.objects.values("category__name").annotate(worth=Sum(F("price") * F("stock"))).order_by("-worth")
print(list(rows))
```

```bash
python fq.py
```

```text
[<Product: Assam>, <Product: Gyokuro>]
9
{'total': 39, 'average': 547.5}
Black 2
Green 2
Herbal 0
[{'category__name': 'Black', 'worth': 10600}, {'category__name': 'Green', 'worth': 4050}]
```

Разбор:

- `Q(...) | Q(...)` — «или», `&` — «и», `~` — отрицание.
- `F("stock") - 1` выполняется в базе одним `UPDATE`: два покупателя не затрут изменения друг друга.
- **`aggregate`** сворачивает весь набор в один словарь.
- **`annotate`** добавляет вычисленное поле каждой строке; у `Herbal` получился ноль.
- `values(...)` перед `annotate` задаёт группировку, как `GROUP BY`.

## Когда использовать

**ORM подходит** для подавляющего большинства запросов приложения: условия собираются из кода, значения передаются параметрами, результат — объекты.

**Не лучший выбор** для тяжёлой аналитики и специфичных возможностей СУБД: понятнее написать SQL.

| Способ | Когда | Цена |
|---|---|---|
| `QuerySet` | обычные выборки и отчёты | SQL нужно проверять |
| выражения `Func`, `Window`, `Subquery` | сложнее, но в рамках ORM | читается хуже |
| `Manager.raw()` | свой SQL, объекты модели | SQL привязан к СУБД |
| `connection.cursor()` | что угодно | вручную всё |

Сравнение с другим ORM языка — в [треке SQLAlchemy](../../../sqlalchemy/overview.ru.md).

## Попробуйте сами

<details>
<summary>Добавьте в `lazy.py` строку `print(products)` сразу после присваивания `products`. Что изменится в подсчёте запросов?</summary>


Печать `QuerySet` вычисляет его (с ограничением на 21 строку) — появится лишний запрос.


</details>

<details>
<summary>Что вернёт `Product.objects.filter(price__lt=500).filter(price__gt=600)`?</summary>


Пустой `QuerySet`: условия соединяются через «и», и ни одна строка не подходит. Ошибки нет.


</details>

<details>
<summary>Замените в `fq.py` `values("category__name")` на `values("category__name", "name")`. Что изменится?</summary>


Группировка станет по паре «категория, товар», и вместо двух сумм получится по строке на каждый товар.


</details>

## Ошибки новичка

- ❌ Считать, что `filter` уже сходил в базу → ✅ запрос выполняется при использовании.
- ❌ `get` там, где строк может быть ноль или много → ✅ `filter(...).first()` или обработка исключений.
- ❌ `p.stock -= 1; p.save()` для счётчиков → ✅ `update(stock=F("stock") - 1)`.
- ❌ `len(queryset)` ради числа строк → ✅ `count()`.

## Итоги

- `QuerySet` описывает запрос и вычисляется лениво.
- Переход по связям и сравнения записываются через `__`.
- `F` и `Q` выражают то, что нельзя передать простыми аргументами.
- `aggregate` — итог по набору, `annotate` — по каждой строке.

**Дальше:** данные из базы показывают пользователю и принимают обратно. Проверку ввода и готовую панель управления дают формы и админка — [модуль 05](../05-forms-and-admin/overview.ru.md).

## Связанные материалы

- [Модели и миграции](../03-models-and-migrations/overview.ru.md)
- [Агрегация в SQL](../../../sql/modules/04-aggregation/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [SQLAlchemy](../../../sqlalchemy/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)

## Источники

- [Making queries](https://docs.djangoproject.com/en/6.1/topics/db/queries/)
- [QuerySet API reference](https://docs.djangoproject.com/en/6.1/ref/models/querysets/)
- [Aggregation](https://docs.djangoproject.com/en/6.1/topics/db/aggregation/)
