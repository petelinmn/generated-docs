---
title: "09 · Middleware, сигналы, кэш: базовая теория"
lang: ru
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

# 09 · Middleware, сигналы, кэш: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [представления](../02-views-urls-templates/basics.ru.md), [запросы](../04-querysets/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Меню «Лавки чая» читают тысячи раз в день, а меняют раз в неделю, но каждый показ идёт в базу. Ещё нужны номер у каждого запроса и вежливый ответ на время ремонта. К концу модуля читатель умеет:

- писать **middleware** — код вокруг каждого запроса;
- хранить готовый результат в **кэше** (cache) и вовремя его сбрасывать.

## Модель: проходная и доска с меню

**Middleware** — посты на проходной. Входящий проходит их по порядку, выходящий — в обратном. Любой пост может развернуть посетителя сам. **Кэш** — доска с меню у входа: не нужно каждый раз спрашивать кухню, но при смене цен доску надо переписать.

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

## Подготовка

Папка `shop` с пустым `__init__.py` и моделью `shop/models.py`:

```python
from django.db import models


class Tea(models.Model):
    name = models.CharField(max_length=50)
    price = models.PositiveIntegerField()
```

Настройки `project.py`:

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

`MIDDLEWARE` — список путей к функциям, порядок важен. `LocMemCache` хранит значения в памяти процесса: удобно для опытов.

## Middleware и кэш

Файл `web.py`:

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

Файл `first.py`:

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

Разбор:

- Функция `request_id` получает следующее звено `get_response` и возвращает обёртку. Код до вызова работает с запросом, после — с ответом.
- Первый запрос прочитал базу, второй взял готовое: `get_or_set` вызывает функцию только при промахе.
- После `update` меню **устарело**: кэш не знает об изменениях в базе. `cache.delete` исправил это.
- Во время ремонта `maintenance` ответила сама. Представление не вызывалось, но заголовок с номером есть: `request_id` стоит раньше и видит любой ответ.

## Когда использовать

| Критерий | Кэш в памяти | Redis | База |
|---|---|---|---|
| общий для процессов | нет | да | да |
| скорость | высшая | сетевой вызов | запрос |
| переживает перезапуск | нет | да | да |

Не подходит: остаток товара при покупке. Решение с деньгами принимают по базе.

## Попробуйте сами

<details>
<summary>Поменяйте middleware местами. Что изменится в последней строке?</summary>


Заголовка `X-Request-Id` не будет: `maintenance` ответит раньше, чем дойдёт до `request_id`, и чтение заголовка даст `KeyError`.


</details>

<details>
<summary>Уберите `timeout` из `get_or_set`. Что случится?</summary>


Будет использован срок по умолчанию — 300 секунд. Бессрочно — `timeout=None`.


</details>

## Ошибки новичка

- ❌ Кэшировать личные данные под общим ключом → ✅ номер пользователя в ключе.
- ❌ Хранить ленивый QuerySet и ждать выгоды → ✅ `list(...)`.
- ❌ Запрос к базе в middleware ради одной страницы → ✅ декоратор этой страницы.

## Итоги

- Middleware — обёртки, порядок в списке определяет вложенность.
- `get_or_set` вычисляет значение только при промахе.
- Кэш без сброса показывает старое до конца срока.

**Дальше:** какие middleware защищают сайт — [модуль 10](../10-security/overview.ru.md).

## Связанные материалы

- [Представления, URL, шаблоны](../02-views-urls-templates/overview.ru.md)
- [Кэширование в Redis](../../../redis/modules/05-caching/overview.ru.md)
- [Кэширование в проектировании систем](../../../system-design/modules/03-caching/overview.ru.md)
- [Ошибки и middleware в FastAPI](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)

## Источники

- [Django: middleware](https://docs.djangoproject.com/en/6.1/topics/http/middleware/)
- [Django: cache framework](https://docs.djangoproject.com/en/6.1/topics/cache/)
