---
title: "03 · Модели и миграции: базовая теория"
lang: ru
track: django
kind: module
doc: basics
slug: 03-models-and-migrations
part: 1
tags: [django, orm, models, migrations, database]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Модели и миграции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-project-and-apps/basics.ru.md); [SQL](../../../sql/overview.ru.md): таблицы, ключи · **Время:** ~2 ч

## О чём этот модуль

В [модуле 02](../02-views-urls-templates/basics.ru.md) товары лежали в словаре и пропадали вместе с процессом. Каталог «Лавки чая» переезжает в базу данных. К концу модуля читатель умеет:

- описать таблицы классами и связать их;
- создать и применить миграцию;
- создавать, читать и изменять объекты;
- добавить поле к уже работающей таблице.

## Модель: класс как чертёж таблицы

**ORM** (object-relational mapper) — слой, который переводит операции с объектами в SQL. **Модель** — класс, унаследованный от `models.Model`: класс соответствует таблице, объект — строке, атрибут — столбцу. **Миграция** — файл с операциями изменения схемы; история миграций показывает, как база пришла к нынешнему виду.

```mermaid
flowchart LR
  M["models.py"] -->|"makemigrations"| F["migrations/0001_initial.py"]
  F -->|"migrate"| DB[("database")]
  DB --- T["django_migrations: applied"]
```

## Подготовка

Мини-проект из одного приложения `shop`. Файл `manage.py`:

```python
import sys

from django.conf import settings
from django.core.management import execute_from_command_line

settings.configure(
    INSTALLED_APPS=["shop"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": "shop.sqlite3"}},
    USE_TZ=True,
)
execute_from_command_line(sys.argv)
```

`shop/models.py`:

```python
from django.db import models


class Category(models.Model):
    name = models.CharField(max_length=50, unique=True)

    def __str__(self):
        return self.name


class Product(models.Model):
    category = models.ForeignKey(Category, on_delete=models.PROTECT, related_name="products")
    name = models.CharField(max_length=100)
    price = models.DecimalField(max_digits=8, decimal_places=2)
    description = models.TextField(blank=True)
    created = models.DateTimeField(auto_now_add=True)

    def __str__(self):
        return f"{self.name} ({self.price})"
```

## Поля и связи

| Поле | Столбец |
|---|---|
| `CharField(max_length=…)` | строка ограниченной длины |
| `TextField` | длинный текст |
| `IntegerField`, `PositiveIntegerField` | целые |
| `DecimalField(max_digits, decimal_places)` | деньги и точные дроби |
| `BooleanField` | логическое |
| `DateTimeField` | дата и время; `auto_now_add` — при создании |
| `ForeignKey` | многие к одному |
| `ManyToManyField` | многие ко многим |

Первичный ключ `id` добавляется сам. `blank=True` разрешает пустое значение при проверке форм, `null=True` — `NULL` в базе; у строковых полей обычно достаточно `blank`.

`ForeignKey` требует параметр `on_delete`. `PROTECT` запрещает удалить категорию, пока в ней есть товары. `related_name="products"` даёт обратный доступ `category.products`.

## Миграции

```bash
mkdir -p shop/migrations
touch shop/__init__.py shop/migrations/__init__.py
python manage.py makemigrations shop
python manage.py sqlmigrate shop 0001
python manage.py migrate shop
```

```text
Migrations for 'shop':
  shop\migrations\0001_initial.py
    + Create model Category
    + Create model Product
BEGIN;
--
-- Create model Category
--
CREATE TABLE "shop_category" ("id" integer NOT NULL PRIMARY KEY AUTOINCREMENT, "name" varchar(50) NOT NULL UNIQUE);
--
-- Create model Product
--
CREATE TABLE "shop_product" ("id" integer NOT NULL PRIMARY KEY AUTOINCREMENT, "name" varchar(100) NOT NULL, "price" decimal NOT NULL, "description" text NOT NULL, "created" datetime NOT NULL, "category_id" bigint NOT NULL REFERENCES "shop_category" ("id") DEFERRABLE INITIALLY DEFERRED);
CREATE INDEX "shop_product_category_id_14d7eea8" ON "shop_product" ("category_id");
COMMIT;
Operations to perform:
  Apply all migrations: shop
Running migrations:
  Applying shop.0001_initial... OK
```

- `makemigrations` сравнил модели с историей и записал `0001_initial.py`. База ещё не менялась.
- `sqlmigrate` показал SQL, который будет выполнен.
- `migrate` выполнил его и отметил миграцию применённой.

## Работа с объектами

Скрипт `use.py` (настройки повторяют `manage.py`):

```python
import django
from django.conf import settings

settings.configure(
    INSTALLED_APPS=["shop"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": "shop.sqlite3"}},
    USE_TZ=True,
)
django.setup()

from django.db import IntegrityError
from django.db.models import ProtectedError

from shop.models import Category, Product

tea = Category.objects.create(name="Green")
sencha = Product.objects.create(category=tea, name="Sencha", price="500.00")
tea.products.create(name="Gyokuro", price="900.00")

print(sencha.pk, sencha, "|", sencha.category)
print(list(tea.products.order_by("price")))
print(Product.objects.filter(price__lt=600).count())

sencha.price = "550.00"
sencha.save()
print(Product.objects.get(pk=sencha.pk).price)

try:
    Category.objects.create(name="Green")
except IntegrityError as error:
    print("IntegrityError:", error)
try:
    tea.delete()
except ProtectedError:
    print("ProtectedError: the category still has products")
```

