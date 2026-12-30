---
title: "Exercises: 03 · Models and migrations"
lang: en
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

# Exercises: 03 · Models and migrations

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Customer and order

**Task:** add to `shop/models.py` the models `Customer` (a unique email) and `Order` (customer, creation date). A customer with orders cannot be deleted.

<details>
<summary>Hint</summary>


`ForeignKey(..., on_delete=models.PROTECT)`.


</details>

<details>
<summary>Solution</summary>


```python
class Customer(models.Model):
    email = models.EmailField(unique=True)


class Order(models.Model):
    customer = models.ForeignKey(Customer, on_delete=models.PROTECT, related_name="orders")
    created = models.DateTimeField(auto_now_add=True)
```

Then `makemigrations shop` and `migrate shop`.


</details>

## 2. Reviews with constraints

**Task:** a `Review` model: one review per author and product, a rating from 1 to 5 checked by the database.

**Expected result:** a second review and a rating of 9 are rejected.

<details>
<summary>Hint</summary>


`UniqueConstraint` and `CheckConstraint`.


</details>

<details>
<summary>Solution</summary>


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

## 3. A data migration

**Task:** write a reversible migration that creates the `Other` category.

<details>
<summary>Hint</summary>


`makemigrations shop --empty`, `RunPython` with two functions.


</details>

<details>
<summary>Solution</summary>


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

## 4. Decrement without loss

**Task:** rewrite the stock decrement so that parallel saves lose no changes and stock never goes negative.

<details>
<summary>Hint</summary>


`filter(...).update(stock=F("stock") - n)` with a condition on the stock.


</details>

<details>
<summary>Solution</summary>


```python
from django.db.models import F

updated = Product.objects.filter(pk=pk, stock__gte=qty).update(stock=F("stock") - qty)
if not updated:
    raise ValueError("not enough stock")
```

The subtraction and the check run in one SQL statement.


</details>
