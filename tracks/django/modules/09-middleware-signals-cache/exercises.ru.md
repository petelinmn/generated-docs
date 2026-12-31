---
title: "Упражнения: 09 · Middleware, сигналы, кэш"
lang: ru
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

# Упражнения: 09 · Middleware, сигналы, кэш

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Медленные запросы

**Задача:** напишите middleware, предупреждающую в логе о запросах дольше 500 мс.

<details>
<summary>Подсказка</summary>


Для длительности берут `time.perf_counter()`.


</details>

<details>
<summary>Решение</summary>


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

Поставьте её первой, чтобы измерить и остальные звенья.


</details>

## 2. Сброс без сигнала

**Задача:** цены меняются через `update()`. Сделайте так, чтобы меню обновлялось сразу.

<details>
<summary>Решение</summary>


```python
def raise_prices(percent):
    with transaction.atomic():
        Tea.objects.update(price=F("price") * (100 + percent) / 100)
        transaction.on_commit(lambda: cache.delete("menu"))
```

Единственная точка изменения цен отвечает и за кэш.


</details>

## 3. Один пересчёт

**Задача:** не дайте ста запросам одновременно строить меню.

<details>
<summary>Решение</summary>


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

Пока один считает, остальные отдают прошлую версию. Срок у блокировки нужен на случай падения процесса.


</details>
