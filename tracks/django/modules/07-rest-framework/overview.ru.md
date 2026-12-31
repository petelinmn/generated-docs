---
title: "07 · Django REST framework"
lang: ru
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

🌐 **Русский** · [English](overview.en.md)

> Django REST framework (DRF) превращает модели Django в HTTP API: сериализатор проверяет и преобразует данные, viewset собирает операции, маршрутизатор раздаёт адреса.

## Коротко

Модуль строит API каталога чая: чтение и запись, проверка данных, права, вложенные объекты, фильтры и страницы.

## Ключевые идеи

- Сериализатор работает в обе стороны: объект → JSON и JSON → проверенные данные.
- `ModelViewSet` даёт шесть операций, а наружу видны только перечисленные поля.
- Права на действие и права на объект проверяются отдельно.
- Вложенные данные требуют `prefetch_related`.
- Список без страниц однажды вернёт всю таблицу.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| проект на Django, нужен JSON API | DRF |
| одна-две конечные точки | `JsonResponse` |
| новый сервис только с API, типы и OpenAPI | FastAPI |
| клиенты сами выбирают поля | GraphQL |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сериализатор, viewset, маршруты, проверка данных |
| [2. Продвинутая теория](advanced.ru.md) | права на объект, вложенные данные, фильтры и страницы, N+1 |
| [3. Экспертная теория](expert.ru.md) | устройство запроса, версии и лимиты, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 07-rest-framework level 5` |
| 6. Тесты | пока не создан — `/learn django 07-rest-framework level 6` |

## Связанные материалы

- [Аутентификация и права](../06-auth-and-permissions/overview.ru.md)
- [Запросы](../04-querysets/overview.ru.md)
- [Модели Pydantic](../../../fastapi/modules/03-pydantic-models/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
