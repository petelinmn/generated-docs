---
title: "psql"
lang: ru
track: postgresql
kind: library
doc: overview
slug: psql
part: 1
levels: [1, 2, 3, 4]
tags: [psql,cli,scripting]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psql

🌐 **Русский** · [English](overview.en.md)

## Коротко

`psql` — консольный клиент PostgreSQL для интерактивной работы и скриптов.

## Ключевые идеи

- Мета-команды `\d`, `\x`, `\copy` выполняет клиент.
- В автоматизации: `-X -v ON_ERROR_STOP=1`.
- Переменные: `:'литерал'` и `:"идентификатор"`.

## Минимальный пример

```bash
psql -c "select version()"
```

## Когда применять, а когда нет

- ✅ Администрирование, отладка, скрипты.
- ❌ Прикладная логика — используйте драйвер.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | подключение, мета-команды |
| [2. Продвинутая теория](advanced.ru.md) | скрипты, переменные, `\copy` |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql psql level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql psql level 6` |

## Связанные материалы

- Пререквизиты: [основы](../../modules/01-postgresql-basics/overview.ru.md)
- Дальше: [pg_dump](../pg-dump/overview.ru.md)
- [clickhouse-client — консольный клиент ClickHouse](../../../clickhouse/tools/clickhouse-client/overview.ru.md)
Аналог для Redis: [redis-cli](../../../redis/tools/redis-cli/overview.ru.md).
