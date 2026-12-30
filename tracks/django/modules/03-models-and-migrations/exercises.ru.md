---
title: "Упражнения: 03 · Модели и миграции"
lang: ru
track: django
kind: module
doc: exercises
slug: 03-models-and-migrations
part: 1
tags: [django, orm, models, migrations, database]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Упражнения: 03 · Модели и миграции

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Клиент и заказ

**Задача:** добавьте в `shop/models.py` модели `Customer` (email, уникальный) и `Order` (клиент, дата создания). Клиента с заказами удалить нельзя.

<details>
<summary>Подсказка</summary>


`ForeignKey(..., on_delete=models.PROTECT)`.


</details>

<details>
<summary>Решение</summary>


```python
class Customer(models.Model):
    email = models.EmailField(unique=True)


class Order(models.Model):
    customer = models.ForeignKey(Customer, on_delete=models.PROTECT, related_name="orders")
    created = models.DateTimeField(auto_now_add=True)
```

Затем `makemigrations shop` и `migrate shop`.


</details>

## 2. Отзывы с ограничениями

**Задача:** модель `Review`: один отзыв автора на товар, оценка от 1 до 5, проверяемая базой.

**Ожидаемый результат:** повторный отзыв и оценка 9 отклоняются.

<details>
<summary>Подсказка</summary>


`UniqueConstraint` и `CheckConstraint`.


</details>

<details>
<summary>Решение</summary>


```python
import django
from django.conf import settings

settings.configure(DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}})
django.setup()

from django.core.validators import MaxValueValidator, MinValueValidator
from django.db import IntegrityError, connection, models


class Review(models.Model):
    product = models.CharField(max_length=50)
    author = models.CharField(max_length=50)
    rating = models.IntegerField(validators=[MinValueValidator(1), MaxValueValidator(5)])

    class Meta:
        app_label = "shop"
        constraints = [
            models.UniqueConstraint(fields=["product", "author"], name="one_review_per_author"),
            models.CheckConstraint(condition=models.Q(rating__range=(1, 5)), name="rating_1_5"),
        ]


with connection.schema_editor() as editor:
    editor.create_model(Review)

Review.objects.create(product="Sencha", author="Ann", rating=5)
for data in [{"author": "Ann", "rating": 4}, {"author": "Bob", "rating": 9}]:
    try:
        Review.objects.create(product="Sencha", **data)
    except IntegrityError as error:
        print(error)
```

```text
UNIQUE constraint failed: shop_review.product, shop_review.author
CHECK constraint failed: rating_1_5
```


</details>

## 3. Миграция данных

**Задача:** напишите миграцию, создающую категорию `Other`, с возможностью отката.

<details>
<summary>Подсказка</summary>


`makemigrations shop --empty`, `RunPython` с двумя функциями.


</details>

<details>
<summary>Решение</summary>


```python
def create_default(apps, schema_editor):
    apps.get_model("shop", "Category").objects.get_or_create(name="Other")


def remove_default(apps, schema_editor):
    apps.get_model("shop", "Category").objects.filter(name="Other").delete()


class Migration(migrations.Migration):
    dependencies = [("shop", "0002_product_stock")]
    operations = [migrations.RunPython(create_default, remove_default)]
```


</details>

## 4. Списание без потери

**Задача:** перепишите списание со склада так, чтобы параллельные сохранения не теряли изменения и остаток не уходил в минус.

<details>
<summary>Подсказка</summary>


`filter(...).update(stock=F("stock") - n)` с условием на остаток.


</details>

<details>
<summary>Решение</summary>


```python
from django.db.models import F

updated = Product.objects.filter(pk=pk, stock__gte=qty).update(stock=F("stock") - qty)
if not updated:
    raise ValueError("not enough stock")
```

Вычитание и проверка выполняются одним SQL-оператором.


</details>
