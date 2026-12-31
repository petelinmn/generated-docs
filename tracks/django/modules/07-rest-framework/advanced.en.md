---
title: "07 · Django REST framework: advanced"
lang: en
track: django
kind: module
doc: advanced
slug: 07-rest-framework
part: 2
tags: [django, django-rest-framework, rest-api, serialization, pagination]
versions: "Django 6.1, Django REST framework 3.18; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Django REST framework: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Object permissions

`has_permission` answers "is it allowed at all", `has_object_permission` "is this object allowed":

```python
import logging

import project  # noqa: F401

from django.contrib.auth.models import User
from rest_framework.test import APIClient

from shop.models import Tea

logging.disable(logging.WARNING)
anna, boris = User.objects.create_user("anna"), User.objects.create_user("boris")
Tea.objects.create(name="Sencha", price=450, created_by=anna)

client = APIClient()
for user in (boris, anna):
    client.force_authenticate(user)
    print(user, client.get("/api/teas/1/").status_code, client.delete("/api/teas/1/").status_code)
```

- Boris reads someone else's tea but cannot delete it: `403`. Anna deletes her own: `204`.
- The object check runs in `get_object()`. There is none in a **list**: foreign objects are hidden through `get_queryset`. Then the direct address answers `404` too, and nobody can learn that the object exists.

## Nested data

```python
import project  # noqa: F401

from django.db import connection
from django.db.models import Avg
from django.test.utils import CaptureQueriesContext
from rest_framework import serializers

from shop.models import Review, Tea

for number in range(1, 4):
    tea = Tea.objects.create(name=f"tea {number}", price=100 * number)
    Review.objects.bulk_create([Review(tea=tea, stars=5), Review(tea=tea, stars=3)])


class ReviewSerializer(serializers.ModelSerializer):
    class Meta:
        model = Review
        fields = ["stars"]


class TeaWithReviews(serializers.ModelSerializer):
    reviews = ReviewSerializer(many=True, read_only=True)
    rating = serializers.FloatField(read_only=True)

    class Meta:
        model = Tea
        fields = ["name", "rating", "reviews"]


plain = Tea.objects.annotate(rating=Avg("reviews__stars"))
for queryset in (plain, plain.prefetch_related("reviews")):
    with CaptureQueriesContext(connection, ) as queries:
        data = TeaWithReviews(queryset, many=True).data
    print(len(queries), "queries,", len(data), "teas")
print(data[0])
```

Without `prefetch_related` the serializer asks for the reviews of every tea: this is [N+1](../04-querysets/advanced.en.md). The database computes the average through `annotate`, not Python.

A nested serializer can only read by default. For writing, `create` is overridden and everything is done in `transaction.atomic()`. Often two serializers are handier: a short one for writing, a detailed one for reading; `get_serializer_class` chooses.

## Filters and pages

```python
import project  # noqa: F401

from rest_framework.test import APIClient

from api import TeaViewSet
from shop.models import Tea

Tea.objects.bulk_create([Tea(name=f"tea {n}", price=n * 100) for n in range(1, 6)])


def cheap_first(self):
    teas = Tea.objects.all()
    limit = self.request.query_params.get("max_price")
    if limit and limit.isdigit():
        teas = teas.filter(price__lte=int(limit))
    return teas


TeaViewSet.get_queryset = cheap_first  # in a project this is a method of the class
client = APIClient()
page = client.get("/api/teas/?max_price=300&page=1").json()
print(page["count"], page["next"], [tea["name"] for tea in page["results"]])
print(client.get("/api/teas/?page=9").json())
```

For many filters there is the `django-filter` package, and `SearchFilter` and `OrderingFilter` with an explicit list of fields give search and sorting. For large tables `CursorPagination` is taken instead of a page number: it does not read the skipped rows.

## Login

| Way | For whom |
|---|---|
| `SessionAuthentication` | pages of the same site; requires a CSRF token |
| `TokenAuthentication` | simple clients; the key is stored in the database |
| JWT (`djangorestframework-simplejwt`) | short tokens with a refresh |

## Related materials

- [Authentication and permissions](../06-auth-and-permissions/overview.en.md)
- [Querysets](../04-querysets/overview.en.md)
- [Pydantic models](../../../fastapi/modules/03-pydantic-models/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [DRF: object-level permissions](https://www.django-rest-framework.org/api-guide/permissions/#object-level-permissions)
- [DRF: pagination](https://www.django-rest-framework.org/api-guide/pagination/)
- [DRF: writable nested serializers](https://www.django-rest-framework.org/api-guide/relations/#writable-nested-serializers)
