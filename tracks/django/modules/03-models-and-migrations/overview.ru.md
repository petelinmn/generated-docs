---
title: "03 · Модели и миграции"
lang: ru
track: django
kind: module
doc: overview
slug: 03-models-and-migrations
part: 1
levels: [1, 2, 3, 4]
tags: [django, orm, models, migrations, database]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Модели и миграции

🌐 **Русский** · [English](overview.en.md)

> Модель — класс Python, соответствующий таблице. Миграции переводят изменения моделей в изменения схемы и хранят их историю.

## Коротко

Модуль переносит каталог из словаря в базу: поля и связи, `makemigrations` и `migrate`, создание и выборка объектов, ограничения на уровне базы и различие между `save()` и валидацией.

## Ключевые идеи

- Класс — таблица, объект — строка, атрибут — столбец.
- `ForeignKey` требует `on_delete`: что делать со ссылающимися строками.
- `makemigrations` пишет файл миграции, `migrate` применяет.
- `save()` не проверяет поля; проверку делает `full_clean()` и ограничения базы.
- Файлы миграций коммитятся вместе с кодом.

## Минимальный пример

```python
import django
from django.conf import settings

settings.configure(
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
)
django.setup()

from django.db import connection, models


class Tea(models.Model):
    name = models.CharField(max_length=50)

    class Meta:
        app_label = "shop"


with connection.schema_editor() as editor:
    editor.create_model(Tea)

Tea.objects.create(name="Sencha")
print(Tea.objects.values_list("id", "name"))
```

```text
<QuerySet [(1, 'Sencha')]>
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Обычные таблицы приложения | модели и миграции Django |
| База уже существует и ей управляет другая команда | модели с `managed = False` |
| Сложные аналитические запросы | `QuerySet`, при необходимости SQL |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | поля, связи, `makemigrations`, `migrate`, первые запросы |
| [2. Продвинутая теория](advanced.ru.md) | `on_delete`, ограничения, `Meta`, миграции данных, валидация |
| [3. Экспертная теория](expert.ru.md) | справочник, наследование моделей, состояние миграций, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 03-models-and-migrations level 5` |
| 6. Тесты | пока не создан — `/learn django 03-models-and-migrations level 6` |

## Связанные материалы

- [01 · Проект и приложения](../01-project-and-apps/overview.ru.md)
- [02 · Представления, URL, шаблоны](../02-views-urls-templates/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Трек SQLAlchemy](../../../sqlalchemy/overview.ru.md)
- [03 · Отображение ORM (SQLAlchemy)](../../../sqlalchemy/modules/03-orm-mapping/overview.ru.md)
- [13 · Развёртывание (Django)](../13-deployment/overview.ru.md)
- [08 · Миграции Alembic (SQLAlchemy)](../../../sqlalchemy/modules/08-alembic/overview.ru.md)
