---
title: "Репликация: продвинутая теория"
lang: ru
track: postgresql
kind: module
doc: advanced
slug: 11-replication
part: 3
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Репликация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Стенд — из [базовой теории](basics.ru.md).

## Отставание

LSN (log sequence number) — позиция в WAL. Разница позиций показывает отставание. Приостановим применение на standby:

```sql
-- standby
SELECT pg_wal_replay_pause();
-- primary
INSERT INTO t VALUES (3, 'c');
-- standby
SELECT count(*) FROM t;
SELECT pg_last_wal_receive_lsn() > pg_last_wal_replay_lsn() AS lagging;
SELECT pg_wal_replay_resume();
```

```text
 count
-------
     1

 lagging
---------
 t
```

WAL получен, но не применён, поэтому строки `3` не видно. На primary смотрите `pg_stat_replication` (`sent_lsn`, `replay_lsn`, `write_lag`, `flush_lag`, `replay_lag`), на standby — `pg_stat_wal_receiver` и `pg_last_xact_replay_timestamp()`.

## Синхронная репликация

`synchronous_standby_names` на primary перечисляет standby, подтверждения которых ждёт `COMMIT`. Имя берётся из `application_name` (здесь — `walreceiver`).

```sql
ALTER SYSTEM SET synchronous_standby_names = 'walreceiver';
SELECT pg_reload_conf();
SELECT application_name, sync_state FROM pg_stat_replication;
```

```text
 application_name | sync_state
------------------+------------
 walreceiver      | sync
```

Теперь остановите standby (`docker stop sby`) и выполните `INSERT`: он зависнет. Прерванное ожидание (`Ctrl+C` или `pg_cancel_backend`) **не отменяет транзакцию**:

```text
INSERT 0 1
WARNING:  canceling wait for synchronous replication due to user request
DETAIL:  The transaction has already committed locally, but might not have been replicated to the standby.
```

Верните асинхронный режим:

```sql
ALTER SYSTEM RESET synchronous_standby_names;
SELECT pg_reload_conf();
```

Уровень ожидания задаёт `synchronous_commit`:

| Значение | `COMMIT` ждёт |
|---|---|
| `on` (по умолчанию) | WAL на диске primary и, если standby синхронный, на его диске |
| `remote_write` | standby передал WAL операционной системе |
| `remote_apply` | standby применил транзакцию: её уже видно в запросах |
| `local` | только локальный диск |
| `off` | не ждать записи WAL на диск |

Несколько standby: `FIRST 2 (s1, s2, s3)` — по приоритету, `ANY 2 (s1, s2, s3)` — кворум. С одним синхронным standby его отказ останавливает запись, поэтому нужны минимум два кандидата.

## Слоты репликации

Слот заставляет primary хранить WAL, пока потребитель его не получил. Это защищает от разрыва, но брошенный слот заполняет `pg_wal`. Ограничение — `max_slot_wal_keep_size` (по умолчанию `-1`, без предела).

```sql
SELECT slot_name, slot_type, active,
       pg_size_pretty(pg_wal_lsn_diff(pg_current_wal_lsn(), restart_lsn)) AS retained
FROM pg_replication_slots;
```

Лишний слот удаляют `SELECT pg_drop_replication_slot('имя')`.

## Логическая репликация

Нужен `wal_level = logical`. Издатель объявляет публикацию (publication), подписчик — подписку (subscription). Третий контейнер:

```bash
docker run -d --name sub --network pgnet -e POSTGRES_PASSWORD=learn postgres:17-alpine
```

```sql
-- publisher (pri)
CREATE PUBLICATION pub FOR TABLE t;
-- subscriber (sub): the table must already exist
CREATE TABLE t (id int PRIMARY KEY, v text);
CREATE SUBSCRIPTION s
    CONNECTION 'host=pri dbname=postgres user=postgres password=learn'
    PUBLICATION pub;
```

