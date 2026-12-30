---
title: "01 · Project and apps: expert"
lang: en
track: django
kind: module
doc: expert
slug: 01-project-and-apps
part: 1
tags: [django, project-structure, settings, wsgi, management-commands]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Project and apps: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1.5 h

## What happens at startup

`django.setup()` (called internally by `manage.py`, `wsgi.py` and `asgi.py`) does, in order:

1. reads settings from the `DJANGO_SETTINGS_MODULE` module, layering them over `django.conf.global_settings`;
2. configures logging;
3. populates the app registry: first imports all `AppConfig` classes, then all `models` modules, then calls `ready()`.

```mermaid
flowchart LR
  A["settings"] --> B["logging"] --> C["app configs"] --> D["models modules"] --> E["ready()"]
```

Hence the restriction: models can be imported only after step 3.

```python
from django.conf import settings

settings.configure(INSTALLED_APPS=["django.contrib.contenttypes"])

# No django.setup() yet
from django.contrib.contenttypes.models import ContentType
```

```text
django.core.exceptions.AppRegistryNotReady: Apps aren't loaded yet.
```

## Lazy settings

`django.conf.settings` is a wrapper object: the settings module is read on the first attribute access. Without settings and without `configure()`, access is an error. `configure()` sets settings in code and may be called only once.

```python
from django.conf import settings

try:
    print(settings.DEBUG)
except Exception as error:
    print(type(error).__name__)

settings.configure(DEBUG=True)
print(settings.DEBUG, settings.configured)
try:
    settings.configure(DEBUG=False)
except RuntimeError as error:
    print(error)
```

```text
ImproperlyConfigured
True True
Settings already configured.
```

Reading a setting at module level freezes the value at import time, and overriding it in tests has no effect on it:

```python
from django.conf import settings
from django.test.utils import override_settings

settings.configure(PAGE_SIZE=20)


def page_size():
    return settings.PAGE_SIZE  # read at call time


CACHED = settings.PAGE_SIZE  # read once, at import time

with override_settings(PAGE_SIZE=5):
    print(page_size(), CACHED)
print(page_size(), CACHED)
```

```text
5 20
20 20
```

## Default values

Values from `global_settings`; `startproject` overrides some of them (`DEBUG = True`, `TIME_ZONE = "UTC"`).

```python
from django.conf import global_settings as g

for name in ["DEBUG", "ALLOWED_HOSTS", "APPEND_SLASH", "LANGUAGE_CODE", "TIME_ZONE", "USE_TZ",
             "DEFAULT_AUTO_FIELD", "DATA_UPLOAD_MAX_MEMORY_SIZE"]:
    print(f"{name} = {getattr(g, name)!r}")
```

```text
DEBUG = False
ALLOWED_HOSTS = []
APPEND_SLASH = True
LANGUAGE_CODE = 'en-us'
TIME_ZONE = 'America/Chicago'
USE_TZ = True
DEFAULT_AUTO_FIELD = 'django.db.models.BigAutoField'
DATA_UPLOAD_MAX_MEMORY_SIZE = 2621440
```

## Command reference

| Command | Purpose |
|---|---|
| `startproject`, `startapp` | project and app skeletons |
| `runserver` | development server with auto-reload |
| `check`, `diffsettings` | diagnostics |
| `makemigrations`, `migrate`, `showmigrations`, `sqlmigrate` | migrations |
| `shell`, `dbshell` | Python console and database client |
| `createsuperuser`, `changepassword` | admin users |
| `collectstatic`, `findstatic` | static files |
| `dumpdata`, `loaddata`, `flush` | data and fixtures |
| `test` | run tests |
| `sendtestemail`, `compilemessages`, `makemessages` | mail and translations |

## Gotcha: unknown host and the trailing slash

With `DEBUG = False`, a request with a foreign `Host` header gets 400, not the page. `CommonMiddleware` redirects to the address with a slash only when nothing matched without it.

