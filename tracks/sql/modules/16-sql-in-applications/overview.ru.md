---
title: "SQL в приложениях"
lang: ru
track: sql
kind: module
doc: overview
slug: 16-sql-in-applications
part: 3
levels: [1, 2, 3, 4]
tags: [sql-injection, parameterized-queries, prepared-statements, n-plus-one, migrations, connection-pooling, transactions, keyset-pagination, idempotency, orm]
versions: "PostgreSQL 17.5, Python 3.14 (sqlite3), SQL:2023"
status: draft
updated: 2026-12-15
---

# SQL в приложениях

🌐 **Русский** · [English](overview.en.md)

## Коротко

Приложение собирает SQL из внешних значений. Параметризованные запросы защищают от инъекций, транзакции задают границы бизнес-операций, N+1 и OFFSET-пагинация ломают производительность, а миграции и пул соединений обеспечивают эксплуатацию. Модуль показывает эти приёмы на запускаемых примерах Python (sqlite3) и PostgreSQL.

## Ключевые идеи

- Значения — только параметрами; идентификаторы — только из белого списка.
- Транзакция = бизнес-операция: короткая, без сетевых вызовов внутри.
- Идемпотентность через уникальный ключ и `ON CONFLICT`.
- N+1: считайте запросы на запрос приложения.
- Пул соединений ограничен `max_connections` сервера.
- Keyset-пагинация вместо большого `OFFSET`.
- Миграции: версии, expand → backfill → contract, идемпотентность.

## Минимальный пример

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.execute("CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT)")
conn.execute("INSERT INTO users (name) VALUES (?)", ("x' OR '1'='1",))   # a value, not SQL
print(conn.execute("SELECT name FROM users WHERE name = ?", ("x' OR '1'='1",)).fetchall())
```

```text
[("x' OR '1'='1",)]
```

## Когда применять, а когда нет

- ✅ Любой код, который отправляет значения пользователя в базу.
- ✅ При ревью доступа к данным и перед выкладкой миграций.
- ❌ Конкатенация значений в SQL «потому что это внутренние данные».
- ❌ Длинные транзакции с вызовами внешних сервисов внутри.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | инъекции, параметры, белый список, подготовленные запросы |
| [2. Продвинутая](advanced.ru.md) | транзакции в коде, идемпотентность, N+1, пул соединений |
| [3. Экспертная](expert.ru.md) | generic и custom планы, keyset-пагинация, миграции, ORM |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: диалекты SQL](../15-dialects/overview.ru.md)
- [Транзакции и изоляция](../12-transactions-and-isolation/overview.ru.md)
- [Индексы](../10-indexes/overview.ru.md)
- [Инъекции (application-security)](../../../application-security/modules/02-injection/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Внутреннее устройство баз данных](../../../databases-internals/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [PL/SQL: курсоры](../../../plsql/modules/03-cursors/overview.ru.md)
- [01 · database/sql (Go databases)](../../../go-databases/modules/01-database-sql/overview.ru.md)
