---
title: "08 · Миграции Alembic"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 08-alembic
part: 2
levels: [1, 2, 3, 4]
tags: [sqlalchemy, alembic, migrations, schema-evolution, zero-downtime]
versions: "Alembic 1.20, SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Миграции Alembic

🌐 **Русский** · [English](overview.en.md)

> Alembic хранит историю схемы базы как цепочку файлов Python. Каждый файл умеет перейти к новой версии и вернуться назад.

## Коротко

Модуль ведёт таблицу `tea` от первой ревизии до слияния веток: автогенерация, столбец для заполненной таблицы, переименование без потери данных, индекс без остановки записи.

## Ключевые идеи

- Ревизия знает предыдущую: получается цепочка от `base` до `head`.
- Номер текущей версии лежит в самой базе, в таблице `alembic_version`.
- Автогенерация сравнивает модели с базой и пишет черновик, который читает человек.
- Переименование она видит как удаление и добавление.
- Обновление без простоя делается несколькими выпусками.

## Минимальный пример

```bash
alembic init migrations                          # once per project
alembic revision --autogenerate -m "create tea"  # a draft from the models
alembic upgrade head                             # apply
alembic downgrade -1                             # go one step back
```

Полный пример с настройкой — в [базовой теории](basics.ru.md).

## Когда использовать и когда нет

| Задача | Решение |
|---|---|
| приложение на SQLAlchemy | Alembic |
| одноразовый скрипт или тест | `create_all()` |
| Django | его собственные миграции |
| общая база нескольких языков | инструмент на SQL: Flyway, goose |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ревизии, автогенерация, обновление и откат |
| [2. Продвинутая теория](advanced.ru.md) | PostgreSQL, переименование, индекс без блокировки, данные |
| [3. Экспертная теория](expert.ru.md) | ветки, тесты миграций, выпуск без простоя, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 08-alembic level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 08-alembic level 6` |

## Связанные материалы

- [Отображение ORM](../03-orm-mapping/overview.ru.md)
- [Модели и миграции Django](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [Миграции EF Core](../../../entity-framework-core/modules/06-migrations/overview.ru.md)
- [Миграции в рабочей среде](../../../entity-framework-core/modules/18-migrations-in-production/overview.ru.md)
- [Миграции в Rust](../../../rust-databases/modules/04-migrations/overview.ru.md)
- [07 · Миграции (Go databases)](../../../go-databases/modules/07-migrations/overview.ru.md)
