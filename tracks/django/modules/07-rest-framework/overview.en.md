---
title: "07 · Django REST framework"
lang: en
track: django
kind: module
doc: overview
slug: 07-rest-framework
part: 2
levels: [1, 2, 3, 4]
tags: [django, django-rest-framework, rest-api, serialization, pagination]
versions: "Django 6.1, Django REST framework 3.18; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Django REST framework

🌐 [Русский](overview.ru.md) · **English**

> Django REST framework (DRF) turns Django models into an HTTP API: a serializer validates and converts data, a viewset gathers operations, a router hands out addresses.

## In short

The module builds an API of a tea catalogue: reading and writing, validation, permissions, nested objects, filters and pages.

## Key ideas

- A serializer works both ways: object → JSON and JSON → validated data.
- `ModelViewSet` gives six operations, while only the listed fields are visible outside.
- Permissions for an action and for an object are checked separately.
- Nested data needs `prefetch_related`.
- A list without pages one day returns the whole table.

## Minimal example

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

## When to use it and when not

| Situation | Choice |
|---|---|
| a Django project, a JSON API is needed | DRF |
| one or two endpoints | `JsonResponse` |
| a new API-only service, types and OpenAPI | FastAPI |
| clients choose the fields themselves | GraphQL |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a serializer, a viewset, routes, validation |
| [2. Advanced](advanced.en.md) | object permissions, nested data, filters and pages, N+1 |
| [3. Expert](expert.en.md) | how a request goes, versions and limits, a reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 07-rest-framework level 5` |
| 6. Tests | not created yet — `/learn django 07-rest-framework level 6` |

## Related materials

- [Authentication and permissions](../06-auth-and-permissions/overview.en.md)
- [Querysets](../04-querysets/overview.en.md)
- [Pydantic models](../../../fastapi/modules/03-pydantic-models/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
