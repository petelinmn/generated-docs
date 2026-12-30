---
title: "01 · Проект и приложения: экспертная теория"
lang: ru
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

# 01 · Проект и приложения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1,5 ч

## Что происходит при запуске

`django.setup()` (его вызывают `manage.py`, `wsgi.py` и `asgi.py` внутри себя) делает по порядку:

1. читает настройки из модуля `DJANGO_SETTINGS_MODULE`, накладывая их на `django.conf.global_settings`;
2. настраивает логирование;
3. заполняет реестр приложений: сначала импортирует все `AppConfig`, затем все модули `models`, затем вызывает `ready()`.

```mermaid
flowchart LR
  A["settings"] --> B["logging"] --> C["app configs"] --> D["models modules"] --> E["ready()"]
```

Отсюда ограничение: импортировать модели можно только после шага 3.

```python
from django.conf import settings

settings.configure(INSTALLED_APPS=["django.contrib.contenttypes"])

# No django.setup() yet
from django.contrib.contenttypes.models import ContentType
```

```text
django.core.exceptions.AppRegistryNotReady: Apps aren't loaded yet.
```

## Ленивые настройки

`django.conf.settings` — объект-обёртка: модуль настроек читается при первом обращении к атрибуту. Без настроек и без `configure()` обращение — ошибка. `configure()` задаёт настройки кодом и вызывается только один раз.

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

Чтение настройки на уровне модуля фиксирует значение в момент импорта, и подмена в тестах на него не действует:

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

## Значения по умолчанию

Значения из `global_settings`; `startproject` часть из них переопределяет (`DEBUG = True`, `TIME_ZONE = "UTC"`).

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

## Справочник по командам

| Команда | Назначение |
|---|---|
| `startproject`, `startapp` | каркас проекта и приложения |
| `runserver` | сервер разработки с автоперезагрузкой |
| `check`, `diffsettings` | диагностика |
| `makemigrations`, `migrate`, `showmigrations`, `sqlmigrate` | миграции |
| `shell`, `dbshell` | консоль Python и клиент базы |
| `createsuperuser`, `changepassword` | пользователи админки |
| `collectstatic`, `findstatic` | статические файлы |
| `dumpdata`, `loaddata`, `flush` | данные и фикстуры |
| `test` | запуск тестов |
| `sendtestemail`, `compilemessages`, `makemessages` | почта и переводы |

## Подвох: неизвестный хост и слеш в конце

При `DEBUG = False` запрос с чужим заголовком `Host` получает 400, а не содержимое страницы. `CommonMiddleware` перенаправляет на адрес со слешем, только если без слеша ничего не нашлось.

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

`APPEND_SLASH` при `DEBUG = True` не может перенаправить `POST` с сохранением тела: Django поднимает `RuntimeError` с объяснением.

## Приложение как библиотека

Переиспользуемое приложение:

- имеет свой `AppConfig` с уникальным `label`;
- не импортирует настройки проекта, а читает `settings` с разумными значениями по умолчанию;
- поставляет свои миграции, шаблоны в `templates/<label>/` и статику в `static/<label>/`;
- не жёстко ссылается на модель пользователя, а использует `settings.AUTH_USER_MODEL`.

## Вопросы с собеседований

<details>
<summary>Чем проект отличается от приложения?</summary>


Проект — конфигурация сайта (настройки, корневые маршруты, точки входа). Приложение — подключаемый пакет с одной областью; в проекте их много.


</details>

<details>
<summary>Что делает `INSTALLED_APPS`, кроме «списка приложений»?</summary>


Определяет, где искать модели, миграции, команды, шаблоны приложений, статику и переводы, и чей `ready()` вызвать. Порядок влияет на то, чей шаблон или статический файл будет найден первым.


</details>

<details>
<summary>Почему возникает `AppRegistryNotReady`?</summary>


Модель импортирована до заполнения реестра: в `settings.py`, в `__init__.py` приложения или в скрипте без `django.setup()`.


</details>

<details>
<summary>Чем `django-admin` отличается от `manage.py`?</summary>


Это один механизм. `manage.py` выставляет `DJANGO_SETTINGS_MODULE` для своего проекта и добавляет папку проекта в путь импорта.


</details>

<details>
<summary>Зачем `ALLOWED_HOSTS`?</summary>


Защита от подмены заголовка `Host`, например в ссылках сброса пароля.


</details>

<details>
<summary>Что будет, если изменить `settings.X` во время работы?</summary>


Изменение затронет только текущий процесс и не тронет уже прочитанные значения. Документация запрещает так делать; в тестах используют `override_settings`.


</details>

<details>
<summary>WSGI и ASGI: в чём разница?</summary>


WSGI — синхронный вызов «запрос → ответ». ASGI — асинхронный протокол, поддерживает долгие соединения вроде WebSocket.


</details>

<details>
<summary>Когда вызывается `ready()` и чего в нём не делать?</summary>


После загрузки всех моделей, один раз на процесс. Не выполнять запросы к базе и долгую работу.


</details>

<details>
<summary>Почему `runserver` может вызвать `ready()` дважды по выводу?</summary>


Автоперезагрузчик запускает дочерний процесс: это два процесса, в каждом свой запуск.


</details>

<details>
<summary>Где хранить `SECRET_KEY` и что будет при его утечке?</summary>


В окружении или хранилище секретов. С ключом можно подделывать подписанные данные: куки, токены сброса пароля. Ключ меняют, старый временно держат в `SECRET_KEY_FALLBACKS`.


</details>

## Чек-лист code review

- Секреты и `DEBUG` берутся из окружения с безопасными значениями по умолчанию.
- Код читает `django.conf.settings`, а не модуль проекта.
- Нет чтения настроек на уровне модуля там, где их подменяют.
- В `ready()` нет запросов к базе.
- Маршруты приложений с `app_name`, адреса строятся через `reverse` и `url`.

## Связанные материалы

- [Веб-API на Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.ru.md)
- [Модули и пакеты Python](../../../python/modules/04-modules-and-packages/overview.ru.md)
- [Трек FastAPI](../../../fastapi/overview.ru.md)

## Источники

- [Applications: initialization process](https://docs.djangoproject.com/en/6.1/ref/applications/#how-applications-are-loaded)
- [Settings reference](https://docs.djangoproject.com/en/6.1/ref/settings/)
- [django-admin and manage.py](https://docs.djangoproject.com/en/6.1/ref/django-admin/)
