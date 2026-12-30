---
title: "01 · Проект и приложения: продвинутая теория"
lang: ru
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

# 01 · Проект и приложения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Приложение изнутри: AppConfig

Каждое приложение описывается подклассом `AppConfig`. `name` — путь импорта пакета, `label` — короткое уникальное имя (из него строятся имена таблиц и ссылки вида `"catalog.Product"`), `verbose_name` — название в админке. Метод `ready()` вызывается один раз, когда загружены все приложения: в нём подключают сигналы и регистрируют проверки.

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

Запросы к базе в `ready()` не выполняют: метод срабатывает и при `migrate`, когда таблиц ещё может не быть.

## Маршруты с пространствами имён

`include` с кортежем `(patterns, "name")` или переменная `app_name` в `urls.py` приложения задают **пространство имён**. Тогда два приложения могут иметь маршрут `detail` без конфликта, а адрес строится по имени, а не пишется строкой.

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

`reverse` идёт от имени к пути, `resolve` — от пути к представлению. В шаблонах то же делает тег `{% url 'catalog:detail' 7 %}`.

## Настройки для разных окружений

Два распространённых способа:

| Способ | Как | Когда |
|---|---|---|
| Переменные окружения | один `settings.py` читает `os.environ` | контейнеры, 12-factor |
| Несколько модулей | `settings/base.py`, `dev.py`, `prod.py`; выбор через `DJANGO_SETTINGS_MODULE` | окружения сильно различаются |

Значения из окружения — всегда строки, и это частая ошибка:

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

Отсутствие обязательной переменной должно останавливать запуск понятной ошибкой, а не подставлять значение «для разработки».

## Свои команды управления

Команда — модуль `приложение/management/commands/имя.py` с классом `Command`. Так оформляют разовые и периодические задачи: импорт товаров, пересчёт остатков. Им доступны ORM и настройки.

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

Вызов из кода (так команды и тестируют):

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

- Вывод идёт через `self.stdout`, а не `print`: тогда его можно перехватить.
- `CommandError` из командной строки даёт сообщение без traceback и ненулевой код возврата.

## Проверки проекта

| Команда | Что делает |
|---|---|
| `manage.py check` | статические проверки моделей, настроек, URL |
| `manage.py check --deploy` | дополнительные проверки безопасности для production |
| `manage.py diffsettings` | настройки, отличающиеся от значений по умолчанию |
| `manage.py shell` | интерактивная консоль с настроенным Django |

`check --deploy` запускают в CI с production-настройками.

## Типичные ошибки

- Бизнес-логика в `settings.py` и импорт моделей из него — настройки грузятся раньше приложений.
- Два приложения с одинаковым `label` — запуск падает с `ImproperlyConfigured`.
- Один гигантский app `main` на весь проект — делите по предметным областям.

## Связанные материалы

- [Веб-API на Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.ru.md)
- [Модули и пакеты Python](../../../python/modules/04-modules-and-packages/overview.ru.md)
- [Трек FastAPI](../../../fastapi/overview.ru.md)

## Источники

- [Applications](https://docs.djangoproject.com/en/6.1/ref/applications/)
- [URL dispatcher](https://docs.djangoproject.com/en/6.1/topics/http/urls/)
- [Custom management commands](https://docs.djangoproject.com/en/6.1/howto/custom-management-commands/)
- [Deployment checklist](https://docs.djangoproject.com/en/6.1/howto/deployment/checklist/)
