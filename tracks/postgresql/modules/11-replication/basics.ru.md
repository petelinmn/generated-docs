---
title: "Репликация: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 11-replication
part: 3
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Репликация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы PostgreSQL](../01-postgresql-basics/basics.ru.md), [транзакции](../06-transactions/basics.ru.md) · **Время:** ~3 ч

## Зачем это нужно

Один сервер — одна точка отказа. Репликация держит копию данных на другом сервере: для замены при аварии, для чтения и для переноса данных между кластерами.

Основа — журнал предзаписи (write-ahead log, WAL): каждое изменение сначала записывается в журнал, потом в файлы таблиц. Передав журнал другому серверу и применив его, получают копию.

| | Физическая (streaming) | Логическая (logical) |
|---|---|---|
| Что передаётся | байтовые изменения WAL | изменения строк таблиц |
| Что копируется | весь кластер | выбранные таблицы |
| Реплика | только чтение | обычный сервер с записью |
| Версии | одна мажорная | могут различаться |

## Стенд

Два контейнера в одной сети: `pri` (primary) и `sby` (standby). Пароли — только для одноразового стенда.

```bash
docker network create pgnet
docker run -d --name pri --network pgnet -e POSTGRES_PASSWORD=learn postgres:17-alpine -c wal_level=logical
docker exec pri psql -U postgres -c "CREATE ROLE replicator WITH REPLICATION LOGIN PASSWORD 'repl'"
docker exec pri sh -c "echo 'host replication replicator all scram-sha-256' >> /var/lib/postgresql/data/pg_hba.conf"
docker exec pri psql -U postgres -c "SELECT pg_reload_conf()"

docker run -d --name sby --network pgnet -e PGPASSWORD=repl --user postgres --entrypoint sh postgres:17-alpine -c \
  'test -s /tmp/data/PG_VERSION || pg_basebackup -h pri -U replicator -D /tmp/data -R -X stream -C -S standby1
   chmod 700 /tmp/data && exec postgres -D /tmp/data'
```

В Git Bash на Windows пути вида `/var/lib/...` вне кавычек переписываются в пути Windows; используйте PowerShell или WSL.

`pg_basebackup` снимает копию кластера. Флаги: `-R` создаёт файл `standby.signal` и записывает `primary_conninfo`, `-X stream` передаёт WAL вместе с копией, `-C -S standby1` создаёт слот репликации (replication slot).

## Первая репликация

На primary (`docker exec -it pri psql -U postgres`):

```sql
CREATE TABLE t (id int PRIMARY KEY, v text);
INSERT INTO t VALUES (1, 'a');
SELECT application_name, state, sync_state FROM pg_stat_replication;
```

```text
 application_name |   state   | sync_state
------------------+-----------+------------
 walreceiver      | streaming | async
```

На standby (`docker exec -it sby psql -U postgres`):

```sql
SELECT * FROM t;
SELECT pg_is_in_recovery();
INSERT INTO t VALUES (2, 'b');
```

```text
 id | v
----+---
  1 | a

 pg_is_in_recovery
-------------------
 t

ERROR:  cannot execute INSERT in a read-only transaction
```

Standby принимает запросы на чтение (hot standby, `hot_standby = on` по умолчанию). По умолчанию репликация **асинхронная**: primary подтверждает `COMMIT`, не дожидаясь реплики, поэтому последние транзакции при аварии могут потеряться.

## Репликация — не резервная копия

`DROP TABLE` и ошибочный `UPDATE` повторятся на реплике за миллисекунды. Для восстановления нужны [резервные копии](../../overview.ru.md#часть-3-темы-для-опытных).

## Ошибки новичка

- ❌ Считать реплику бэкапом → ✅ отдельные копии и проверка восстановления.
- ❌ Читать с реплики сразу после записи → ✅ она может отставать.
- ❌ Оставить слот без потребителя → ✅ он копит WAL, пока не кончится диск.

## Связанные материалы

- [Репликация и секционирование: system design](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Транзакции](../06-transactions/overview.ru.md)

## Источники

- [Log-Shipping Standby Servers](https://www.postgresql.org/docs/17/warm-standby.html)
- [pg_basebackup](https://www.postgresql.org/docs/17/app-pgbasebackup.html)
