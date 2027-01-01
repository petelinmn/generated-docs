---
title: "09 · Middleware, signals, cache: basics"
lang: en
track: django
kind: module
doc: basics
slug: 09-middleware-signals-cache
part: 2
tags: [django, middleware, signals, caching, cache-invalidation]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Middleware, signals, cache: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [views](../02-views-urls-templates/basics.en.md), [queries](../04-querysets/basics.en.md) · **Time:** ~1 h

## What this module is about

The menu of the "Tea Stall" is read thousands of times a day and changed once a week, but every showing goes to the database. Also every request needs a number, and repairs need a polite answer. By the end of the module the reader can:

- write **middleware**, code around every request;
- keep a ready result in a **cache** and drop it in time.

## Model: a checkpoint and a menu board

**Middleware** is posts at a checkpoint. A person coming in passes them in order, and going out in reverse. Any post may turn a visitor back by itself. A **cache** is a menu board at the entrance: there is no need to ask the kitchen every time, but when prices change the board must be rewritten.

```mermaid
flowchart LR
  C[client] --> A[request_id]
  A --> B[maintenance]
  B --> V[view]
  V --> K{cache?}
  K -->|hit| B2[response]
  K -->|miss| D[(database)]
  D --> B2
  B2 --> A2[request_id adds a header] --> C
```

## Setup

The folder `shop` with an empty `__init__.py` and the model `shop/models.py`:

```python
from django.db import models


class Tea(models.Model):
    name = models.CharField(max_length=50)
    price = models.PositiveIntegerField()
```

The settings, `project.py`:

```python
import django
from django.conf import settings

settings.configure(
    SECRET_KEY="only-for-experiments",
    ROOT_URLCONF="web",
    ALLOWED_HOSTS=["testserver"],
    INSTALLED_APPS=["shop"],
    MIDDLEWARE=["web.request_id", "web.maintenance"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
    CACHES={"default": {"BACKEND": "django.core.cache.backends.locmem.LocMemCache"}},
)
django.setup()

from django.core.management import call_command

call_command("migrate", run_syncdb=True, verbosity=0)
```

`MIDDLEWARE` is a list of paths to functions, the order matters. `LocMemCache` keeps values in the memory of the process: handy for experiments.

## Middleware and a cache

The file `web.py`:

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

The file `first.py`:

```python
import project  # noqa: F401

from django.core.cache import cache
from django.test import Client

from shop.models import Tea

Tea.objects.create(name="Sencha", price=450)
client = Client()

print("first:", client.get("/menu/").json())
print("second:", client.get("/menu/").json())

Tea.objects.update(price=470)
print("stale:", client.get("/menu/").json())
cache.delete("menu")
print("fresh:", client.get("/menu/").json())

cache.set("maintenance", True)
response = client.get("/menu/")
print(response.status_code, response["X-Request-Id"], response.content.decode())
```

Walkthrough:

- The function `request_id` receives the next link, `get_response`, and returns a wrapper. The code before the call works with the request, after it with the response.
- The first request read the database, the second took the ready result: `get_or_set` calls the function only on a miss.
- After `update` the menu is **stale**: the cache does not know about changes in the database. `cache.delete` fixed it.
- During repairs `maintenance` answered by itself. The view was not called, but the header with the number is there: `request_id` stands earlier and sees any response.

## When to use

| Criterion | In-memory cache | Redis | Database |
|---|---|---|---|
| shared between processes | no | yes | yes |
| speed | the highest | a network call | a query |
| survives a restart | no | yes | yes |

Not suitable: the stock when buying. A decision about money is made from the database.

## Try it yourself

<details>
<summary>Swap the middleware. What changes in the last line?</summary>


There will be no `X-Request-Id` header: `maintenance` answers before `request_id` is reached, and reading the header gives a `KeyError`.


</details>

<details>
<summary>Remove `timeout` from `get_or_set`. What happens?</summary>


The default lifetime is used, 300 seconds. Forever is `timeout=None`.


</details>

## Beginner mistakes

- ❌ Caching personal data under a shared key → ✅ the user's number in the key.
- ❌ Storing a lazy QuerySet and expecting a gain → ✅ `list(...)`.
- ❌ A database query in middleware for the sake of one page → ✅ a decorator of that page.

## Summary

- Middleware is wrappers, the order in the list defines the nesting.
- `get_or_set` computes a value only on a miss.
- A cache without dropping shows old data until the end of its lifetime.

**Next:** which middleware protects a site: [module 10](../10-security/overview.en.md).

## Related materials

- [Views, URLs, templates](../02-views-urls-templates/overview.en.md)
- [Caching in Redis](../../../redis/modules/05-caching/overview.en.md)
- [Caching in system design](../../../system-design/modules/03-caching/overview.en.md)
- [Errors and middleware in FastAPI](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)

## Sources

- [Django: middleware](https://docs.djangoproject.com/en/6.1/topics/http/middleware/)
- [Django: cache framework](https://docs.djangoproject.com/en/6.1/topics/cache/)