```text
1 Sencha (500.00) | Green
[<Product: Sencha (500.00)>, <Product: Gyokuro (900.00)>]
1
550.00
IntegrityError: UNIQUE constraint failed: shop_category.name
ProtectedError: the category still has products
```

- `create` сразу выполняет `INSERT`; у объекта появляется `pk`.
- `price__lt=600` — условие «цена меньше 600»; запросы подробно разбирает модуль 04 в [дорожной карте](../../overview.ru.md).
- Изменение атрибута попадает в базу только после `save()`.
- Уникальность и `PROTECT` не дают испортить данные.

## Многие ко многим

У товара несколько меток («зелёный», «Япония»), и у метки много товаров. Такую связь объявляют полем `ManyToManyField`: Django сам создаёт промежуточную таблицу с парами ключей. Модели в файле `tags/models.py` приложения `tags`:

```python
from django.db import models


class Tag(models.Model):
    name = models.CharField(max_length=30)


class Product(models.Model):
    name = models.CharField(max_length=50)
    tags = models.ManyToManyField(Tag, related_name="products")
```

Скрипт `run.py`:

```python
from django.conf import settings

settings.configure(
    INSTALLED_APPS=["tags"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
)

import django
from django.core.management import call_command

django.setup()
call_command("migrate", run_syncdb=True, verbosity=0)  # tables without migration files

from tags.models import Product, Tag

green, japan = Tag.objects.create(name="green"), Tag.objects.create(name="japan")
sencha = Product.objects.create(name="Sencha")
assam = Product.objects.create(name="Assam")
sencha.tags.add(green, japan)
assam.tags.create(name="black")

print([tag.name for tag in sencha.tags.order_by("name")])
print([product.name for product in green.products.all()])
print(Product.objects.get(tags__name="black").name)
sencha.tags.remove(japan)
print(sencha.tags.count(), Tag.objects.count())
```

```text
['green', 'japan']
['Sencha']
Assam
1 3
```

- `add` и `remove` меняют строки промежуточной таблицы и выполняются сразу, без `save()`.
- `related_name="products"` даёт доступ со стороны метки.
- `tags__name` — переход по связи в условии запроса: двойное подчёркивание.
- После `remove` метка `japan` осталась в своей таблице: удалена только связь.

Если у связи есть свои данные (количество товара в заказе), промежуточную таблицу описывают отдельной моделью и указывают в `through`.

## Изменение модели

Магазину понадобился остаток на складе. В `Product` добавляется поле:

```python
stock = models.PositiveIntegerField(default=0)
```

```text
Migrations for 'shop':
  shop\migrations\0002_product_stock.py
    + Add field stock to product
shop
 [X] 0001_initial
 [ ] 0002_product_stock
Operations to perform:
  Apply all migrations: shop
Running migrations:
  Applying shop.0002_product_stock... OK
Operations to perform:
  Target specific migration: 0001_initial, from shop
Running migrations:
  Rendering model states... DONE
  Unapplying shop.0002_product_stock... OK
No changes detected
```

Команды: `makemigrations`, `showmigrations`, `migrate`, откат `migrate shop 0001`, проверка `makemigrations --check --dry-run`. `default` нужен потому, что в таблице уже есть строки: им надо чем-то заполнить новый столбец.

## Когда использовать

**Подходит:** приложение владеет своей схемой и развивает её вместе с кодом.

**Не подходит:** чужая база, схему которой меняют другие, — тогда `managed = False` и миграции ведут там.

| Способ | Схема | Когда |
|---|---|---|
| Django ORM | из моделей | проект на Django |
| [SQLAlchemy + Alembic](../../../sqlalchemy/overview.ru.md) | из моделей | вне Django |
| SQL-скрипты | пишутся вручную | полный контроль |

## Попробуйте сами

<details>
<summary>Что будет, если добавить поле без `default` и без `null=True`, когда в таблице есть строки?</summary>


`makemigrations` спросит, чем заполнить существующие строки: разовым значением или лучше задать `default` в модели. Без ответа миграция не создаётся.


</details>

<details>
<summary>Что изменится при `on_delete=models.CASCADE`?</summary>


`tea.delete()` удалит категорию вместе со всеми её товарами без ошибки.


</details>

## Ошибки новичка

- ❌ Хранить деньги в `FloatField` → ✅ `DecimalField`.
- ❌ Не коммитить миграции → ✅ коммитить вместе с моделями.
- ❌ Изменить модель и забыть `makemigrations` → ✅ проверять `makemigrations --check` в CI.
- ❌ Ждать, что `save()` проверит поля → ✅ формы, `full_clean()` и ограничения.

## Итоги

- Модель описывает таблицу, миграция меняет схему.
- `makemigrations` создаёт файл, `migrate` применяет, `sqlmigrate` показывает SQL.
- Связи объявляются полями, `on_delete` обязателен.
- Изменения объектов сохраняет `save()`.

**Дальше:** как формулировать выборки, что такое ленивый `QuerySet`, агрегаты — модуль 04 в [дорожной карте](../../overview.ru.md).

## Связанные материалы

- [01 · Проект и приложения](../01-project-and-apps/overview.ru.md)
- [02 · Представления, URL, шаблоны](../02-views-urls-templates/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Трек SQLAlchemy](../../../sqlalchemy/overview.ru.md)

## Источники

- [Models](https://docs.djangoproject.com/en/6.1/topics/db/models/)
- [Migrations](https://docs.djangoproject.com/en/6.1/topics/migrations/)
- [Model field reference](https://docs.djangoproject.com/en/6.1/ref/models/fields/)
