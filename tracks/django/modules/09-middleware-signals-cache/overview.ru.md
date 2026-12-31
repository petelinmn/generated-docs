---
title: "09 · Middleware, сигналы, кэш"
lang: ru
track: django
kind: module
doc: overview
slug: 09-middleware-signals-cache
part: 2
levels: [1, 2, 3, 4]
tags: [django, middleware, signals, caching, cache-invalidation]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Middleware, сигналы, кэш

🌐 **Русский** · [English](overview.en.md)

> Middleware оборачивает каждый запрос, сигналы сообщают о событиях моделей, а кэш хранит готовый результат. Все три действуют незаметно для представления, поэтому требуют дисциплины.

## Коротко

Модуль показывает свою middleware, кэширование меню со сбросом, пределы сигналов, кэш целых страниц и условные ответы.

## Ключевые идеи

- Middleware — вложенные обёртки: первая в списке видит запрос первой, а ответ последней.
- Middleware может ответить сама, и до представления дело не дойдёт.
- Кэшу нужны срок жизни и событие сброса.
- Сигналы не приходят при `update()` и `bulk_create()`.
- Кэш в памяти свой у каждого процесса; общий — в Redis.

## Минимальный пример

```python
import itertools

from django.core.cache import cache
from django.http import HttpResponse, JsonResponse
from django.urls import path

from shop.models import Tea

numbers = itertools.count(1)


def request_id(get_response):
    # runs once, at the start of the application
    def middleware(request):
        request.id = next(numbers)
        print(f"  [{request.id}] in  {request.path}")
        response = get_response(request)
        response["X-Request-Id"] = str(request.id)
        print(f"  [{request.id}] out {response.status_code}")
        return response

    return middleware


def maintenance(get_response):
    def middleware(request):
        if cache.get("maintenance"):
            return HttpResponse("closed for a break", status=503)
        return get_response(request)

    return middleware


def load_menu():
    print("  ... reading the database")
    return list(Tea.objects.order_by("id").values("name", "price"))


def menu(request):
    return JsonResponse({"menu": cache.get_or_set("menu", load_menu, timeout=300)})


urlpatterns = [path("menu/", menu)]
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| нужно для каждого запроса | middleware |
| нужно для нескольких страниц | декоратор |
| реакция на событие чужого приложения | сигнал |
| реакция внутри своего кода | обычный вызов функции |
| дорогой расчёт, терпимый к задержке | кэш |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | своя middleware, порядок, кэш значения и его сброс |
| [2. Продвинутая теория](advanced.ru.md) | сигналы и их пределы, `on_commit`, кэш страниц, ETag |
| [3. Экспертная теория](expert.ru.md) | хуки middleware, лавина запросов, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 09-middleware-signals-cache level 5` |
| 6. Тесты | пока не создан — `/learn django 09-middleware-signals-cache level 6` |

## Связанные материалы

- [Представления, URL, шаблоны](../02-views-urls-templates/overview.ru.md)
- [Кэширование в Redis](../../../redis/modules/05-caching/overview.ru.md)
- [Кэширование в проектировании систем](../../../system-design/modules/03-caching/overview.ru.md)
- [Ошибки и middleware в FastAPI](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)
