---
title: "Резервные копии: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Резервные копии: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы PostgreSQL](../01-postgresql-basics/basics.ru.md) · **Время:** ~2 ч

## Зачем это нужно

Диск ломается, миграция удаляет не то, приложение портит данные. [Реплика](../11-replication/basics.ru.md) повторяет ошибку, а резервная копия (backup) позволяет вернуться назад. Копия, из которой ни разу не восстанавливались, — это предположение.

| Вид | Инструмент | Что копирует | Восстановление |
|---|---|---|---|
| Логическая | `pg_dump` | одну базу в виде объектов и данных | выборочно, в другую версию |
| Физическая | `pg_basebackup` | весь кластер файлами | целиком, та же мажорная версия |
| Непрерывная | физическая + архив WAL | кластер и все изменения | на любой момент времени |

## Первый дамп

Внутри контейнера (`docker exec -it learn-postgres sh`):

```bash
createdb -U postgres shop
psql -U postgres -d shop -c "CREATE TABLE c (id int PRIMARY KEY, name text);
  CREATE TABLE o (id int PRIMARY KEY, c int REFERENCES c);
  INSERT INTO c VALUES (1,'a'),(2,'b'); INSERT INTO o VALUES (1,1)"

pg_dump -U postgres -d shop -f /tmp/shop.sql        # plain SQL
pg_dump -U postgres -Fc -d shop -f /tmp/shop.dump   # custom format

createdb -U postgres restored
pg_restore -U postgres -d restored /tmp/shop.dump
psql -U postgres -d restored -c "SELECT count(*) FROM c"
```

```text
 count
-------
     2
```

Обычный SQL восстанавливают `psql`, остальные форматы — `pg_restore`:

```bash
createdb -U postgres restored_sql
psql -U postgres -d restored_sql -X -v ON_ERROR_STOP=1 --single-transaction -f /tmp/shop.sql
```

`ON_ERROR_STOP` останавливает на первой ошибке, `--single-transaction` не оставляет половину результата.

Дамп — это согласованный снимок на момент старта: он не блокирует чтение и запись, но мешает операциям с исключительной блокировкой, например многим формам `ALTER TABLE`.

## Что не попадает в дамп

`pg_dump` копирует **одну базу**. Роли и табличные пространства общие для кластера:

```bash
pg_dumpall -U postgres --globals-only -f /tmp/globals.sql
```

Этот файл содержит хэши паролей — храните его как секрет. Статистики планировщика в дампе нет: после восстановления выполните `ANALYZE`.

## Ошибки новичка

- ❌ Считать реплику копией → ✅ отдельные копии.
- ❌ Копия на том же диске → ✅ другое хранилище.
- ❌ Не проверять восстановление → ✅ регулярные тестовые восстановления.
- ❌ Копировать каталог данных работающего сервера через `cp` → ✅ `pg_basebackup`.

## Связанные материалы

- [Репликация](../11-replication/overview.ru.md)
- [Мультирегион и восстановление](../../../system-design/modules/16-multi-region-and-dr/overview.ru.md)

## Источники

- [SQL Dump](https://www.postgresql.org/docs/17/backup-dump.html)
- [pg_dump](https://www.postgresql.org/docs/17/app-pgdump.html)
