---
title: "01 · Project and apps: basics"
lang: en
track: django
kind: module
doc: basics
slug: 01-project-and-apps
part: 1
tags: [django, project-structure, settings, wsgi, management-commands]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Project and apps: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** Python: [modules and packages](../../../python/modules/04-modules-and-packages/basics.en.md), [decorators](../../../python/modules/10-decorators-and-closures/basics.en.md); HTTP: method, path, status code · **Time:** ~2 h

## What this module is about

The online shop "Tea Stall" needs a site: a catalogue, a cart, orders. A **web framework** takes on the work common to all sites — receiving an HTTP request, choosing a handler, building a response. **Django** adds database access, an admin and forms. By the end of the module the reader can:

- create a project and an app and explain what the files are for;
- connect a URL to a Python function;
- find a setting and understand where Django takes it from;
- check a response without a browser.

## Preparation

Python 3.12 or newer is required. Create a virtual environment in an empty folder:

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "django==6.1.*"
```

## Model: a shopping centre and its departments

A **project** is the whole site: shared settings and the main route table. An **app** is a Python package responsible for one area: catalogue, orders, blog. A project is like a shopping centre and apps are its departments: the entrance and rules are shared, each department has its own goods. An app can be moved to another project.

A **view** is a function or class that receives a request object and returns a response object. A **URLconf** is a list of "path pattern → view" pairs. **Middleware** is a layer every request and response passes through (host check, sessions, protection).

```mermaid
flowchart LR
  B["browser"] -->|"GET /catalog/"| S["WSGI/ASGI server"]
  S --> M["middleware"]
  M --> U["URLconf: teashop/urls.py"]
  U -->|"include"| C["catalog/urls.py"]
  C --> V["view: catalog.views.index"]
  V -->|"HttpResponse"| M
```

## Creating the project and the app

`startproject` creates the skeleton of a site, `startapp` the skeleton of an app. The dot in the first command means "into the current folder".

```bash
django-admin startproject teashop .
python manage.py startapp catalog
find . -name "*.py" | sort
```

```text
./catalog/__init__.py
./catalog/admin.py
./catalog/apps.py
./catalog/migrations/__init__.py
./catalog/models.py
./catalog/tests.py
./catalog/views.py
./manage.py
./teashop/__init__.py
./teashop/asgi.py
./teashop/settings.py
./teashop/urls.py
./teashop/wsgi.py
```

| File | Purpose |
|---|---|
| `manage.py` | runs project commands: `runserver`, `migrate`, `check` |
| `teashop/settings.py` | settings of the whole site |
| `teashop/urls.py` | root URLconf |
| `teashop/wsgi.py`, `asgi.py` | entry points for a web server |
| `catalog/apps.py` | description of the app |
| `catalog/models.py` | database tables — [module 03](../03-models-and-migrations/overview.en.md) |
| `catalog/views.py` | views |
| `catalog/admin.py`, `tests.py`, `migrations/` | admin, tests, schema changes |

## The first view

Three changes are needed. The view in `catalog/views.py`:

```python
from django.http import HttpResponse


def index(request):
    return HttpResponse("Green tea, black tea, oolong")
```

The app routes — a new file `catalog/urls.py`:

```python
from django.urls import path

from . import views

urlpatterns = [
    path("", views.index, name="index"),
]
```

The root `teashop/urls.py` mounts them under the `catalog/` prefix:

```python
from django.urls import include, path

urlpatterns = [
    path("catalog/", include("catalog.urls")),
]
```

The app is added to `INSTALLED_APPS` in `teashop/settings.py`, otherwise Django will not find its models, templates and commands:

```python
INSTALLED_APPS = [
    "catalog.apps.CatalogConfig",
    # ... the default django.contrib apps stay here
]
```

## Running and checking

`python manage.py runserver` starts the development server at `http://127.0.0.1:8000/`. It is not meant for production, where a WSGI or ASGI server is used (module 13 in the [roadmap](../../overview.en.md)).

Responses can also be checked without a server, with the test client. The file `probe.py` next to `manage.py`:

```python
import os

import django
from django.test import Client
from django.test.utils import setup_test_environment

os.environ.setdefault("DJANGO_SETTINGS_MODULE", "teashop.settings")
django.setup()
setup_test_environment()  # allows the host name used by the test client

client = Client()
for url in ["/catalog/", "/catalog", "/missing/"]:
    response = client.get(url)
    body = response.content.decode() if response.status_code == 200 else response.headers.get("Location", "")
    print(url, "->", response.status_code, body)
```

```text
System check identified no issues (0 silenced).
Not Found: /missing/
/catalog/ -> 200 Green tea, black tea, oolong
/catalog -> 301 /catalog/
/missing/ -> 404
```

What happened:

