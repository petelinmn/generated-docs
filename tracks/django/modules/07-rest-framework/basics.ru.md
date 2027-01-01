---
title: "07 · Django REST framework: базовая теория"
lang: ru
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

# 07 · Django REST framework: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модели](../03-models-and-migrations/basics.ru.md), [запросы](../04-querysets/basics.ru.md), [права](../06-auth-and-permissions/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

До сих пор «Лавка чая» отдавала HTML. Мобильному приложению нужны данные, а не страницы. К концу модуля читатель умеет:

- отдавать и принимать JSON;
- проверять входные данные и возвращать понятные ошибки;
- разрешать изменения только своим.

## Модель: таможня

На границе груз проверяют и перекладывают. На выезд — достают со склада и упаковывают в стандартные ящики, внутренние пометки наружу не идут. На въезд — вскрывают, проверяют по списку и только проверенное пускают на склад. **Сериализатор** (serializer) — такая таможня между объектами Python и JSON.

```mermaid
flowchart LR
  C[client] -->|JSON| R[router]
  R --> V["viewset: permissions, action"]
  V --> S["serializer: validate"]
  S --> M[(models)]
  M --> S2["serializer: represent"]
  S2 -->|JSON| C
```

## Подготовка

```bash
python -m pip install django djangorestframework
```

Приложение `shop` и настройки в одном файле, чтобы опыты запускались без проекта. Модели `shop/models.py` (рядом пустой `shop/__init__.py`):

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

Настройки `project.py`:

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

## Описание API

Файл `api.py`:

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

- `fields` — список того, что видно снаружи. `created_by` в нём нет: клиент не увидит и не подставит автора.
- `validate_price` — своё правило для одного поля; остальное DRF выводит из модели: `max_length`, `unique`, неотрицательность.
- **Viewset** — класс, объединяющий операции над одним ресурсом: список, создание, чтение, замена, частичная замена, удаление.
- **Маршрутизатор** (router) создаёт адреса `/api/teas/` и `/api/teas/<id>/`.
- `perform_create` дописывает автора из запроса.

## Проверка

Файл `first.py`:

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

Разбор:

- Без входа изменять нельзя. `IsAuthenticatedOrReadOnly` разрешает всем только чтение.
- `201` и созданный объект. Неверные данные дают `400` и ошибки по полям сразу все: и цена, и повтор имени.
- `PATCH` меняет указанное, `PUT` требует все обязательные поля: последняя строка показывает ошибку про `name`.
- Список обёрнут в страницу: общее число, ссылки и `results`.

## Когда использовать

| Критерий | DRF | `JsonResponse` | [FastAPI](../../../fastapi/overview.ru.md) |
|---|---|---|---|
| модели и админка Django | да | да | отдельно |
| проверка данных | сериализатор | вручную | Pydantic |
| OpenAPI | `drf-spectacular` | нет | встроен |
| асинхронность | ограниченно | да | да |

## Попробуйте сами

<details>
<summary>Добавьте `created_by` в `fields`. Чем это опасно?</summary>


Клиент сможет назвать автором другого. Такое поле объявляют `read_only_fields`.


</details>

<details>
<summary>Замените `ModelViewSet` на `ReadOnlyModelViewSet`. Что ответит `POST`?</summary>


`405 Method Not Allowed`: операций записи больше нет.


</details>

## Ошибки новичка

- ❌ `fields = "__all__"` → ✅ явный список: новое поле модели не утечёт наружу.
- ❌ Проверка в представлении → ✅ в сериализаторе.
- ❌ Автор из тела запроса → ✅ из `request.user`.

## Итоги

- Сериализатор — граница между JSON и моделями.
- Viewset и маршрутизатор убирают повторы.
- Права и видимые поля задаются явно.

**Дальше:** как проверять представления и API автоматически — [модуль 08](../08-testing/overview.ru.md).

## Связанные материалы

- [Аутентификация и права](../06-auth-and-permissions/overview.ru.md)
- [Запросы](../04-querysets/overview.ru.md)
- [Модели Pydantic](../../../fastapi/modules/03-pydantic-models/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [DRF: serializers](https://www.django-rest-framework.org/api-guide/serializers/)
- [DRF: viewsets](https://www.django-rest-framework.org/api-guide/viewsets/)
- [DRF: permissions](https://www.django-rest-framework.org/api-guide/permissions/)
