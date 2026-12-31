---
title: "09 · Middleware, signals, cache: advanced"
lang: en
track: django
kind: module
doc: advanced
slug: 09-middleware-signals-cache
part: 2
tags: [django, middleware, signals, caching, cache-invalidation]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Middleware, signals, cache: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Signals and their limits

A **signal** is a notification: the sender does not know who listens. Models send `pre_save`, `post_save`, `pre_delete`, `post_delete`, `m2m_changed`. Let us drop the menu by a signal:

```python
import project  # noqa: F401

from django.core.cache import cache
from django.db import transaction
from django.db.models.signals import post_delete, post_save
from django.dispatch import receiver

from shop.models import Tea


@receiver([post_save, post_delete], sender=Tea, dispatch_uid="drop_menu")
def drop_menu(sender, instance, **kwargs):
    transaction.on_commit(lambda: print("menu dropped because of", instance.name) or cache.delete("menu"))


with transaction.atomic():
    sencha = Tea.objects.create(name="Sencha", price=450)
    print("still inside the transaction")

print("save:")
sencha.price = 470
sencha.save()
print("update:", Tea.objects.filter(pk=sencha.pk).update(price=480))
print("bulk_create:", len(Tea.objects.bulk_create([Tea(name="Assam", price=390)])))
print("delete of a queryset:")
Tea.objects.filter(name="Sencha").delete()
```

Walkthrough:

- Inside the transaction the signal already came, but dropping is postponed until the commit (`on_commit`). Without this another request could read the old data and put it into the cache again.
- `update()` and `bulk_create()` work with one SQL statement and send **no** signals: the menu stays old.
- Deleting through a QuerySet does send signals: Django loads the objects.

So an explicit function `change_price()`, which changes the data and drops the cache, is more reliable, plus a short lifetime as insurance. Signals are left for someone else's models, for example `User`. They are connected in `AppConfig.ready()`; `dispatch_uid` protects from a double subscription.

## Page cache and conditional responses

```python
import project  # noqa: F401

from django.core.cache import cache
from django.http import HttpResponse
from django.test import RequestFactory
from django.views.decorators.cache import cache_page
from django.views.decorators.http import condition
from django.views.decorators.vary import vary_on_headers

calls = []


@cache_page(60)
@vary_on_headers("X-Currency")
def price_list(request):
    calls.append(request.headers.get("X-Currency"))
    return HttpResponse(f"prices, {calls[-1]}")


factory = RequestFactory()
for currency in ("RUB", "RUB", "CNY"):
    response = price_list(factory.get("/prices/", headers={"x-currency": currency}))
    print(currency, "→", response.content.decode(), "|", response["Cache-Control"])
print("the view ran for", calls)

version = {"menu": "v1"}


@condition(etag_func=lambda request: f'"{version["menu"]}"')
def big_menu(request):
    return HttpResponse("a long menu " * 1000)


first = big_menu(factory.get("/menu/"))
again = big_menu(factory.get("/menu/", headers={"if-none-match": first["ETag"]}))
version["menu"] = "v2"
changed = big_menu(factory.get("/menu/", headers={"if-none-match": first["ETag"]}))
for response in (first, again, changed):
    print(response.status_code, len(response.content), "bytes")
```

- `cache_page` keeps the whole response. `Vary` adds a header to the key: prices in roubles and yuan lie separately.
- `condition` does not keep the page but compares its version: a `304` without a body saves the network, but the view must be able to compute the version quickly.
- A page with a user's name under a shared cache is shown to others: put `@never_cache` or `cache_control(private=True)`.

## Redis

```python
from django.conf import settings

settings.configure(
    CACHES={
        "default": {
            "BACKEND": "django.core.cache.backends.redis.RedisCache",
            "LOCATION": "redis://127.0.0.1:6379",
            "KEY_PREFIX": "tea-stall",
        }
    }
)

from django.core.cache import cache

cache.clear()
cache.set("menu", [{"name": "Sencha", "price": 450}], timeout=60)
print(cache.get("menu"), cache.get("absent", "default"))

print("lock taken:", cache.add("rebuild", 1, timeout=10), cache.add("rebuild", 1, timeout=10))
cache.set("views", 0)
cache.incr("views")
print("views:", cache.incr("views", 10))
print("real key:", cache.make_key("menu"))
```

`add` writes only if there is no key: this is how a simple lock is built. A prefix separates the project from its neighbours. The package `redis` is needed.

## Related materials

- [Views, URLs, templates](../02-views-urls-templates/overview.en.md)
- [Caching in Redis](../../../redis/modules/05-caching/overview.en.md)
- [Caching in system design](../../../system-design/modules/03-caching/overview.en.md)
- [Errors and middleware in FastAPI](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)

## Sources

- [Django: signals](https://docs.djangoproject.com/en/6.1/topics/signals/)
- [Django: conditional view processing](https://docs.djangoproject.com/en/6.1/topics/conditional-view-processing/)
- [Django: Redis cache](https://docs.djangoproject.com/en/6.1/topics/cache/#redis)
