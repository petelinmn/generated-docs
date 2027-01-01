---
title: "10 · Безопасность: базовая теория"
lang: ru
track: django
kind: module
doc: basics
slug: 10-security
part: 2
tags: [django, web-security, csrf, xss, content-security-policy, sql-injection]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [шаблоны](../02-views-urls-templates/basics.ru.md), [формы](../05-forms-and-admin/basics.ru.md), [права](../06-auth-and-permissions/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Покупатель «Лавки чая» может написать в примечании к заказу что угодно, в том числе код. К концу модуля читатель умеет:

- объяснить три классические атаки и защиту Django от них;
- узнавать места, где защиту случайно отключают.

## Модель: письма от незнакомцев

Всё, что пришло извне, — письмо от незнакомца. Его можно прочесть вслух, но нельзя выполнять написанные там приказы. Уязвимость появляется, когда **данные принимают за команды**: браузер — за сценарий, база — за SQL. CSRF устроена иначе: приказ настоящий, но отправил его не хозяин.

```mermaid
flowchart TB
  D[user data] --> T["template: escaped"] --> B[browser shows text]
  D --> Q["query: parameters"] --> S[(database compares a value)]
  D --> F["form: CSRF token"] --> V[the action was intended]
```

## Подготовка

Папка `shop` с пустым `__init__.py`, `shop/models.py`:

```python
from django.db import models


class Order(models.Model):
    customer = models.CharField(max_length=50)
    note = models.TextField()
```

`project.py`:

```python
import django
from django.conf import settings

settings.configure(
    SECRET_KEY="only-for-experiments",
    ROOT_URLCONF="web",
    ALLOWED_HOSTS=["testserver"],
    INSTALLED_APPS=["shop"],
    MIDDLEWARE=["django.middleware.csrf.CsrfViewMiddleware"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
    TEMPLATES=[{"BACKEND": "django.template.backends.django.DjangoTemplates"}],
)
django.setup()

from django.core.management import call_command

call_command("migrate", run_syncdb=True, verbosity=0)
```

`web.py`:

```python
from django.http import HttpResponse
from django.middleware.csrf import get_token
from django.urls import path


def form(request):
    return HttpResponse(get_token(request))


def pay(request):
    return HttpResponse("paid " + request.POST["sum"])


urlpatterns = [path("form/", form), path("pay/", pay)]
```

## XSS: данные как сценарий

**XSS** (cross-site scripting) — чужой сценарий на вашей странице: он действует от имени посетителя.

```python
import project  # noqa: F401

from django.template import Context, Template
from django.utils.html import format_html, json_script

note = "<script>steal()</script>"
context = Context({"note": note, "url": "javascript:steal()"})
print(Template("<p>{{ note }}</p>").render(context))
print(Template("<p>{{ note|safe }}</p>").render(context))
print(Template('<a href="{{ url }}">site</a>').render(context))
print(format_html("<b>{}</b>", note))
print(json_script({"note": note}, "data"))
```

- Первая строка: `{{ note }}` заменил `<` на `&lt;`. Браузер покажет текст, а не выполнит.
- `|safe` отключает защиту. Он допустим только для разметки, созданной вами или очищенной специальной библиотекой.
- Третья строка — предел автоматики: кавычки безопасны, но адрес `javascript:` остался рабочим. Схему ссылки проверяют сами; `URLField` принимает только обычные схемы.
- `format_html` собирает разметку в Python с экранированием, `json_script` передаёт данные в JavaScript.

## SQL-инъекция: данные как запрос

```python
import project  # noqa: F401

from shop.models import Order

Order.objects.create(customer="anna", note="gift wrap")
Order.objects.create(customer="boris", note="secret address")

name = "nobody' OR '1'='1"
table = Order._meta.db_table
print("filter:", list(Order.objects.filter(customer=name)))

unsafe = Order.objects.raw(f"SELECT * FROM {table} WHERE customer = '{name}'")
print("f-string:", [order.note for order in unsafe])
safe = Order.objects.raw(f"SELECT * FROM {table} WHERE customer = %s", [name])
print("parameters:", [order.note for order in safe])
```

F-строка превратила имя в часть запроса: условие стало всегда истинным, и утекли чужие примечания. ORM и параметры передают значение отдельно. Кавычки вокруг `%s` не ставят.

## CSRF: чужой запрос от вашего имени

**CSRF** (cross-site request forgery): злая страница отправляет форму на ваш сайт, а браузер посетителя сам прикладывает cookie.

```python
import logging

import project  # noqa: F401

from django.test import Client

logging.disable(logging.WARNING)
browser = Client(enforce_csrf_checks=True)
token = browser.get("/form/").content.decode()
print("token length:", len(token), "| cookie set:", "csrftoken" in browser.cookies)

print("someone else's page:", browser.post("/pay/", {"sum": 100}).status_code)
print("our form:", browser.post("/pay/", {"sum": 100, "csrfmiddlewaretoken": token}).content.decode())
print("fetch:", browser.post("/pay/", {"sum": 100}, headers={"x-csrftoken": token}).status_code)
print("guessed:", browser.post("/pay/", {"sum": 100, "csrfmiddlewaretoken": "a" * 64}).status_code)
```

Чужая страница не знает токена и получает `403`. В форме его ставит `{% csrf_token %}`, в `fetch` — заголовок `X-CSRFToken`. Проверяются `POST`, `PUT`, `PATCH`, `DELETE`, поэтому `GET` **никогда** не должен менять данные.

## Когда использовать

| Средство | От чего | Чем не является |
|---|---|---|
| экранирование | XSS | очисткой HTML |
| параметры | SQL-инъекция | проверкой смысла значения |
| CSRF-токен | подделка запроса | проверкой прав |
| `SameSite` у cookie | часть CSRF | заменой токена |

## Попробуйте сами

<details>
<summary>Замените в `sqli.py` имя на `anna`. Чем опасен небезопасный вариант, если «всё работает»?</summary>


С обычными именами результаты совпадают: ошибка незаметна в тестах, пока не придёт кавычка.


</details>

<details>
<summary>Уберите `CsrfViewMiddleware`. Что ответит запрос без токена?</summary>


`paid 100`: подделка пройдёт.


</details>

## Ошибки новичка

- ❌ `mark_safe(f"<b>{name}</b>")` → ✅ `format_html("<b>{}</b>", name)`.
- ❌ `@csrf_exempt`, чтобы «заработало» → ✅ передать токен.
- ❌ `DEBUG = True` на сервере → ✅ страница ошибки раскрывает код и настройки.

## Итоги

- Уязвимость — данные, принятые за команды.
- Django защищает, пока защиту не обошли.
- Права на объект и смысл значений проверяете вы.

**Дальше:** почему страница делает сто запросов — [модуль 11](../11-orm-performance/overview.ru.md).

## Связанные материалы

- [Аутентификация и права](../06-auth-and-permissions/overview.ru.md)
- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [XSS](../../../application-security/modules/03-xss/overview.ru.md)
- [Межсайтовые запросы](../../../application-security/modules/04-cross-site-requests/overview.ru.md)
- [Безопасность в браузере](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [Django: security overview](https://docs.djangoproject.com/en/6.1/topics/security/)
- [Django: CSRF](https://docs.djangoproject.com/en/6.1/howto/csrf/)
