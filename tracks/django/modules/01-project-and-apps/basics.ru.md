---
title: "01 · Проект и приложения: базовая теория"
lang: ru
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

# 01 · Проект и приложения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** Python: [пакеты и модули](../../../python/modules/04-modules-and-packages/basics.ru.md), [декораторы](../../../python/modules/10-decorators-and-closures/basics.ru.md); HTTP: метод, путь, код ответа · **Время:** ~2 ч

## О чём этот модуль

Интернет-магазину «Лавка чая» нужен сайт: каталог, корзина, заказы. **Веб-фреймворк** берёт на себя общую для всех сайтов работу — приём HTTP-запроса, выбор обработчика, формирование ответа. **Django** добавляет к этому работу с базой, админку и формы. К концу модуля читатель умеет:

- создать проект и приложение и объяснить назначение файлов;
- связать URL с функцией на Python;
- найти настройку и понять, откуда Django её берёт;
- проверить ответ без браузера.

## Подготовка

Нужен Python 3.12 или новее. Для опытов создаётся виртуальное окружение в пустой папке:

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "django==6.1.*"
```

## Модель: торговый центр и отделы

**Проект** (project) — это весь сайт: общие настройки и главная таблица маршрутов. **Приложение** (app) — пакет Python, отвечающий за одну область: каталог, заказы, блог. Проект похож на торговый центр, а приложения — на отделы: вход и правила общие, товар у каждого отдела свой. Приложение можно перенести в другой проект.

**Представление** (view) — функция или класс, который получает объект запроса и возвращает объект ответа. **URLconf** — список соответствий «шаблон пути → представление». **Middleware** — слой, через который проходит каждый запрос и ответ (проверка хоста, сессии, защита).

```mermaid
flowchart LR
  B["browser"] -->|"GET /catalog/"| S["WSGI/ASGI server"]
  S --> M["middleware"]
  M --> U["URLconf: teashop/urls.py"]
  U -->|"include"| C["catalog/urls.py"]
  C --> V["view: catalog.views.index"]
  V -->|"HttpResponse"| M
```

## Создание проекта и приложения

`startproject` создаёт каркас сайта, `startapp` — каркас приложения. Точка в первой команде означает «в текущую папку».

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

| Файл | Назначение |
|---|---|
| `manage.py` | запуск команд проекта: `runserver`, `migrate`, `check` |
| `teashop/settings.py` | настройки всего сайта |
| `teashop/urls.py` | корневой URLconf |
| `teashop/wsgi.py`, `asgi.py` | точки входа для веб-сервера |
| `catalog/apps.py` | описание приложения |
| `catalog/models.py` | таблицы базы — [модуль 03](../03-models-and-migrations/overview.ru.md) |
| `catalog/views.py` | представления |
| `catalog/admin.py`, `tests.py`, `migrations/` | админка, тесты, изменения схемы |

## Первое представление

Нужно три изменения. Представление в `catalog/views.py`:

```python
from django.http import HttpResponse


def index(request):
    return HttpResponse("Green tea, black tea, oolong")
```

Маршруты приложения — новый файл `catalog/urls.py`:

```python
from django.urls import path

from . import views

urlpatterns = [
    path("", views.index, name="index"),
]
```

Корневой `teashop/urls.py` подключает их под префиксом `catalog/`:

```python
from django.urls import include, path

urlpatterns = [
    path("catalog/", include("catalog.urls")),
]
```

Приложение добавляется в список `INSTALLED_APPS` в `teashop/settings.py`, иначе Django не найдёт его модели, шаблоны и команды:

```python
INSTALLED_APPS = [
    "catalog.apps.CatalogConfig",
    # ... the default django.contrib apps stay here
]
```

## Запуск и проверка

`python manage.py runserver` запускает сервер для разработки на `http://127.0.0.1:8000/`. Он не предназначен для production: там используют WSGI- или ASGI-сервер (модуль 13 в [дорожной карте](../../overview.ru.md)).

Проверить ответы можно и без сервера — тестовым клиентом. Файл `probe.py` рядом с `manage.py`:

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

Что произошло:

- `manage.py check` проверил настройки и код без запуска сервера.
- `/catalog/` совпал с префиксом `catalog/`, остаток пути пуст — сработал `path("", ...)`.
- `/catalog` без слеша ни с чем не совпал, но настройка `APPEND_SLASH` перенаправила на адрес со слешем (код 301).
- `/missing/` не совпал ни с одним шаблоном — 404.

