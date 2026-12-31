---
title: "07 · Django REST framework: продвинутая теория"
lang: ru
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

# 07 · Django REST framework: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Права на объект

`has_permission` отвечает «можно ли вообще», `has_object_permission` — «можно ли этот объект»:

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

- Борис читает чужой чай, но удалить не может: `403`. Анна удаляет свой: `204`.
- Проверка объекта выполняется в `get_object()`. В **списке** её нет: чужие объекты скрывают через `get_queryset`. Тогда и по прямому адресу ответ — `404`, и нельзя узнать, что объект существует.

## Вложенные данные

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

Без `prefetch_related` сериализатор спрашивает отзывы для каждого чая: это [N+1](../04-querysets/advanced.ru.md). Среднее считает база через `annotate`, а не Python.

Вложенный сериализатор по умолчанию умеет только читать. Для записи переопределяют `create` и делают всё в `transaction.atomic()`. Часто удобнее два сериализатора: короткий для записи, подробный для чтения; выбирает `get_serializer_class`.

## Фильтры и страницы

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

Для многих фильтров есть пакет `django-filter`, поиск и сортировку дают `SearchFilter` и `OrderingFilter` с явным списком полей. Для больших таблиц вместо номера страницы берут `CursorPagination`: она не читает пропущенные строки.

## Вход

| Способ | Для кого |
|---|---|
| `SessionAuthentication` | страницы того же сайта; требует CSRF-токена |
| `TokenAuthentication` | простые клиенты; ключ хранится в базе |
| JWT (`djangorestframework-simplejwt`) | короткие токены с обновлением |

## Связанные материалы

- [Аутентификация и права](../06-auth-and-permissions/overview.ru.md)
- [Запросы](../04-querysets/overview.ru.md)
- [Модели Pydantic](../../../fastapi/modules/03-pydantic-models/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [DRF: object-level permissions](https://www.django-rest-framework.org/api-guide/permissions/#object-level-permissions)
- [DRF: pagination](https://www.django-rest-framework.org/api-guide/pagination/)
- [DRF: writable nested serializers](https://www.django-rest-framework.org/api-guide/relations/#writable-nested-serializers)