- `manage.py check` validated settings and code without starting a server.
- `/catalog/` matched the `catalog/` prefix, the rest of the path was empty, so `path("", ...)` fired.
- `/catalog` without the slash matched nothing, but the `APPEND_SLASH` setting redirected to the address with a slash (status 301).
- `/missing/` matched no pattern — 404.

The `django.setup()` line is needed in any script outside `manage.py`: it loads settings and apps.

## Request and response

A view receives an `HttpRequest` object as its first argument and must return a response object. Everything the client sent is read from the request.

| What | Where |
|---|---|
| method | `request.method` |
| path | `request.path` |
| query string parameters | `request.GET` |
| HTML form fields | `request.POST` |
| headers | `request.headers` |
| raw body | `request.body` |

Responses: `HttpResponse` is text or HTML, `JsonResponse` is JSON, `HttpResponseRedirect` is a redirect. `RequestFactory` creates a request and lets you call a view directly, without routes or middleware.

```python
from django.conf import settings
from django.http import HttpResponse, JsonResponse
from django.test import RequestFactory

settings.configure()


def search(request):
    query = request.GET.get("q", "")
    if not query:
        return HttpResponse("Parameter q is required", status=400)
    return JsonResponse({"method": request.method, "path": request.path, "query": query})


factory = RequestFactory()
for url in ["/catalog/search/?q=oolong", "/catalog/search/"]:
    response = search(factory.get(url))
    print(response.status_code, response["Content-Type"], response.content.decode())
```

```text
200 application/json {"method": "GET", "path": "/catalog/search/", "query": "oolong"}
400 text/html; charset=utf-8 Parameter q is required
```

Without the `q` parameter the view chose status 400 itself. `request.GET.get` returns a default instead of raising when the parameter is missing.

## Settings

`settings.py` is an ordinary Python module; settings are variables with upper-case names.

| Setting | Meaning |
|---|---|
| `DEBUG` | detailed error pages; `False` in production |
| `ALLOWED_HOSTS` | host names the site answers requests for |
| `SECRET_KEY` | key that signs sessions and tokens; never committed |
| `INSTALLED_APPS` | enabled apps |
| `MIDDLEWARE` | middleware chain, order matters |
| `ROOT_URLCONF` | module with the root routes |
| `DATABASES` | database connection, SQLite by default |

Code reads settings through `from django.conf import settings`, not by importing `teashop.settings`: that way it works with any project and with overrides in tests.

## When to use

**Fits:** an online shop, a CMS, an internal accounting system — anything with a database, users and a need for an admin.

**Does not fit:** a tiny API with two endpoints or a service without a relational database.

| Criterion | Django | [FastAPI](../../../fastapi/overview.en.md) | Flask |
|---|---|---|---|
| Included | ORM, migrations, admin, auth, forms | validation and OpenAPI | routing and templates |
| Main purpose | database-backed sites | APIs | small services |
| Structure | set by the framework | free | free |

## Try it yourself

<details>
<summary>What does `/catalog/` return if `"catalog.apps.CatalogConfig"` is removed from `INSTALLED_APPS`?</summary>


The same 200 response: routes and functions need no registration. But Django stops seeing the app's models, migrations, templates from its folder and its commands.


</details>

<details>
<summary>What changes if the root URLconf says `path("", include("catalog.urls"))`?</summary>


The catalogue moves to the site root: `/` returns the tea list and `/catalog/` gives 404.


</details>

## Beginner mistakes

- ❌ Creating an app and not adding it to `INSTALLED_APPS` → ✅ add it right after `startapp`.
- ❌ Writing all routes in the root `urls.py` → ✅ each app has its own `urls.py` and `include`.
- ❌ Leaving `DEBUG = True` on a server → ✅ take the value from the environment, `False` by default.
- ❌ Naming an app after a standard module (`test`, `email`) → ✅ choose domain names.

## Summary

- A project is settings and routes, an app is a package with one area.
- `startproject` and `startapp` create the skeleton; an app is registered in `INSTALLED_APPS`.
- The request path: middleware → URLconf → view → response.
- Settings are read through `django.conf.settings`.
- `manage.py check` and the test client verify a project without a browser.

**Next:** the view still returns a string. [Module 02](../02-views-urls-templates/overview.en.md) adds URL parameters and HTML templates.

## Related materials

- [Web APIs in Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.en.md)
- [Python modules and packages](../../../python/modules/04-modules-and-packages/overview.en.md)
- [FastAPI track](../../../fastapi/overview.en.md)

## Sources

- [Writing your first Django app, part 1](https://docs.djangoproject.com/en/6.1/intro/tutorial01/)
- [Applications](https://docs.djangoproject.com/en/6.1/ref/applications/)
- [Django settings](https://docs.djangoproject.com/en/6.1/topics/settings/)
