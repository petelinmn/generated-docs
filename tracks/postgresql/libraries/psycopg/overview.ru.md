---
title: "psycopg"
lang: ru
track: postgresql
kind: library
doc: overview
slug: psycopg
part: 1
levels: [1, 2, 3, 4]
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psycopg

🌐 **Русский** · [English](overview.en.md)

## Коротко

psycopg 3 — драйвер PostgreSQL для Python с параметризованными запросами, транзакциями, `COPY`, пулом и asyncio.

## Ключевые идеи

- Значения — параметрами `%s`, имена — `sql.Identifier`.
- `with` соединения фиксирует или откатывает и закрывает.
- После ошибки транзакцию нужно откатить; вложенный блок — savepoint.
- Большие объёмы: `COPY` и серверный курсор.
- Веб-приложению нужен пул.

## Минимальный пример

```python
import os, psycopg

with psycopg.connect(os.environ["DATABASE_URL"]) as conn:
    print(conn.execute("SELECT %s::int + %s::int", (2, 3)).fetchone())
```

## Когда применять, а когда нет

- ✅ Прямая работа с SQL из Python.
- ❌ Если нужна объектная модель — добавьте SQLAlchemy.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | установка, запросы, параметры, строки |
| [2. Продвинутая теория](advanced.ru.md) | транзакции, `COPY`, курсоры, пул |
| [3. Экспертная теория](expert.ru.md) | справочник, async, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql psycopg level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql psycopg level 6` |

## Связанные материалы

- Пререквизиты: [SQL-запросы](../../modules/02-sql-queries/overview.ru.md), [транзакции](../../modules/06-transactions/overview.ru.md)
- Дальше: [SQLAlchemy](../sqlalchemy/overview.ru.md)
- То же в других треках: [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
