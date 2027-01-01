---
title: "10 · Security: basics"
lang: en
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

# 10 · Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [templates](../02-views-urls-templates/basics.en.md), [forms](../05-forms-and-admin/basics.en.md), [permissions](../06-auth-and-permissions/basics.en.md) · **Time:** ~1 h

## What this module is about

A customer of the "Tea Stall" can write anything in a note to an order, including code. By the end of the module the reader can:

- explain three classic attacks and Django's protection from them;
- recognize the places where the protection is switched off by accident.

## Model: letters from strangers

Everything that came from outside is a letter from a stranger. It may be read aloud, but the orders written in it must not be carried out. A vulnerability appears when **data is taken for commands**: by a browser for a script, by a database for SQL. CSRF is different: the order is real, but not its owner sent it.

```mermaid
flowchart TB
  D[user data] --> T["template: escaped"] --> B[browser shows text]
  D --> Q["query: parameters"] --> S[(database compares a value)]
  D --> F["form: CSRF token"] --> V[the action was intended]
```

## Setup

The folder `shop` with an empty `__init__.py`, `shop/models.py`:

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

## XSS: data as a script

**XSS** (cross-site scripting) is someone else's script on your page: it acts on behalf of a visitor.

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

- The first line: `{{ note }}` replaced `<` with `&lt;`. A browser shows the text and does not run it.
- `|safe` switches the protection off. It is allowed only for markup created by you or cleaned by a special library.
- The third line is the limit of the automation: the quotes are safe, but the address `javascript:` still works. The scheme of a link is checked by you; `URLField` accepts only ordinary schemes.
- `format_html` assembles markup in Python with escaping, `json_script` passes data to JavaScript.

## SQL injection: data as a query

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

The f-string turned a name into a part of the query: the condition became always true, and other people's notes leaked. The ORM and parameters pass a value separately. No quotes are put around `%s`.

## CSRF: someone else's request on your behalf

**CSRF** (cross-site request forgery): an evil page sends a form to your site, and the visitor's browser attaches the cookie itself.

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

Someone else's page does not know the token and gets a `403`. In a form it is put by `{% csrf_token %}`, in `fetch` it is the header `X-CSRFToken`. `POST`, `PUT`, `PATCH`, `DELETE` are checked, so `GET` must **never** change data.

## When to use

| Means | From what | What it is not |
|---|---|---|
| escaping | XSS | cleaning HTML |
| parameters | SQL injection | checking the meaning of a value |
| a CSRF token | request forgery | a permission check |
| `SameSite` of a cookie | a part of CSRF | a replacement of the token |

## Try it yourself

<details>
<summary>Replace the name in `sqli.py` with `anna`. What is dangerous about the unsafe variant if "everything works"?</summary>


With ordinary names the results coincide: the error is invisible in tests until a quote comes.


</details>

<details>
<summary>Remove `CsrfViewMiddleware`. What does a request without a token answer?</summary>


`paid 100`: the forgery passes.


</details>

## Beginner mistakes

- ❌ `mark_safe(f"<b>{name}</b>")` → ✅ `format_html("<b>{}</b>", name)`.
- ❌ `@csrf_exempt` to "make it work" → ✅ pass the token.
- ❌ `DEBUG = True` on a server → ✅ the error page reveals code and settings.

## Summary

- A vulnerability is data taken for commands.
- Django protects until the protection is bypassed.
- Object permissions and the meaning of values are checked by you.

**Next:** why a page makes a hundred queries: [module 11](../11-orm-performance/overview.en.md).

## Related materials

- [Authentication and permissions](../06-auth-and-permissions/overview.en.md)
- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [XSS](../../../application-security/modules/03-xss/overview.en.md)
- [Cross-site requests](../../../application-security/modules/04-cross-site-requests/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [Django: security overview](https://docs.djangoproject.com/en/6.1/topics/security/)
- [Django: CSRF](https://docs.djangoproject.com/en/6.1/howto/csrf/)
