---
title: "03 · Модели и миграции: продвинутая теория"
lang: ru
track: django
kind: module
doc: advanced
slug: 03-models-and-migrations
part: 1
tags: [django, orm, models, migrations, database]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Модели и миграции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Что делать при удалении: on_delete

| Значение | Поведение |
|---|---|
| `CASCADE` | удалить ссылающиеся объекты |
| `PROTECT` | запретить удаление (`ProtectedError`) |
| `RESTRICT` | запретить, кроме случая, когда объект и так удаляется каскадом |
| `SET_NULL` | записать `NULL` (нужен `null=True`) |
| `SET_DEFAULT`, `SET(value)` | записать значение |
| `DO_NOTHING` | ничего; целостность на совести базы |

Для заказов обычно `PROTECT`: история не должна исчезать вместе с товаром.

## Ограничения, индексы и choices

Правила, которые должны соблюдаться всегда, задают в `Meta.constraints`: тогда их проверяет сама база, в том числе при массовых операциях и конкурентных запросах.

```python
import django
from django.conf import settings

settings.configure(DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}})
django.setup()

from django.core.exceptions import ValidationError
from django.db import IntegrityError, connection, models, transaction


class Product(models.Model):
    class Status(models.TextChoices):
        DRAFT = "d", "Draft"
        ACTIVE = "a", "On sale"

    sku = models.CharField(max_length=10)
    price = models.IntegerField()
    status = models.CharField(max_length=1, choices=Status, default=Status.DRAFT)

    class Meta:
        app_label = "shop"
        ordering = ["price"]
        constraints = [
            models.UniqueConstraint(fields=["sku"], condition=models.Q(status="a"), name="one_active_sku"),
            models.CheckConstraint(condition=models.Q(price__gt=0), name="price_positive"),
        ]
        indexes = [models.Index(fields=["status", "price"], name="status_price_idx")]


with connection.schema_editor() as editor:
    editor.create_model(Product)

try:
    with transaction.atomic():
        Product.objects.create(sku="TE-1", price=-5)
except IntegrityError as error:
    print("database:", error)

Product.objects.create(sku="TE-1", price=500, status="a")
Product.objects.create(sku="TE-1", price=400)  # a draft with the same sku is allowed
draft = Product(sku="TE-1", price=300, status="a")
try:
    draft.full_clean()
except ValidationError as error:
    print("full_clean:", error.message_dict)

for product in Product.objects.all():
    print(product.sku, product.price, product.get_status_display())
```

```text
database: CHECK constraint failed: price_positive
full_clean: {'__all__': ['Constraint “one_active_sku” is violated.']}
TE-1 400 Draft
TE-1 500 On sale
```

- Условное ограничение уникальности действует только на активные товары.
- `full_clean()` проверяет ограничения заранее и даёт понятную ошибку, но от гонки защищает только база.
- `choices` добавляет метод `get_status_display()`.
- `ordering` задаёт порядок выборок по умолчанию.

## save() не проверяет поля

```python
import django
from django.conf import settings

settings.configure(DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}})
django.setup()

from django.core.exceptions import ValidationError
from django.db import connection, models


class Customer(models.Model):
    email = models.EmailField()
    age = models.PositiveIntegerField()

    class Meta:
        app_label = "shop"


with connection.schema_editor() as editor:
    editor.create_model(Customer)

customer = Customer.objects.create(email="not-an-email", age=30)
print("saved:", customer.pk, customer.email)
try:
    customer.full_clean()
except ValidationError as error:
    print(error.message_dict)
```

```text
saved: 1 not-an-email
{'email': ['Enter a valid email address.']}
```

Проверки полей выполняют формы, сериализаторы и явный `full_clean()`. Код, создающий объекты напрямую, должен вызывать его сам или полагаться на ограничения базы.

## Миграции данных

Кроме схемы, миграция может менять данные операцией `RunPython`. Создать пустой файл: `python manage.py makemigrations shop --empty`.

```python
from django.db import migrations


def create_default(apps, schema_editor):
    Category = apps.get_model("shop", "Category")  # the historical model, not an import
    Category.objects.get_or_create(name="Other")


def remove_default(apps, schema_editor):
    apps.get_model("shop", "Category").objects.filter(name="Other").delete()


class Migration(migrations.Migration):
    dependencies = [("shop", "0002_product_stock")]
    operations = [migrations.RunPython(create_default, remove_default)]
```

- Модель берут из `apps.get_model`, а не импортом: миграция должна видеть таблицу такой, какой она была на этом шаге истории.
- Обратная функция делает миграцию откатываемой.

## Миграции в команде

| Ситуация | Что делать |
|---|---|
| Две ветки создали `0003_…` | `makemigrations --merge` или перегенерировать свою |
| Много мелких миграций | `squashmigrations app 0010` |
| Миграция уже применена на сервере | не редактировать её, а добавить новую |
| Схема изменена вручную | вернуть соответствие, в крайнем случае `migrate --fake` |

Большие таблицы меняют по шагам «расширить, перенести, сузить», чтобы старая и новая версии кода работали одновременно.

## Связанные материалы

- [01 · Проект и приложения](../01-project-and-apps/overview.ru.md)
- [02 · Представления, URL, шаблоны](../02-views-urls-templates/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Трек SQLAlchemy](../../../sqlalchemy/overview.ru.md)

## Источники

- [Constraints reference](https://docs.djangoproject.com/en/6.1/ref/models/constraints/)
- [Model instance reference](https://docs.djangoproject.com/en/6.1/ref/models/instances/)
- [Writing database migrations](https://docs.djangoproject.com/en/6.1/howto/writing-migrations/)
