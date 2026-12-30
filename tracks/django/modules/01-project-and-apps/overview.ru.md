---
title: "01 · Проект и приложения"
lang: ru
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

# 01 · Проект и приложения

🌐 **Русский** · [English](overview.en.md)

> Django-проект состоит из настроек и маршрутов, а функциональность живёт в приложениях — обычных пакетах Python, перечисленных в `INSTALLED_APPS`.

## Коротко

Модуль показывает, что создают `startproject` и `startapp`, где задаются настройки и как запрос доходит от URL до функции-представления. Это основа: дальше в те же приложения добавляются модели, шаблоны и формы.

## Ключевые идеи

- **Проект** — настройки и корневые маршруты; **приложение** — пакет с одной областью задач.
- `manage.py` и `django-admin` запускают одни и те же команды; `manage.py` заранее указывает модуль настроек.
- Запрос проходит middleware, сопоставляется с `urlpatterns` и попадает в представление.
- Настройки читаются лениво через `django.conf.settings`.
- Вне `manage.py` перед работой с Django нужен `django.setup()`.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Сайт или внутренняя система с базой и админкой | Django |
| Только JSON API без админки и шаблонов | [FastAPI](../../../fastapi/overview.ru.md) или Django REST framework |
| Маленький скрипт с одним эндпоинтом | микрофреймворк или [`http.server`](https://docs.python.org/3/library/http.server.html) для опытов |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | проект, приложения, настройки, путь запроса |
| [2. Продвинутая теория](advanced.ru.md) | `AppConfig`, `include`, настройки по окружениям, свои команды |
| [3. Экспертная теория](expert.ru.md) | запуск Django, реестр приложений, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 01-project-and-apps level 5` |
| 6. Тесты | пока не создан — `/learn django 01-project-and-apps level 6` |

## Связанные материалы

- [Веб-API на Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.ru.md)
- [Модули и пакеты Python](../../../python/modules/04-modules-and-packages/overview.ru.md)
- [Трек FastAPI](../../../fastapi/overview.ru.md)
- [01 · Первое API (FastAPI)](../../../fastapi/modules/01-first-api/overview.ru.md)
