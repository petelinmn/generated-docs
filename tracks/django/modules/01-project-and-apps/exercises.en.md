---
title: "Exercises: 01 · Project and apps"
lang: en
track: django
kind: module
doc: exercises
slug: 01-project-and-apps
part: 1
tags: [django, project-structure, settings, wsgi, management-commands]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 01 · Project and apps

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A second app

**Task:** in the project from the basics, create an `orders` app with a `/orders/` page.

**Expected result:** `/orders/` answers 200, `/catalog/` works as before.

<details>
<summary>Hint</summary>


`startapp`, `views.py`, `urls.py`, `include`, `INSTALLED_APPS`.


</details>

<details>
<summary>Solution</summary>


Repeat the four steps from the [basics](basics.en.md) for `orders`: a view, `orders/urls.py` with `path("", views.index, name="index")`, the line `path("orders/", include("orders.urls"))` in `teashop/urls.py` and `"orders.apps.OrdersConfig"` in `INSTALLED_APPS`.


</details>

## 2. A health check

**Task:** a single-file app with `/health/` returning JSON `{"status": "ok"}` to `GET` only.

**Expected result:** a dictionary for `GET`, status 405 for `POST`.

<details>
<summary>Hint</summary>


`JsonResponse` and the `require_GET` decorator.


</details>

<details>
<summary>Solution</summary>


```python
from django.conf import settings
from django.http import JsonResponse
from django.urls import path
from django.views.decorators.http import require_GET

settings.configure(ROOT_URLCONF=__name__, ALLOWED_HOSTS=["testserver"], LOGGING_CONFIG=None)


@require_GET
def health(request):
    return JsonResponse({"status": "ok"})


urlpatterns = [path("health/", health)]

import django
from django.test import Client

django.setup()
client = Client()
print(client.get("/health/").json())
print(client.post("/health/").status_code)
```

```text
{'status': 'ok'}
405
```


</details>

## 3. A command with an argument

**Task:** add to the `pricelist` command from the advanced part a `--currency` argument with the default `RUB`, printed after the price.

**Expected result:** lines like `Sencha: 500 RUB`.

<details>
<summary>Hint</summary>


One more `parser.add_argument`.


</details>

<details>
<summary>Solution</summary>


```python
def add_arguments(self, parser):
    parser.add_argument("--discount", type=int, default=0)
    parser.add_argument("--currency", default="RUB")

# inside handle():
# self.stdout.write(f"{name}: {price * (100 - discount) // 100} {options['currency']}")
```


</details>

## 4. Safe settings

**Task:** rework `settings.py` so that `DEBUG`, `SECRET_KEY` and `ALLOWED_HOSTS` come from the environment, and startup fails without `SECRET_KEY`.

**Expected result:** `manage.py check --deploy` with production values reports nothing about `DEBUG`.

<details>
<summary>Hint</summary>


The `env` and `env_bool` functions from the advanced part; the host list is `split(",")`.


</details>

<details>
<summary>Solution</summary>


```python
import os

SECRET_KEY = os.environ["SECRET_KEY"]  # KeyError stops the startup
DEBUG = os.environ.get("DEBUG", "false").lower() == "true"
ALLOWED_HOSTS = [h for h in os.environ.get("ALLOWED_HOSTS", "").split(",") if h]
```


</details>
