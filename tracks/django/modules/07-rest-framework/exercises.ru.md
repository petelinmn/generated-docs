---
title: "Упражнения: 07 · Django REST framework"
lang: ru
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

# Упражнения: 07 · Django REST framework

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Своё действие

**Задача:** добавьте `GET /api/teas/cheapest/`, возвращающий самый дешёвый чай.

<details>
<summary>Подсказка</summary>


Декоратор `@action(detail=False)`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Правило между полями

**Задача:** в модель добавили `old_price`. Она должна быть больше `price`. Проверьте с учётом `PATCH`.

<details>
<summary>Решение</summary>


```python
def validate(self, data):
    def value(name):
        return data.get(name, getattr(self.instance, name, None))

    old, new = value("old_price"), value("price")
    if old is not None and new is not None and old <= new:
        raise serializers.ValidationError({"old_price": "Must be greater than the price."})
    return data
```

При `PATCH` приходит только часть полей: недостающие берут из `self.instance`.


</details>

## 3. Тест на число запросов

**Задача:** не дайте вернуться N+1 в списке.

<details>
<summary>Решение</summary>


```python
def test_list_uses_constant_queries(self):
    make_teas(3)
    with self.assertNumQueries(3):  # count, page, reviews
        self.client.get("/api/teas/")
```

Проверка с тремя и тридцатью объектами должна давать одно число.


</details>
