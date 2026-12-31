---
title: "09 · Middleware, сигналы, кэш: продвинутая теория"
lang: ru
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

# 09 · Middleware, сигналы, кэш: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Сигналы и их пределы

**Сигнал** (signal) — оповещение: отправитель не знает, кто слушает. Модели посылают `pre_save`, `post_save`, `pre_delete`, `post_delete`, `m2m_changed`. Сбросим меню по сигналу:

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

Разбор:

- Внутри транзакции сигнал уже пришёл, но сброс отложен до фиксации (`on_commit`). Без этого другой запрос успел бы прочитать старые данные и снова положить их в кэш.
- `update()` и `bulk_create()` работают одним SQL и сигналов **не посылают**: меню останется старым.
- Удаление через QuerySet сигналы посылает: Django загружает объекты.

Поэтому надёжнее явная функция `change_price()`, которая меняет данные и сбрасывает кэш, плюс короткий срок жизни как страховка. Сигналы оставляют для чужих моделей, например `User`. Подключают их в `AppConfig.ready()`; `dispatch_uid` защищает от двойной подписки.

## Кэш страниц и условные ответы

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

- `cache_page` хранит ответ целиком. `Vary` добавляет заголовок к ключу: цены в рублях и юанях лежат отдельно.
- `condition` не хранит страницу, а сравнивает её версию: `304` без тела экономит сеть, но представление должно уметь быстро вычислить версию.
- Страница с именем пользователя под общим кэшем покажется чужим: ставьте `@never_cache` или `cache_control(private=True)`.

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

`add` записывает, только если ключа нет: так строят простую блокировку. Префикс отделяет проект от соседей. Нужен пакет `redis`.

## Связанные материалы

- [Представления, URL, шаблоны](../02-views-urls-templates/overview.ru.md)
- [Кэширование в Redis](../../../redis/modules/05-caching/overview.ru.md)
- [Кэширование в проектировании систем](../../../system-design/modules/03-caching/overview.ru.md)
- [Ошибки и middleware в FastAPI](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)

## Источники

- [Django: signals](https://docs.djangoproject.com/en/6.1/topics/signals/)
- [Django: conditional view processing](https://docs.djangoproject.com/en/6.1/topics/conditional-view-processing/)
- [Django: Redis cache](https://docs.djangoproject.com/en/6.1/topics/cache/#redis)
