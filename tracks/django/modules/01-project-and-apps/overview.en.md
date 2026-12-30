---
title: "01 · Project and apps"
lang: en
track: django
kind: module
doc: overview
slug: 01-project-and-apps
part: 1
levels: [1, 2, 3, 4]
tags: [django, project-structure, settings, wsgi, management-commands]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Project and apps

🌐 [Русский](overview.ru.md) · **English**

> A Django project consists of settings and routes, while the functionality lives in apps — ordinary Python packages listed in `INSTALLED_APPS`.

## In short

The module shows what `startproject` and `startapp` create, where settings live and how a request travels from a URL to a view function. It is the foundation: later modules add models, templates and forms to the same apps.

## Key ideas

- A **project** is settings plus root routes; an **app** is a package with one area of responsibility.
- `manage.py` and `django-admin` run the same commands; `manage.py` points to the settings module in advance.
- A request passes middleware, is matched against `urlpatterns` and reaches a view.
- Settings are read lazily through `django.conf.settings`.
- Outside `manage.py`, call `django.setup()` before using Django.

## Minimal example

```python
from django.conf import settings
from django.http import HttpResponse
from django.urls import path

settings.configure(ROOT_URLCONF=__name__, ALLOWED_HOSTS=["testserver"], SECRET_KEY="demo-only")


def hello(request, name):
    return HttpResponse(f"Hello, {name}")


urlpatterns = [path("hello/<str:name>/", hello)]

import django
from django.test import Client

django.setup()
response = Client().get("/hello/Ann/")
print(response.status_code, response.content.decode())
```

```text
200 Hello, Ann
```

## When to use it and when not

| Task | Choice |
|---|---|
| A site or internal system with a database and an admin | Django |
| A JSON API only, no admin and no templates | [FastAPI](../../../fastapi/overview.en.md) or Django REST framework |
| A tiny script with one endpoint | a microframework, or [`http.server`](https://docs.python.org/3/library/http.server.html) for experiments |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | project, apps, settings, request path |
| [2. Advanced](advanced.en.md) | `AppConfig`, `include`, per-environment settings, custom commands |
| [3. Expert](expert.en.md) | startup, app registry, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 01-project-and-apps level 5` |
| 6. Tests | not created yet — `/learn django 01-project-and-apps level 6` |

## Related materials

- [Web APIs in Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.en.md)
- [Python modules and packages](../../../python/modules/04-modules-and-packages/overview.en.md)
- [FastAPI track](../../../fastapi/overview.en.md)
- [01 · The first API (FastAPI)](../../../fastapi/modules/01-first-api/overview.en.md)