```text
NOTICE:  created replication slot "s" on publisher
```

Подписка сначала копирует существующие строки, затем получает изменения. В production используйте отдельную роль, а не `postgres`.

**DDL не реплицируется.** Добавим столбец на издателе и вставим строку:

```sql
ALTER TABLE t ADD COLUMN extra int;     -- publisher only
INSERT INTO t VALUES (10, 'x', 1);
```

```text
ERROR:  logical replication target relation "public.t" is missing replicated column: "extra"
```

Ошибка появляется в логе подписчика, и репликация повторяет попытку. После `ALTER TABLE t ADD COLUMN extra int` на подписчике строка приезжает. Порядок для добавлений: сначала подписчик, потом издатель.

**Конфликт** тоже останавливает подписку:

```sql
INSERT INTO t VALUES (11, 'local', 0);    -- subscriber
INSERT INTO t VALUES (11, 'remote', 0);   -- publisher
```

```text
ERROR:  duplicate key value violates unique constraint "t_pkey"
DETAIL:  Key (id)=(11) already exists.
```

Удалите локальную строку на подписчике — репликация продолжится. Счётчик ошибок виден в `pg_stat_subscription_stats`.

**`UPDATE` и `DELETE` требуют replica identity** (обычно первичный ключ):

```sql
CREATE TABLE nopk (a int);
ALTER PUBLICATION pub ADD TABLE nopk;
INSERT INTO nopk VALUES (1);
UPDATE nopk SET a = 2;
```

```text
ERROR:  cannot update table "nopk" because it does not have a replica identity and publishes updates
HINT:  To enable updating the table, set REPLICA IDENTITY using ALTER TABLE.
```

Не реплицируются также последовательности (их значения на подписчике нужно выставить перед переключением), большие объекты и представления. `TRUNCATE` реплицируется.

## Переключение

PostgreSQL сам не переключается при отказе: standby повышают командой `pg_promote()` (или `pg_ctl promote`), а обнаружение отказа и перенаправление клиентов делают внешние средства (Patroni, операторы Kubernetes, управляемые сервисы).

```sql
-- standby
SELECT pg_promote();
SELECT pg_is_in_recovery();
INSERT INTO t VALUES (100, 'new primary');
CHECKPOINT;
SELECT timeline_id FROM pg_control_checkpoint();
```

```text
 pg_is_in_recovery
-------------------
 f

 timeline_id
-------------
           2
```

Старый primary, если он жив, продолжает принимать запись — это расщепление (split brain). Его нужно отключить (fencing), а потом пересоздать или вернуть через `pg_rewind`.

## Лучшие практики

- Мониторьте отставание в байтах и по времени, а также неактивные слоты.
- Репетируйте переключение.
- Задайте `max_slot_wal_keep_size`.

## Частые ошибки

- ❌ Один синхронный standby → ✅ кворум из нескольких.
- ❌ Менять схему только на издателе → ✅ обновлять подписчика заранее.
- ❌ Не выставить последовательности после логического переезда → ✅ `setval` перед включением записи.

## Сравнение с другими треками

В [Kafka](../../../kafka/modules/07-replication-and-availability/overview.ru.md) лидер и реплики выбираются самим кластером (ISR, `acks=all`), а PostgreSQL нужен внешний координатор. [RabbitMQ](../../../rabbitmq/modules/08-clustering/overview.ru.md) quorum queues используют консенсус.

## Связанные материалы

- [Консенсус и координация](../../../system-design/modules/12-consensus-and-coordination/overview.ru.md)
- [Согласованность и CAP](../../../system-design/modules/07-consistency-and-cap/overview.ru.md)

## Источники

- [Log-Shipping Standby Servers](https://www.postgresql.org/docs/17/warm-standby.html)
- [Logical Replication](https://www.postgresql.org/docs/17/logical-replication.html)
- [Logical Replication Restrictions](https://www.postgresql.org/docs/17/logical-replication-restrictions.html)
