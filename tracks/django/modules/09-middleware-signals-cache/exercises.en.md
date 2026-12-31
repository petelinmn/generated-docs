---
title: "Exercises: 09 · Middleware, signals, cache"
lang: en
track: django
kind: module
doc: exercises
slug: 09-middleware-signals-cache
part: 2
tags: [django, middleware, signals, caching, cache-invalidation]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 09 · Middleware, signals, cache

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Slow requests

**Task:** write middleware warning in the log about requests longer than 500 ms.

<details>
<summary>Hint</summary>


`time.perf_counter()` is used for a duration.


</details>

<details>
<summary>Solution</summary>


```python
import logging
import time

log = logging.getLogger("slow")


def slow_requests(get_response):
    def middleware(request):
        started = time.perf_counter()
        response = get_response(request)
        elapsed = time.perf_counter() - started
        if elapsed > 0.5:
            log.warning("%s %s took %.0f ms", request.method, request.path, elapsed * 1000)
        return response

    return middleware
```

Put it first to measure the other links as well.


</details>

## 2. Dropping without a signal

**Task:** prices are changed through `update()`. Make the menu refresh at once.

<details>
<summary>Solution</summary>


```python
def raise_prices(percent):
    with transaction.atomic():
        Tea.objects.update(price=F("price") * (100 + percent) / 100)
        transaction.on_commit(lambda: cache.delete("menu"))
```

The only place that changes prices is responsible for the cache too.


</details>

## 3. One recomputation

**Task:** do not let a hundred requests build the menu at once.

<details>
<summary>Solution</summary>


```python
def get_menu():
    menu = cache.get("menu")
    if menu is not None:
        return menu
    if cache.add("menu:lock", 1, timeout=10):
        menu = load_menu()
        cache.set_many({"menu": menu}, timeout=300)
        cache.set("menu:old", menu, timeout=3600)
        cache.delete("menu:lock")
        return menu
    return cache.get("menu:old") or load_menu()
```

While one computes, the others give the previous version. The lock needs a lifetime in case the process dies.


</details>
