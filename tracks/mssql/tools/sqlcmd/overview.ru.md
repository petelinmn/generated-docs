---
title: "sqlcmd"
lang: ru
track: mssql
kind: library
doc: overview
slug: sqlcmd
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,sqlcmd,cli,scripting]
versions: "sqlcmd (ODBC) 18.6, SQL Server 2022"
status: draft
updated: 2026-12-01
---

# sqlcmd

🌐 **Русский** · [English](overview.en.md)

## Коротко

Консольный клиент SQL Server для запросов и скриптов.

## Ключевые идеи

- `-b` для автоматизации.
- `GO` разделяет пакеты.
- Два варианта инструмента различаются.

## Минимальный пример

```bash
sqlcmd -C -S localhost -U sa -Q "SELECT @@VERSION"
```

## Когда применять, а когда нет

- ✅ Скрипты и контейнеры.
- ❌ Наглядный разбор планов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запуск и ключи |
| [2. Продвинутая теория](advanced.ru.md) | скрипты, коды возврата |
| [3. Экспертная теория](expert.ru.md) | подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql sqlcmd level 6` |

## Связанные материалы

- Рядом: [SSMS](../ssms/overview.ru.md)
- Пререквизиты: [основы](../../modules/01-mssql-basics/overview.ru.md)
- [clickhouse-client — консольный клиент ClickHouse](../../../clickhouse/tools/clickhouse-client/overview.ru.md)
Аналог для Redis: [redis-cli](../../../redis/tools/redis-cli/overview.ru.md).
