---
title: "Инъекции"
lang: ru
track: application-security
kind: module
doc: overview
slug: 02-injection
part: 1
levels: [1, 2, 3, 4]
tags: [security, application-security, injection, sql-injection, command-injection, ssti]
versions: ".NET 11, EF Core 10, Python 3.14"
status: draft
updated: 2026-12-14
---

# Инъекции

🌐 **Русский** · [English](overview.en.md)

## Коротко

Инъекция происходит, когда данные пользователя попадают в строку, которую потом кто-то разбирает как язык: SQL, командную оболочку, шаблон, выражение. Данные становятся частью команды. Главная защита — не склеивать: передавать команду и значения раздельно.

## Ключевые идеи

- Проблема не в «плохих символах», а в смешении кода и данных.
- Параметризованный запрос передаёт значения отдельно от текста SQL.
- Имена таблиц и столбцов параметрами не передать: нужен разрешающий список.
- Запускай программы без оболочки, передавая аргументы списком.
- Значение, начинающееся с дефиса, может стать опцией программы.
- Пользовательский ввод не должен быть шаблоном, выражением или кодом.
- Данные из своей базы тоже могут быть враждебными.

## Минимальный пример

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.executescript("CREATE TABLE users(name TEXT); INSERT INTO users VALUES ('alice'),('bob');")
evil = "' OR 1=1 --"
print(db.execute(f"SELECT name FROM users WHERE name = '{evil}'").fetchall())
print(db.execute("SELECT name FROM users WHERE name = ?", (evil,)).fetchall())
```

```text
[('alice',), ('bob',)]
[]
```

## Когда применять, а когда нет

- ✅ Параметры или ORM для любого значения в запросе.
- ✅ Библиотека вместо запуска внешней программы, где это возможно.
- ❌ Самодельное экранирование, когда есть параметризованный интерфейс.
- ❌ `eval` для разбора пользовательских данных.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | SQL-инъекция, параметры, внедрение команд |
| [2. Продвинутая теория](advanced.ru.md) | ORDER BY, LIKE, IN, EF Core, аргументы, шаблоны, логи, CSV |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 02-injection level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 02-injection level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы и модель угроз](../01-security-basics/overview.ru.md)
- Дальше: [03 · XSS](../03-xss/overview.ru.md)
- Права в базе данных: [PostgreSQL](../../../postgresql/modules/13-security/overview.ru.md), [SQL Server](../../../mssql/modules/13-security/overview.ru.md)
- Параметризованные запросы в приложениях: [SQL в приложениях](../../../sql/modules/16-sql-in-applications/overview.ru.md)
- [Prompt injection](../../../llm/modules/16-security/overview.ru.md)
