---
title: "Резервные копии: продвинутая теория"
lang: ru
track: postgresql
kind: module
doc: advanced
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Резервные копии: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Продолжаем в той же базе `shop` из [базовой теории](basics.ru.md).

## Выборочное восстановление

Архив содержит оглавление, его можно посмотреть и восстановить часть:

```bash
pg_restore -l /tmp/shop.dump
createdb -U postgres only_c
pg_restore -U postgres -d only_c -t c /tmp/shop.dump
psql -U postgres -d only_c -c '\d c'
```

```text
                 Table "public.c"
 Column |  Type   | Collation | Nullable | Default
--------+---------+-----------+----------+---------
 id     | integer |           | not null |
 name   | text    |           |          |
```

Первичного ключа нет: `-t` не подтягивает индексы, ограничения и зависимости. Для части объектов редактируйте список (`-l` в файл, затем `-L файл`).

Повторное восстановление поверх существующих объектов даёт ошибки `relation "c" already exists`. Заменить объекты можно так:

```bash
pg_restore -U postgres -d restored --clean --if-exists /tmp/shop.dump
```

## Параллельность

Параллельный дамп умеет только формат каталога (directory):

```bash
pg_dump -U postgres -Fd -j 2 -d shop -f /tmp/shopdir
pg_dump -U postgres -Fc -j 2 -d shop -f /tmp/x
```

```text
pg_dump: error: parallel backup only supported by the directory format
```

`pg_restore -j` работает и с custom, и с directory.

## Физическая копия

```bash
pg_basebackup -U postgres -D /tmp/base -X stream -c fast
pg_verifybackup /tmp/base
```

```text
backup successfully verified
```

`-X stream` кладёт в копию WAL, нужный для согласованности; `-c fast` не ждёт плановой контрольной точки. `pg_verifybackup` сверяет файлы с манифестом, но не заменяет пробный запуск.

## Архивирование WAL

Без архива физическая копия возвращает только момент её снятия.

```bash
mkdir /tmp/arch
psql -U postgres -c "ALTER SYSTEM SET archive_mode = on"
psql -U postgres -c "ALTER SYSTEM SET archive_command = 'test ! -f /tmp/arch/%f && cp %p /tmp/arch/%f'"
# restart the server (docker restart learn-postgres): archive_mode needs it
```

`archive_command` обязан возвращать ноль **только** при успехе и не перезаписывать существующий файл. `/tmp` — только для стенда: настоящий архив лежит в отдельном хранилище. Проверка:

```sql
SELECT archived_count > 0 AS ok, failed_count FROM pg_stat_archiver;
```

## Восстановление на момент времени

Point-in-time recovery (PITR): берём физическую копию и проигрываем архив до нужной точки. Подготовим «аварию»:

```bash
rm -rf /tmp/base
pg_basebackup -U postgres -D /tmp/base -X stream -c fast
psql -U postgres -d shop -c "INSERT INTO c VALUES (3,'before')"
psql -U postgres -d shop -c "SELECT pg_create_restore_point('before_drop')"
psql -U postgres -d shop -c "DROP TABLE o"
psql -U postgres -d shop -c "SELECT pg_switch_wal()"

cp -r /tmp/base /tmp/restore && chmod 700 /tmp/restore
cat >> /tmp/restore/postgresql.auto.conf <<'EOF'
restore_command = 'cp /tmp/arch/%f %p'
recovery_target_name = 'before_drop'
recovery_target_action = 'promote'
archive_mode = off
port = 5433
EOF
touch /tmp/restore/recovery.signal
pg_ctl -D /tmp/restore -l /tmp/restore.log -w start
psql -U postgres -p 5433 -d shop -c "SELECT * FROM c ORDER BY id" -c "SELECT count(*) FROM o"
```

Команды выполняются от пользователя `postgres` (`docker exec -it -u postgres learn-postgres sh`).

```text
 id |  name
----+--------
  1 | a
  2 | b
  3 | before

 count
-------
     1
```

Таблица `o` вернулась, а строка, добавленная до точки восстановления, на месте. В логе — `recovery stopping at restore point "before_drop"`. `archive_mode = off` не даёт копии писать в тот же архив.

## Лучшие практики

- Задайте RPO (сколько данных можно потерять) и RTO (сколько восстанавливаться) и проверяйте их замером.
- Храните копии отдельно, шифруйте и контролируйте срок хранения.
- Следите за `pg_stat_archiver`: неуспешный архив копит WAL на сервере до заполнения диска.
- Автоматизируйте пробное восстановление.

## Частые ошибки

- ❌ `archive_command`, всегда возвращающий успех → ✅ он рвёт цепочку WAL незаметно.
- ❌ Восстановить без ролей → ✅ сначала `globals.sql`.
- ❌ Не выполнить `ANALYZE` → ✅ иначе планы будут плохими.

## Связанные материалы

- [Репликация и WAL](../11-replication/overview.ru.md)
- [Хранение объектов](../../../system-design/modules/04-data-storage/overview.ru.md)

## Источники

- [Continuous Archiving and PITR](https://www.postgresql.org/docs/17/continuous-archiving.html)
- [pg_restore](https://www.postgresql.org/docs/17/app-pgrestore.html)
- [pg_verifybackup](https://www.postgresql.org/docs/17/app-pgverifybackup.html)
