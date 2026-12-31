---
title: "Exercises: 07 · Django REST framework"
lang: en
track: django
kind: module
doc: exercises
slug: 07-rest-framework
part: 2
tags: [django, django-rest-framework, rest-api, serialization, pagination]
versions: "Django 6.1, Django REST framework 3.18; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 07 · Django REST framework

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Your own action

**Task:** add `GET /api/teas/cheapest/` returning the cheapest tea.

<details>
<summary>Hint</summary>


The decorator `@action(detail=False)`.


</details>

<details>
<summary>Solution</summary>


```python
from rest_framework.decorators import action
from rest_framework.response import Response


@action(detail=False)
def cheapest(self, request):
    tea = self.get_queryset().order_by("price").first()
    if tea is None:
        return Response(status=404)
    return Response(self.get_serializer(tea).data)
```


</details>

## 2. A rule between fields

**Task:** `old_price` was added to the model. It must be greater than `price`. Check it taking `PATCH` into account.

<details>
<summary>Solution</summary>


```python
def validate(self, data):
    def value(name):
        return data.get(name, getattr(self.instance, name, None))

    old, new = value("old_price"), value("price")
    if old is not None and new is not None and old <= new:
        raise serializers.ValidationError({"old_price": "Must be greater than the price."})
    return data
```

With `PATCH` only a part of the fields comes: the missing ones are taken from `self.instance`.


</details>

## 3. A test for the number of queries

**Task:** do not let N+1 return to the list.

<details>
<summary>Solution</summary>


```python
def test_list_uses_constant_queries(self):
    make_teas(3)
    with self.assertNumQueries(3):  # count, page, reviews
        self.client.get("/api/teas/")
```

A check with three and with thirty objects must give one number.


</details>