Строка `django.setup()` нужна в любом скрипте вне `manage.py`: она загружает настройки и приложения.

## Запрос и ответ

Первым аргументом представление получает объект `HttpRequest`, а вернуть обязано объект ответа. Всё, что прислал клиент, читается из запроса.

| Что | Где |
|---|---|
| метод | `request.method` |
| путь | `request.path` |
| параметры строки запроса | `request.GET` |
| поля HTML-формы | `request.POST` |
| заголовки | `request.headers` |
| сырое тело | `request.body` |

Ответы: `HttpResponse` — текст или HTML, `JsonResponse` — JSON, `HttpResponseRedirect` — перенаправление. `RequestFactory` создаёт запрос и позволяет вызвать представление напрямую, без маршрутов и middleware.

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

Без параметра `q` представление само выбрало код 400. `request.GET.get` возвращает значение по умолчанию вместо исключения, если параметра нет.

## Настройки

`settings.py` — обычный модуль Python; настройки — переменные с именами из заглавных букв.

| Настройка | Смысл |
|---|---|
| `DEBUG` | подробные страницы ошибок; в production — `False` |
| `ALLOWED_HOSTS` | имена хостов, на запросы к которым сайт отвечает |
| `SECRET_KEY` | ключ подписи сессий и токенов; в репозиторий не кладётся |
| `INSTALLED_APPS` | подключённые приложения |
| `MIDDLEWARE` | цепочка middleware, порядок важен |
| `ROOT_URLCONF` | модуль с корневыми маршрутами |
| `DATABASES` | подключение к базе, по умолчанию SQLite |

Код читает настройки через `from django.conf import settings`, а не импортом `teashop.settings`: так он работает с любым проектом и с подменой в тестах.

## Когда использовать

**Подходит:** интернет-магазин, CMS, внутренняя система учёта — всё, где есть база, пользователи и нужна админка.

**Не подходит:** маленький API из двух эндпоинтов или сервис без реляционной базы.

| Критерий | Django | [FastAPI](../../../fastapi/overview.ru.md) | Flask |
|---|---|---|---|
| Что в комплекте | ORM, миграции, админка, auth, формы | валидация и OpenAPI | маршрутизация и шаблоны |
| Основное назначение | сайты с базой | API | небольшие сервисы |
| Структура | задана фреймворком | свободная | свободная |

## Попробуйте сами

<details>
<summary>Что вернёт `/catalog/`, если убрать `"catalog.apps.CatalogConfig"` из `INSTALLED_APPS`?</summary>


Тот же ответ 200: маршрутам и функции регистрация не нужна. Но модели, миграции, шаблоны из папки приложения и его команды Django перестанет видеть.


</details>

<details>
<summary>Что изменится, если в корневом URLconf написать `path("", include("catalog.urls"))`?</summary>


Каталог переедет в корень сайта: `/` вернёт список чая, а `/catalog/` даст 404.


</details>

## Ошибки новичка

- ❌ Создать приложение и не добавить в `INSTALLED_APPS` → ✅ добавить сразу после `startapp`.
- ❌ Писать все маршруты в корневом `urls.py` → ✅ у каждого приложения свой `urls.py` и `include`.
- ❌ Оставить `DEBUG = True` на сервере → ✅ брать значение из окружения, по умолчанию `False`.
- ❌ Назвать приложение именем стандартного модуля (`test`, `email`) → ✅ выбирать предметные имена.

## Итоги

- Проект — настройки и маршруты, приложение — пакет с одной областью.
- `startproject` и `startapp` создают каркас; приложение регистрируется в `INSTALLED_APPS`.
- Путь запроса: middleware → URLconf → представление → ответ.
- Настройки читаются через `django.conf.settings`.
- `manage.py check` и тестовый клиент проверяют проект без браузера.

**Дальше:** представление пока возвращает строку. [Модуль 02](../02-views-urls-templates/overview.ru.md) добавляет параметры в URL и HTML-шаблоны.

## Связанные материалы

- [Веб-API на Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.ru.md)
- [Модули и пакеты Python](../../../python/modules/04-modules-and-packages/overview.ru.md)
- [Трек FastAPI](../../../fastapi/overview.ru.md)

## Источники

- [Writing your first Django app, part 1](https://docs.djangoproject.com/en/6.1/intro/tutorial01/)
- [Applications](https://docs.djangoproject.com/en/6.1/ref/applications/)
- [Django settings](https://docs.djangoproject.com/en/6.1/topics/settings/)
