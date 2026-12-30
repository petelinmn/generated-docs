---
title: "01 · Project and apps: advanced"
lang: en
track: django
kind: module
doc: advanced
slug: 01-project-and-apps
part: 1
tags: [django, project-structure, settings, wsgi, management-commands]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Project and apps: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## An app from the inside: AppConfig

Every app is described by an `AppConfig` subclass. `name` is the import path of the package, `label` is a short unique name (table names and references like `"catalog.Product"` are built from it), `verbose_name` is the title in the admin. `ready()` is called once, after all apps are loaded: signals are connected and checks registered there.

```python
from django.apps import AppConfig, apps
from django.conf import settings


class AuditConfig(AppConfig):
    name = "__main__"
    label = "audit"
    verbose_name = "Audit log"

    def ready(self):
        print("ready() runs once, after all apps are loaded")


settings.configure(INSTALLED_APPS=["__main__.AuditConfig"])

import django

django.setup()
django.setup()  # the second call does not run ready() again
config = apps.get_app_config("audit")
print(config.label, "|", config.verbose_name)
```

```text
ready() runs once, after all apps are loaded
audit | Audit log
```

Database queries are not run in `ready()`: it also fires during `migrate`, when tables may not exist yet.

## Routes with namespaces

`include` with a tuple `(patterns, "name")`, or an `app_name` variable in the app's `urls.py`, sets a **namespace**. Two apps can then both have a `detail` route without a conflict, and addresses are built by name instead of written as strings.

```python
from django.conf import settings
from django.urls import include, path, resolve, reverse

settings.configure(ROOT_URLCONF=__name__)

import django

django.setup()


def view(request, **kwargs):
    pass


catalog = [path("", view, name="list"), path("<int:pk>/", view, name="detail")]
orders = [path("<int:pk>/", view, name="detail")]

urlpatterns = [
    path("catalog/", include((catalog, "catalog"))),
    path("orders/", include((orders, "orders"))),
]

print(reverse("catalog:detail", args=[7]))
print(reverse("orders:detail", kwargs={"pk": 7}))
match = resolve("/catalog/7/")
print(match.view_name, match.kwargs)
```

```text
/catalog/7/
/orders/7/
catalog:detail {'pk': 7}
```

`reverse` goes from a name to a path, `resolve` from a path to a view. Templates do the same with the `{% url 'catalog:detail' 7 %}` tag.

## Settings per environment

Two common approaches:

| Approach | How | When |
|---|---|---|
| Environment variables | one `settings.py` reads `os.environ` | containers, 12-factor |
| Several modules | `settings/base.py`, `dev.py`, `prod.py`; chosen by `DJANGO_SETTINGS_MODULE` | environments differ a lot |

Environment values are always strings, and that is a frequent mistake:

```python
import os

from django.core.exceptions import ImproperlyConfigured


def env(name, default=None, required=False):
    value = os.environ.get(name, default)
    if required and value is None:
        raise ImproperlyConfigured(f"Set the {name} environment variable")
    return value


def env_bool(name, default=False):
    return env(name, str(default)).lower() in ("1", "true", "yes")


os.environ["DEBUG"] = "False"
print("bool('False') ->", bool(os.environ["DEBUG"]))
print("env_bool('DEBUG') ->", env_bool("DEBUG"))
try:
    env("SECRET_KEY", required=True)
except ImproperlyConfigured as error:
    print(error)
```

```text
bool('False') -> True
env_bool('DEBUG') -> False
Set the SECRET_KEY environment variable
```

A missing required variable should stop the startup with a clear error instead of falling back to a "development" value.

## Custom management commands

A command is a module `app/management/commands/name.py` with a `Command` class. One-off and periodic jobs are written this way: importing products, recalculating stock. They have access to the ORM and settings.

```python
from django.core.management.base import BaseCommand, CommandError


class Command(BaseCommand):
    help = "Print the price list"

    def add_arguments(self, parser):
        parser.add_argument("--discount", type=int, default=0)

    def handle(self, *args, **options):
        discount = options["discount"]
        if not 0 <= discount < 100:
            raise CommandError("discount must be between 0 and 99")
        for name, price in [("Sencha", 500), ("Assam", 400)]:
            self.stdout.write(f"{name}: {price * (100 - discount) // 100}")
```

Calling it from code (which is also how commands are tested):

```python
from io import StringIO

from django.conf import settings

settings.configure(INSTALLED_APPS=["shop"])

import django
from django.core.management import CommandError, call_command

django.setup()
out = StringIO()
call_command("pricelist", "--discount", "10", stdout=out)
print(out.getvalue(), end="")
try:
    call_command("pricelist", discount=150)
except CommandError as error:
    print("CommandError:", error)
```

```text
Sencha: 450
Assam: 360
CommandError: discount must be between 0 and 99
```

- Output goes through `self.stdout`, not `print`, so it can be captured.
- `CommandError` on the command line gives a message without a traceback and a non-zero exit code.

## Project checks

| Command | What it does |
|---|---|
| `manage.py check` | static checks of models, settings, URLs |
| `manage.py check --deploy` | extra security checks for production |
| `manage.py diffsettings` | settings that differ from the defaults |
| `manage.py shell` | interactive console with Django set up |

`check --deploy` is run in CI with production settings.

## Typical mistakes

- Business logic in `settings.py` and importing models from it — settings load before apps.
- Two apps with the same `label` — startup fails with `ImproperlyConfigured`.
- One giant `main` app for the whole project — split by domain area.

## Related materials

- [Web APIs in Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.en.md)
- [Python modules and packages](../../../python/modules/04-modules-and-packages/overview.en.md)
- [FastAPI track](../../../fastapi/overview.en.md)

## Sources

- [Applications](https://docs.djangoproject.com/en/6.1/ref/applications/)
- [URL dispatcher](https://docs.djangoproject.com/en/6.1/topics/http/urls/)
- [Custom management commands](https://docs.djangoproject.com/en/6.1/howto/custom-management-commands/)
- [Deployment checklist](https://docs.djangoproject.com/en/6.1/howto/deployment/checklist/)
