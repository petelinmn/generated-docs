---
title: "07 · Миграции"
lang: ru
track: go-databases
kind: module
doc: overview
slug: 07-migrations
part: 2
levels: [1, 2, 3, 4]
tags: [go, postgresql, migrations, zero-downtime, schema]
versions: "Go 1.27, goose 3.30, golang-migrate 4.20, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Миграции

🌐 **Русский** · [English](overview.en.md)

> Миграция — файл с изменением схемы, который применяется ко всем базам одинаково и ровно один раз.

## Коротко

Модуль ведёт схему базы лавки файлами SQL: goose и golang-migrate, запуск из программы, изменения без остановки продаж.

## Ключевые идеи

- Файлы идут по порядку и хранятся в Git рядом с кодом.
- Применённую миграцию не правят: пишут следующую.
- Старая и новая версии программы какое-то время работают с одной схемой.
- `ALTER TABLE` может ждать чужую транзакцию, а за ним встают все.
- Большие данные переносят порциями.

## Минимальный пример

```sql
-- +goose Up
CREATE TABLE teas (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name  text NOT NULL UNIQUE,
    price int  NOT NULL CHECK (price > 0)
);

-- +goose Down
DROP TABLE teas;
```

```bash
export GOOSE_DRIVER=postgres GOOSE_MIGRATION_DIR=migrations
export GOOSE_DBSTRING="postgres://postgres:postgres@127.0.0.1:55432/migrate_cli"
goose up
goose status
goose down
```

```text
OK   00001_create_teas.sql (5ms)
OK   00002_add_origin.sql (5ms)
goose: successfully migrated database to version: 2
    Applied At                  Migration
    =======================================
    Thu Dec 31 12:00:00 2026 -- 00001_create_teas.sql
    Thu Dec 31 12:00:00 2026 -- 00002_add_origin.sql
OK   00002_add_origin.sql (5ms)
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| сервис на Go, SQL руками | goose или golang-migrate |
| схема описана целиком, разницу ищет программа | Atlas |
| таблицы создаёт [GORM](../06-gorm/overview.ru.md) | `AutoMigrate` для пробы, миграции для работы |
| временная база теста | тот же набор миграций |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | goose, файлы, запуск из программы |
| [2. Продвинутая теория](advanced.ru.md) | блокировки, расширить и сузить, перенос данных |
| [3. Экспертная теория](expert.ru.md) | опасные изменения, миграции на Go, права, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-databases 07-migrations level 5` |
| 6. Тесты | пока не создан — `/learn go-databases 07-migrations level 6` |

## Связанные материалы

- [Транзакции](../04-transactions/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Alembic](../../../sqlalchemy/modules/08-alembic/overview.ru.md)
- [Миграции в Rust](../../../rust-databases/modules/04-migrations/overview.ru.md)
