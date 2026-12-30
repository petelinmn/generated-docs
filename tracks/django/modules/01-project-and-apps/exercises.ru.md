---
title: "Упражнения: 01 · Проект и приложения"
lang: ru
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

# Упражнения: 01 · Проект и приложения

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Второе приложение

**Задача:** в проекте из базовой теории создайте приложение `orders` со страницей `/orders/`.

**Ожидаемый результат:** `/orders/` отвечает 200, `/catalog/` работает как раньше.

<details>
<summary>Подсказка</summary>


`startapp`, `views.py`, `urls.py`, `include`, `INSTALLED_APPS`.


</details>

<details>
<summary>Решение</summary>


Повторите для `orders` четыре шага из [базовой теории](basics.ru.md): представление, `orders/urls.py` с `path("", views.index, name="index")`, строка `path("orders/", include("orders.urls"))` в `teashop/urls.py` и `"orders.apps.OrdersConfig"` в `INSTALLED_APPS`.


</details>

## 2. Проверка здоровья

**Задача:** однофайловое приложение с `/health/`, отвечающим JSON `{"status": "ok"}` только на `GET`.

**Ожидаемый результат:** словарь на `GET`, код 405 на `POST`.

<details>
<summary>Подсказка</summary>


`JsonResponse` и декоратор `require_GET`.


</details>

<details>
<summary>Решение</summary>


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

## 3. Команда с аргументом

**Задача:** допишите к команде `pricelist` из продвинутой теории аргумент `--currency` со значением по умолчанию `RUB`, выводимый после цены.

**Ожидаемый результат:** строки вида `Sencha: 500 RUB`.

<details>
<summary>Подсказка</summary>


Ещё один `parser.add_argument`.


</details>

<details>
<summary>Решение</summary>


```python
def add_arguments(self, parser):
    parser.add_argument("--discount", type=int, default=0)
    parser.add_argument("--currency", default="RUB")

# inside handle():
# self.stdout.write(f"{name}: {price * (100 - discount) // 100} {options['currency']}")
```


</details>

## 4. Безопасные настройки

**Задача:** переделайте `settings.py` так, чтобы `DEBUG`, `SECRET_KEY` и `ALLOWED_HOSTS` брались из окружения, а без `SECRET_KEY` запуск падал.

**Ожидаемый результат:** `manage.py check --deploy` с production-значениями не сообщает о `DEBUG`.

<details>
<summary>Подсказка</summary>


Функции `env` и `env_bool` из продвинутой теории; список хостов — `split(",")`.


</details>

<details>
<summary>Решение</summary>


```python
import os

SECRET_KEY = os.environ["SECRET_KEY"]  # KeyError stops the startup
DEBUG = os.environ.get("DEBUG", "false").lower() == "true"
ALLOWED_HOSTS = [h for h in os.environ.get("ALLOWED_HOSTS", "").split(",") if h]
```


</details>
