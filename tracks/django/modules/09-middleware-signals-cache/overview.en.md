---
title: "09 · Middleware, signals, cache"
lang: en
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

# 09 · Middleware, signals, cache

🌐 [Русский](overview.ru.md) · **English**

> Middleware wraps every request, signals report events of models, and a cache keeps a ready result. All three act invisibly for a view, so they demand discipline.

## In short

The module shows your own middleware, caching a menu with dropping, the limits of signals, a cache of whole pages and conditional responses.

## Key ideas

- Middleware is nested wrappers: the first in the list sees the request first and the response last.
- Middleware may answer by itself, and the view is never reached.
- A cache needs a lifetime and a dropping event.
- Signals do not come for `update()` and `bulk_create()`.
- An in-memory cache is separate in every process; a shared one lives in Redis.

## Minimal example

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

## When to use it and when not

| Task | Means |
|---|---|
| needed for every request | middleware |
| needed for a few pages | a decorator |
| a reaction to an event of someone else's application | a signal |
| a reaction inside your own code | an ordinary function call |
| an expensive computation tolerant of a delay | a cache |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | your own middleware, the order, caching a value and dropping it |
| [2. Advanced](advanced.en.md) | signals and their limits, `on_commit`, page cache, ETag |
| [3. Expert](expert.en.md) | middleware hooks, a cache stampede, a reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 09-middleware-signals-cache level 5` |
| 6. Tests | not created yet — `/learn django 09-middleware-signals-cache level 6` |

## Related materials

- [Views, URLs, templates](../02-views-urls-templates/overview.en.md)
- [Caching in Redis](../../../redis/modules/05-caching/overview.en.md)
- [Caching in system design](../../../system-design/modules/03-caching/overview.en.md)
- [Errors and middleware in FastAPI](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)
