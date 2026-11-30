---
title: "pgAdmin: продвинутая теория"
lang: ru
track: postgresql
kind: library
doc: advanced
slug: pgadmin
part: 1
tags: [pgadmin,gui,administration]
versions: "pgAdmin 4 9.19, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pgAdmin: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Планы запросов

В Query Tool есть Explain и Explain Analyze: план показывается на вкладках Graphical, Analysis и Statistics; Explain Analyze запускается и клавишами `Shift+F7`. Explain Analyze **выполняет** запрос — см. [EXPLAIN](../../modules/09-performance-explain/overview.ru.md).

«Execute script» выполняет весь текст или выделение, «Execute query» — оператор под курсором. Перепутав их, можно выполнить больше, чем хотели.

## Резервные копии

Диалог Backup вызывает `pg_dump`: форматы Custom, Tar, Plain, Directory, выбор секций и объектов. Задача выполняется в фоне и видна на вкладке Processes. В серверном режиме файл копии попадает в хранилище пользователя на сервере pgAdmin (в контейнере — `/var/lib/pgadmin/storage/`). Диалог Restore восстанавливает такие копии; есть опции Clean before restore и Single transaction. Смысл опций — в [pg_dump](../pg-dump/overview.ru.md).

## Импорт и экспорт

Import/Export Data поддерживает `csv`, `text` и `binary`: заголовок, разделитель, строку `NULL`, список столбцов.

## ERD

ERD Tool строит диаграмму базы, схемы или таблицы и умеет генерировать SQL. Проверяйте сгенерированный SQL перед выполнением, особенно если включено добавление `DROP TABLE`.

## Частые ошибки

- ❌ Менять production мышью без следа → ✅ [миграции](../../recipes/schema-migrations/overview.ru.md).
- ❌ Работать под суперпользователем → ✅ роль с нужными правами.

## Источники

- [Backup Dialog](https://www.pgadmin.org/docs/pgadmin4/latest/backup_dialog.html)
- [Restore Dialog](https://www.pgadmin.org/docs/pgadmin4/latest/restore_dialog.html)
- [Import/Export data](https://www.pgadmin.org/docs/pgadmin4/latest/import_export_data.html)
- [ERD Tool](https://www.pgadmin.org/docs/pgadmin4/latest/erd_tool.html)