```python
from django.conf import settings
from django.http import HttpResponse
from django.urls import path

settings.configure(ROOT_URLCONF=__name__, DEBUG=False, ALLOWED_HOSTS=["teashop.example"],
                   MIDDLEWARE=["django.middleware.common.CommonMiddleware"],
                   LOGGING_CONFIG=None)

urlpatterns = [path("about/", lambda request: HttpResponse("about"))]

import django
from django.test import Client

django.setup()
client = Client()
print(client.get("/about/", headers={"host": "teashop.example"}).status_code)
print(client.get("/about/", headers={"host": "evil.example"}).status_code)
redirect = client.get("/about", headers={"host": "teashop.example"})
print(redirect.status_code, redirect.headers["Location"])
```

```text
200
400
301 /about/
```

With `DEBUG = True`, `APPEND_SLASH` cannot redirect a `POST` while keeping the body: Django raises a `RuntimeError` that explains why.

## An app as a library

A reusable app:

- has its own `AppConfig` with a unique `label`;
- does not import the project settings, but reads `settings` with sensible defaults;
- ships its migrations, templates in `templates/<label>/` and static files in `static/<label>/`;
- does not hard-code the user model, but uses `settings.AUTH_USER_MODEL`.

## Interview questions

<details>
<summary>How does a project differ from an app?</summary>


A project is the configuration of a site (settings, root routes, entry points). An app is a pluggable package with one area; a project has many.


</details>

<details>
<summary>What does `INSTALLED_APPS` do besides listing apps?</summary>


It defines where models, migrations, commands, app templates, static files and translations are looked up, and whose `ready()` is called. The order decides which template or static file is found first.


</details>

<details>
<summary>Why does `AppRegistryNotReady` happen?</summary>


A model was imported before the registry was populated: in `settings.py`, in the app's `__init__.py` or in a script without `django.setup()`.


</details>

<details>
<summary>How does `django-admin` differ from `manage.py`?</summary>


It is one mechanism. `manage.py` sets `DJANGO_SETTINGS_MODULE` for its project and adds the project folder to the import path.


</details>

<details>
<summary>What is `ALLOWED_HOSTS` for?</summary>


Protection against a forged `Host` header, for example in password reset links.


</details>

<details>
<summary>What happens if `settings.X` is changed at runtime?</summary>


The change affects only the current process and does not touch values already read. The documentation forbids it; tests use `override_settings`.


</details>

<details>
<summary>WSGI and ASGI: what is the difference?</summary>


WSGI is a synchronous "request → response" call. ASGI is an asynchronous protocol that supports long-lived connections such as WebSocket.


</details>

<details>
<summary>When is `ready()` called and what should it not do?</summary>


After all models are loaded, once per process. No database queries and no long work.


</details>

<details>
<summary>Why can `ready()` seem to run twice under `runserver`?</summary>


The auto-reloader starts a child process: there are two processes, each with its own startup.


</details>

<details>
<summary>Where to keep `SECRET_KEY` and what happens if it leaks?</summary>


In the environment or a secret store. With the key, signed data can be forged: cookies, password reset tokens. The key is rotated, keeping the old one temporarily in `SECRET_KEY_FALLBACKS`.


</details>

## Code review checklist

- Secrets and `DEBUG` come from the environment with safe defaults.
- Code reads `django.conf.settings`, not the project module.
- No module-level reading of settings where they are overridden.
- No database queries in `ready()`.
- App routes have `app_name`, addresses are built with `reverse` and `url`.

## Related materials

- [Web APIs in Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.en.md)
- [Python modules and packages](../../../python/modules/04-modules-and-packages/overview.en.md)
- [FastAPI track](../../../fastapi/overview.en.md)

## Sources

- [Applications: initialization process](https://docs.djangoproject.com/en/6.1/ref/applications/#how-applications-are-loaded)
- [Settings reference](https://docs.djangoproject.com/en/6.1/ref/settings/)
- [django-admin and manage.py](https://docs.djangoproject.com/en/6.1/ref/django-admin/)
