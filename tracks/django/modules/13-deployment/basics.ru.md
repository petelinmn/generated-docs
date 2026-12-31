---
title: "13 · Развёртывание: базовая теория"
lang: ru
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

# 13 · Развёртывание: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [безопасность](../10-security/basics.ru.md), [образы Docker](../../../docker/modules/03-dockerfile/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

«Лавка чая» работает на ноутбуке через `runserver`. Этот сервер не рассчитан на нагрузку и не проверялся на безопасность. К концу модуля читатель умеет:

- отделять настройки от кода;
- собирать статику;
- запускать сайт под Gunicorn и проверять, что он жив.

## Модель: от кухни к ресторану

Дома повар сам и готовит, и подаёт. В ресторане роли разделены: **прокси** (nginx) — швейцар у дверей, встречает гостей и отвечает за HTTPS; **сервер приложений** (Gunicorn) — распределяет заказы между поварами; **рабочие процессы** — повара с Django внутри.

```mermaid
flowchart LR
  U[browser] -->|HTTPS| N[nginx / load balancer]
  N -->|HTTP| G[Gunicorn master]
  G --> W1[worker: Django]
  G --> W2[worker: Django]
  W1 & W2 --> D[(PostgreSQL)]
```

**WSGI** — соглашение о том, как сервер вызывает приложение Python. Поэтому сервер можно заменить, не меняя проект.

## Подготовка

Gunicorn работает в Linux и macOS; в Windows подойдёт WSL.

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

Файл стилей лежит в `shop/static/shop/style.css`; в папках `config` и `shop` есть пустые `__init__.py`.

## Без секрета проект не стартует

```bash
DJANGO_SETTINGS_MODULE=config.settings django-admin check 2>&1 | tail -n 1
```

```text
KeyError: 'DJANGO_SECRET_KEY'
```

Это задумано: лучше явная ошибка при запуске, чем рабочий сайт с ключом из репозитория.

## Запуск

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

Разбор:

- **`collectstatic`** собрал стили всех приложений в `staticfiles`, добавил копии с хешем содержимого в имени, а для файлов покрупнее — ещё и сжатые.
- `{% static %}` и `static()` подставили имя с хешем. Изменится файл — изменится имя, поэтому браузеру разрешено хранить его десять лет (`max-age`, `immutable`).
- **WhiteNoise** отдаёт статику прямо из процесса Django: отдельный сервер не обязателен.
- `/health/` проверяет и процесс, и базу: по этому адресу платформа решает, посылать ли сюда запросы.
- Чужой `Host` получил `400`: `CommonMiddleware` сверила его с `ALLOWED_HOSTS`. Без неё проверка сработает, только когда код спросит `request.get_host()`.

## Когда использовать

| Критерий | Gunicorn | Uvicorn | `runserver` |
|---|---|---|---|
| протокол | WSGI | ASGI | WSGI |
| долгие соединения | дорого | да | нет |
| production | да | да | нет |

Файлы, загруженные покупателями, WhiteNoise не обслуживает: их хранят в объектном хранилище (`django-storages`) или отдают через nginx.

## Попробуйте сами

<details>
<summary>Измените `style.css` и снова выполните `collectstatic`. Что изменится?</summary>


Появится файл с новым хешем, и страница после перезапуска сошлётся на него. Старый остаётся: он нужен уже открытым страницам.


</details>

<details>
<summary>Удалите папку `staticfiles` и откройте страницу при `DEBUG = False`. Что будет?</summary>


Ошибка 500: `Missing staticfiles manifest entry`. Сборка статики — обязательный шаг выпуска.


</details>

## Ошибки новичка

- ❌ `python manage.py runserver 0.0.0.0:80` → ✅ Gunicorn.
- ❌ `.env` в репозитории → ✅ секреты платформы.
- ❌ SQLite в контейнере → ✅ PostgreSQL: файл исчезнет вместе с контейнером.

## Итоги

- Один код, разные окружения: отличия только в переменных.
- Статика собирается заранее и кэшируется по хешу.
- Адрес здоровья нужен платформе.

**Дальше:** дорожная карта трека пройдена. Закрепить поможет сравнение с [FastAPI](../../../fastapi/overview.ru.md) и [выпуски в CI/CD](../../../cicd/modules/11-deployment-strategies/basics.ru.md).

## Связанные материалы

- [Безопасность](../10-security/overview.ru.md)
- [Модели и миграции](../03-models-and-migrations/overview.ru.md)
- [Многоэтапная сборка](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)

## Источники

- [Django: how to deploy](https://docs.djangoproject.com/en/6.1/howto/deployment/)
- [WhiteNoise: Django](https://whitenoise.readthedocs.io/en/stable/django.html)
