---
title: "SQLAlchemy"
lang: ru
track: postgresql
kind: library
doc: overview
slug: sqlalchemy
part: 2
levels: [1, 2, 3, 4]
tags: [sqlalchemy,orm,python,n-plus-one,unit-of-work]
versions: "SQLAlchemy 2.1.9, psycopg 3.3.9, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# SQLAlchemy

🌐 **Русский** · [English](overview.en.md)

## Коротко

SQLAlchemy — SQL-инструментарий и ORM для Python. ORM даёт объекты и единицу работы, Core — явные запросы.

## Ключевые идеи

- Модели объявляются через `DeclarativeBase` и `Mapped`.
- Сессия — единица работы на один запрос.
- Следите за N+1: выбирайте стратегию загрузки.
- После `commit` объекты устаревают; после ошибки нужен `rollback`.
- Схему меняют миграциями.

## Минимальный пример

```python
import os
from sqlalchemy import create_engine, text

engine = create_engine(os.environ["DATABASE_URL"])
with engine.connect() as c:
    print(c.execute(text("select :x + 1"), {"x": 1}).scalar())
```

## Когда применять, а когда нет

- ✅ Приложение с доменной моделью и множеством связей.
- ❌ Пара аналитических запросов — достаточно драйвера.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модели, сессия, запросы |
| [2. Продвинутая теория](advanced.ru.md) | N+1, состояния объектов, ошибки, upsert |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql sqlalchemy level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql sqlalchemy level 6` |

## Связанные материалы

- Пререквизиты: [psycopg](../psycopg/overview.ru.md), [соединения таблиц](../../modules/04-joins-and-subqueries/overview.ru.md)
- Дальше: [миграции схемы](../../recipes/schema-migrations/overview.ru.md)
- То же в других треках: [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
