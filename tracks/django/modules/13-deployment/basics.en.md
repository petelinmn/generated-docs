---
title: "13 · Deployment: basics"
lang: en
track: django
kind: module
doc: basics
slug: 13-deployment
part: 3
tags: [django, deployment, wsgi, asgi, static-files, docker, zero-downtime]
versions: "Django 6.1, Gunicorn 27, WhiteNoise 6.12; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 13 · Deployment: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [security](../10-security/basics.en.md), [Docker images](../../../docker/modules/03-dockerfile/basics.en.md) · **Time:** ~1 h

## What this module is about

The "Tea Stall" works on a laptop through `runserver`. This server is not meant for load and has not been checked for security. By the end of the module the reader can:

- separate settings from code;
- collect static files;
- run the site under Gunicorn and check that it is alive.

## Model: from a kitchen to a restaurant

At home the cook both cooks and serves. In a restaurant the roles are divided: a **proxy** (nginx) is the doorman who meets guests and is responsible for HTTPS; an **application server** (Gunicorn) distributes orders between cooks; **worker processes** are cooks with Django inside.

```mermaid
flowchart LR
  U[browser] -->|HTTPS| N[nginx / load balancer]
  N -->|HTTP| G[Gunicorn master]
  G --> W1[worker: Django]
  G --> W2[worker: Django]
  W1 & W2 --> D[(PostgreSQL)]
```

**WSGI** is an agreement on how a server calls a Python application. So the server can be replaced without changing the project.

## Setup

Gunicorn works on Linux and macOS; on Windows WSL will do.

```bash
python -m pip install django gunicorn whitenoise
```

`config/settings.py`:

```python
import os
from pathlib import Path

BASE_DIR = Path(__file__).parent.parent

SECRET_KEY = os.environ["DJANGO_SECRET_KEY"]  # no default: better to fail at the start
DEBUG = os.environ.get("DJANGO_DEBUG") == "1"
ALLOWED_HOSTS = os.environ.get("DJANGO_ALLOWED_HOSTS", "").split(",")

ROOT_URLCONF = "config.urls"
WSGI_APPLICATION = "config.wsgi.application"
INSTALLED_APPS = ["django.contrib.staticfiles", "shop"]
MIDDLEWARE = [
    "django.middleware.security.SecurityMiddleware",
    "whitenoise.middleware.WhiteNoiseMiddleware",
    "django.middleware.common.CommonMiddleware",  # checks ALLOWED_HOSTS
]
DATABASES = {"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": BASE_DIR / "shop.sqlite3"}}

STATIC_URL = "static/"
STATIC_ROOT = BASE_DIR / "staticfiles"
STORAGES = {
    "default": {"BACKEND": "django.core.files.storage.FileSystemStorage"},
    "staticfiles": {"BACKEND": "whitenoise.storage.CompressedManifestStaticFilesStorage"},
}
```

`config/wsgi.py`:

```python
import os

from django.core.wsgi import get_wsgi_application

os.environ.setdefault("DJANGO_SETTINGS_MODULE", "config.settings")
application = get_wsgi_application()
```

`config/urls.py`:

```python
import os
import time

from django.db import connection
from django.http import HttpResponse, JsonResponse
from django.templatetags.static import static
from django.urls import path


def home(request):
    return HttpResponse(f'<link rel="stylesheet" href="{static("shop/style.css")}">')


def health(request):
    with connection.cursor() as cursor:
        cursor.execute("SELECT 1")
    return JsonResponse({"status": "ok"})


def slow(request):
    time.sleep(2)
    return HttpResponse("order saved\n")


urlpatterns = [path("", home), path("health/", health), path("slow/", slow)]
```

The style file is in `shop/static/shop/style.css`; the folders `config` and `shop` have an empty `__init__.py`.

## Without a secret the project does not start

```bash
DJANGO_SETTINGS_MODULE=config.settings django-admin check 2>&1 | tail -n 1
```

```text
KeyError: 'DJANGO_SECRET_KEY'
```

This is intended: an explicit error at the start is better than a working site with a key from the repository.

## Running

```bash
export DJANGO_SETTINGS_MODULE=config.settings DJANGO_SECRET_KEY=only-for-experiments DJANGO_ALLOWED_HOSTS=127.0.0.1
django-admin collectstatic --noinput
gunicorn config.wsgi --bind 127.0.0.1:8123 --workers 2 --log-level warning &
server=$!
until curl -sf -o /dev/null http://127.0.0.1:8123/health/; do sleep 0.2; done  # wait until it is ready
curl -s http://127.0.0.1:8123/; echo
curl -s http://127.0.0.1:8123/health/; echo
style=$(curl -s http://127.0.0.1:8123/ | grep -o '/static[^"]*')
curl -sI http://127.0.0.1:8123$style | grep -iE "^HTTP|cache-control"
curl -s -o /dev/null -w "%{http_code}\n" -H "Host: evil.example" http://127.0.0.1:8123/
kill $server
```

```text
1 static file copied to '/app/staticfiles', 1 post-processed.
<link rel="stylesheet" href="/static/shop/style.79543fb40ab5.css">
{"status": "ok"}
HTTP/1.1 200 OK
Cache-Control: max-age=315360000, public, immutable
400
```

Walkthrough:

- **`collectstatic`** collected the styles of all applications into `staticfiles`, added copies with a content hash in the name, and for larger files compressed ones too.
- `{% static %}` and `static()` substituted the name with the hash. If the file changes, the name changes, so a browser is allowed to keep it for ten years (`max-age`, `immutable`).
- **WhiteNoise** serves static files right from the Django process: a separate server is not obligatory.
- `/health/` checks both the process and the database: by this address the platform decides whether to send requests here.
- A foreign `Host` got a `400`: `CommonMiddleware` compared it with `ALLOWED_HOSTS`. Without it the check works only when the code asks for `request.get_host()`.

## When to use

| Criterion | Gunicorn | Uvicorn | `runserver` |
|---|---|---|---|
| protocol | WSGI | ASGI | WSGI |
| long connections | expensive | yes | no |
| production | yes | yes | no |

WhiteNoise does not serve files uploaded by customers: they are kept in object storage (`django-storages`) or served through nginx.

## Try it yourself

<details>
<summary>Change `style.css` and run `collectstatic` again. What changes?</summary>


A file with a new hash appears, and after a restart the page refers to it. The old one stays: pages already open need it.


</details>

<details>
<summary>Delete the folder `staticfiles` and open the page with `DEBUG = False`. What happens?</summary>


A 500 error: `Missing staticfiles manifest entry`. Collecting static files is an obligatory step of a release.


</details>

## Beginner mistakes

- ❌ `python manage.py runserver 0.0.0.0:80` → ✅ Gunicorn.
- ❌ `.env` in the repository → ✅ the platform's secrets.
- ❌ SQLite in a container → ✅ PostgreSQL: the file disappears together with the container.

## Summary

- One code, different environments: only variables differ.
- Static files are collected in advance and cached by a hash.
- The platform needs a health address.

**Next:** the roadmap of the track is complete. A comparison with [FastAPI](../../../fastapi/overview.en.md) and [releases in CI/CD](../../../cicd/modules/11-deployment-strategies/basics.en.md) help to consolidate it.

## Related materials

- [Security](../10-security/overview.en.md)
- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)

## Sources

- [Django: how to deploy](https://docs.djangoproject.com/en/6.1/howto/deployment/)
- [WhiteNoise: Django](https://whitenoise.readthedocs.io/en/stable/django.html)
