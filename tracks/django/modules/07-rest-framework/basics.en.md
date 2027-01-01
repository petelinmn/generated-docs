---
title: "07 · Django REST framework: basics"
lang: en
track: django
kind: module
doc: basics
slug: 07-rest-framework
part: 2
tags: [django, django-rest-framework, rest-api, serialization, pagination]
versions: "Django 6.1, Django REST framework 3.18; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Django REST framework: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [models](../03-models-and-migrations/basics.en.md), [queries](../04-querysets/basics.en.md), [permissions](../06-auth-and-permissions/basics.en.md) · **Time:** ~1.5 h

## What this module is about

So far the "Tea Stall" gave HTML. A mobile app needs data and not pages. By the end of the module the reader can:

- give and accept JSON;
- validate input and return clear errors;
- allow changes only to the owner.

## Model: the customs

At a border cargo is checked and repacked. On the way out it is taken from the warehouse and packed into standard boxes, internal notes do not leave. On the way in it is opened, checked against a list, and only the checked part enters the warehouse. A **serializer** is such a customs office between Python objects and JSON.

```mermaid
flowchart LR
  C[client] -->|JSON| R[router]
  R --> V["viewset: permissions, action"]
  V --> S["serializer: validate"]
  S --> M[(models)]
  M --> S2["serializer: represent"]
  S2 -->|JSON| C
```

## Setup

```bash
python -m pip install django djangorestframework
```

The `shop` application and the settings are in one file so that experiments run without a project. The models, `shop/models.py` (with an empty `shop/__init__.py` next to it):

```python
from django.conf import settings
from django.db import models


class Tea(models.Model):
    name = models.CharField(max_length=50, unique=True)
    price = models.PositiveIntegerField()
    created_by = models.ForeignKey(settings.AUTH_USER_MODEL, null=True, on_delete=models.SET_NULL)

    class Meta:
        ordering = ["id"]


class Review(models.Model):
    tea = models.ForeignKey(Tea, related_name="reviews", on_delete=models.CASCADE)
    stars = models.PositiveSmallIntegerField()
```

The settings, `project.py`:

```python
import django
from django.conf import settings

settings.configure(
    SECRET_KEY="only-for-experiments-0123456789abcdef",
    ROOT_URLCONF="api",
    ALLOWED_HOSTS=["testserver"],
    INSTALLED_APPS=["django.contrib.auth", "django.contrib.contenttypes", "rest_framework", "shop"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
    REST_FRAMEWORK={
        "DEFAULT_PERMISSION_CLASSES": ["rest_framework.permissions.IsAuthenticatedOrReadOnly"],
        "DEFAULT_RENDERER_CLASSES": ["rest_framework.renderers.JSONRenderer"],
        "DEFAULT_PAGINATION_CLASS": "rest_framework.pagination.PageNumberPagination",
        "PAGE_SIZE": 2,
    },
)
django.setup()

from django.core.management import call_command

call_command("migrate", run_syncdb=True, verbosity=0)
```

## Describing the API

The file `api.py`:

```python
from django.urls import include, path
from rest_framework import permissions, routers, serializers, viewsets

from shop.models import Tea


class TeaSerializer(serializers.ModelSerializer):
    class Meta:
        model = Tea
        fields = ["id", "name", "price"]

    def validate_price(self, value):
        if value > 100_000:
            raise serializers.ValidationError("Too expensive for our stall.")
        return value


class IsAuthorOrReadOnly(permissions.BasePermission):
    def has_object_permission(self, request, view, obj):
        return request.method in permissions.SAFE_METHODS or obj.created_by == request.user


class TeaViewSet(viewsets.ModelViewSet):
    queryset = Tea.objects.all()
    serializer_class = TeaSerializer
    permission_classes = [permissions.IsAuthenticatedOrReadOnly, IsAuthorOrReadOnly]

    def perform_create(self, serializer):
        serializer.save(created_by=self.request.user)


router = routers.DefaultRouter()
router.register("teas", TeaViewSet)
urlpatterns = [path("api/", include(router.urls))]
```

- `fields` is the list of what is visible outside. `created_by` is not in it: a client neither sees nor substitutes the author.
- `validate_price` is your own rule for one field; DRF derives the rest from the model: `max_length`, `unique`, non-negativity.
- A **viewset** is a class joining the operations on one resource: list, create, read, replace, partially replace, delete.
- A **router** creates the addresses `/api/teas/` and `/api/teas/<id>/`.
- `perform_create` adds the author from the request.

## Checking

The file `first.py`:

```python
import logging

import project  # noqa: F401

from django.contrib.auth.models import User
from rest_framework.test import APIClient

logging.disable(logging.WARNING)
client = APIClient()
print("anonymous create:", client.post("/api/teas/", {"name": "Sencha", "price": 450}, format="json").status_code)

client.force_authenticate(User.objects.create_user("anna"))
response = client.post("/api/teas/", {"name": "Sencha", "price": 450}, format="json")
print(response.status_code, response.json())
response = client.post("/api/teas/", {"name": "Sencha", "price": -5}, format="json")
print(response.status_code, response.json())

print(client.patch("/api/teas/1/", {"price": 470}, format="json").json())
print(client.get("/api/teas/").json())
print(client.get("/api/teas/99/").status_code, client.put("/api/teas/1/", {"price": 1}, format="json").json())
```

Walkthrough:

- Changing without a login is not allowed. `IsAuthenticatedOrReadOnly` allows everyone only reading.
- `201` and the created object. Wrong data gives `400` and the errors of all fields at once: both the price and the repeated name.
- `PATCH` changes what is given, `PUT` demands all required fields: the last line shows an error about `name`.
- The list is wrapped into a page: the total number, links and `results`.

## When to use

| Criterion | DRF | `JsonResponse` | [FastAPI](../../../fastapi/overview.en.md) |
|---|---|---|---|
| Django models and admin | yes | yes | separately |
| validation | a serializer | by hand | Pydantic |
| OpenAPI | `drf-spectacular` | no | built in |
| asynchrony | limited | yes | yes |

## Try it yourself

<details>
<summary>Add `created_by` to `fields`. What is dangerous about it?</summary>


A client can name someone else as the author. Such a field is declared in `read_only_fields`.


</details>

<details>
<summary>Replace `ModelViewSet` with `ReadOnlyModelViewSet`. What does `POST` answer?</summary>


`405 Method Not Allowed`: there are no write operations any more.


</details>

## Beginner mistakes

- ❌ `fields = "__all__"` → ✅ an explicit list: a new model field does not leak out.
- ❌ Validation in a view → ✅ in the serializer.
- ❌ The author from the request body → ✅ from `request.user`.

## Summary

- A serializer is the border between JSON and models.
- A viewset and a router remove repetition.
- Permissions and visible fields are given explicitly.

**Next:** how to check views and an API automatically: [module 08](../08-testing/overview.en.md).

## Related materials

- [Authentication and permissions](../06-auth-and-permissions/overview.en.md)
- [Querysets](../04-querysets/overview.en.md)
- [Pydantic models](../../../fastapi/modules/03-pydantic-models/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [DRF: serializers](https://www.django-rest-framework.org/api-guide/serializers/)
- [DRF: viewsets](https://www.django-rest-framework.org/api-guide/viewsets/)
- [DRF: permissions](https://www.django-rest-framework.org/api-guide/permissions/)
