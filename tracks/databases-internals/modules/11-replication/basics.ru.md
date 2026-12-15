---
title: "Репликация: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 11-replication
part: 3
tags: [replication, streaming-replication, logical-replication, replication-lag, failover, synchronous-replication, replication-slot, read-your-writes, wal-shipping, logical-decoding]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Репликация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [WAL и восстановление](../04-wal-and-recovery/basics.ru.md), [Транзакции и ACID](../06-transactions-and-acid/basics.ru.md) · **Время:** ~2 ч

**Репликация** (replication) — хранение копий одних и тех же данных на нескольких серверах. Зачем: пережить отказ сервера (доступность), раздать чтение на несколько машин (масштабирование чтения), приблизить данные к пользователям (задержка), снять нагрузку с основной базы (отчёты, резервные копии). Цена — копии расходятся, пока изменения доезжают до них. Модуль строит простую модель репликации на Python 3.14 и затем запускает настоящую репликацию PostgreSQL 17.5: основной сервер на порту 55432 и реплику на 55433. Вывод скопирован из запуска.

## Ведущий и ведомые

Самая распространённая схема — **ведущий–ведомые** (leader–follower, primary–replica): все записи идут на **ведущий** (primary), он добавляет их в журнал ([WAL](../04-wal-and-recovery/basics.ru.md)) и отправляет журнал **ведомым** (replicas, standbys); ведомые применяют записи в том же порядке. Читать можно с любой копии, писать — только на ведущий.

## Модель: отставание

Модель: ведущий и несколько реплик, у каждой своя задержка доставки журнала (в условных тактах).

```python
class Cluster:
    """One primary and several replicas. Every write is appended to the primary log and shipped to each replica after its delay."""
    def __init__(self, delays, sync=0):
        self.delays, self.sync, self.log = delays, sync, []       # log: (time, key, value)

    def write(self, t, key, value):
        self.log.append((t, key, value))
        arrivals = sorted(t + dl for dl in self.delays)
        return t if self.sync == 0 else arrivals[self.sync - 1]   # time when the client gets the acknowledgement

    def read(self, i, t, key):
        """What replica i shows at time t: the last shipped value of the key."""
        shown = [v for (wt, k, v) in self.log if k == key and wt + self.delays[i] <= t]
        return shown[-1] if shown else None

    def survivors(self, crash_t):
        """Failover: the replica that received the most entries before the primary crashed becomes the new primary."""
        got = [sum(1 for (wt, _, _) in self.log if wt + dl <= crash_t) for dl in self.delays]
        best = max(range(len(got)), key=lambda i: got[i])
        return best, got[best]
```

```python
# (class Cluster from above)
c = Cluster(delays=[3, 6])                       # replica 0 lags by 3 ticks, replica 1 by 6
ack = c.write(0, "x", "v1")
print("write acknowledged at t =", ack)
print("read at t=1 (replica 0):", c.read(0, 1, "x"), " <- read-your-writes broken")
print("read at t=3 (replica 0):", c.read(0, 3, "x"))
c.write(10, "x", "v2")
print("t=13: replica 0 ->", c.read(0, 13, "x"), "| replica 1 ->", c.read(1, 13, "x"))
print("a client that asks replica 0 and then replica 1 sees:", c.read(0, 13, "x"), "then", c.read(1, 13, "x"), " <- time goes backwards")
```

```text
write acknowledged at t = 0
read at t=1 (replica 0): None  <- read-your-writes broken
read at t=3 (replica 0): v1
t=13: replica 0 -> v2 | replica 1 -> v1
a client that asks replica 0 and then replica 1 sees: v2 then v1  <- time goes backwards
```

Запись подтверждена клиенту в момент `t = 0` (ведущий не ждёт реплик), но реплика с задержкой 3 такта показывает `None` в `t = 1` и значение только в `t = 3`. Это нарушение **«чтения собственных записей»** (read-your-writes): клиент записал и не видит своей записи. Вторая проблема — **монотонность чтения**: если клиент сначала спрашивает быструю реплику (`v2`), а затем медленную (`v1`), для него время идёт назад. Обе аномалии — следствие **асинхронной** репликации: данные доезжают с отставанием, **лагом** (replication lag).

## Физическая репликация PostgreSQL

Реплика PostgreSQL — копия всех файлов основного сервера, которая непрерывно применяет его журнал. Создаётся командой `pg_basebackup`:

```bash
pg_basebackup -h 127.0.0.1 -p 55432 -D replica -R -X stream -C -S replica_slot
pg_ctl -D replica -o "-p 55433" start
```

`-R` записывает настройки подключения к ведущему и файл `standby.signal` (он включает режим реплики), `-X stream` передаёт журнал во время копирования, `-C -S` создаёт **слот репликации** (replication slot), который не даёт ведущему удалить журнал, пока реплика его не получила. Состояние реплики и попытка записи:

```text
P> SELECT application_name, state, sync_state FROM pg_stat_replication;
 application_name |   state   | sync_state
------------------+-----------+------------
 replica1         | streaming | async
(1 row)
R> SELECT pg_is_in_recovery();
 pg_is_in_recovery
-------------------
 t
(1 row)
P> CREATE TABLE items (id int PRIMARY KEY, name text);
P> INSERT INTO items VALUES (1, 'first');
R> SELECT * FROM items;
 id | name
----+-------
  1 | first
(1 row)
R> INSERT INTO items VALUES (2, 'from the replica');
ERROR:  cannot execute INSERT in a read-only transaction
```

На ведущем в `pg_stat_replication` видна реплика в состоянии `streaming` с `sync_state = async`. `pg_is_in_recovery()` на реплике возвращает `t`: она применяет журнал. Запись, сделанная на ведущем, появилась на реплике, а попытка записать на реплике отклонена: `cannot execute INSERT in a read-only transaction`.

## Отставание на настоящей реплике

Остановим применение журнала на реплике (`pg_wal_replay_pause`) и запишем на ведущем:

```text
R> SELECT pg_wal_replay_pause();
 pg_wal_replay_pause
---------------------

(1 row)
P> INSERT INTO items VALUES (3, 'written while replay is paused');
P> SELECT count(*) AS rows_on_primary FROM items;
 rows_on_primary
-----------------
               2
(1 row)
R> SELECT count(*) AS rows_on_replica FROM items;
 rows_on_replica
-----------------
               1
(1 row)
R> SELECT pg_wal_lsn_diff(pg_last_wal_receive_lsn(), pg_last_wal_replay_lsn()) > 0 AS replay_is_behind, pg_is_wal_replay_paused() AS paused;
 replay_is_behind | paused
------------------+--------
 t                | t
(1 row)
R> SELECT pg_wal_replay_resume();
 pg_wal_replay_resume
----------------------

(1 row)
R> SELECT count(*) AS rows_on_replica FROM items;
 rows_on_replica
-----------------
               2
(1 row)
```

Ведущий видит 2 строки, реплика — 1: журнал уже получен (`pg_last_wal_receive_lsn`), но не применён (`replay_is_behind = t`), поэтому чтение с реплики **устарело**. После `pg_wal_replay_resume` реплика догнала: 2 строки. Это тот же лаг, что в модели, только вызванный искусственно; в жизни его создают долгие запросы на реплике, нагрузка и сеть.

## Асинхронная и синхронная

По умолчанию репликация **асинхронная**: ведущий подтверждает `COMMIT` после записи своего журнала, не дожидаясь реплики. Чтобы не потерять подтверждённые данные, включают **синхронную** репликацию: ведущий подтверждает коммит только после подтверждения от реплики. Настройка `synchronous_standby_names` называет реплики, а `synchronous_commit` — какой момент ждать (`on` — запись журнала на диск реплики, `remote_apply` — применение).

```text
P> SELECT application_name, sync_state FROM pg_stat_replication;
 application_name | sync_state
------------------+------------
 replica1         | sync
(1 row)
R> SELECT pg_wal_replay_pause();
 pg_wal_replay_pause
---------------------

(1 row)
P> SET synchronous_commit = on;
P> INSERT INTO items VALUES (4, 'sync, wait for flush');
P> SET synchronous_commit = remote_apply;
P> INSERT INTO items VALUES (5, 'sync, wait for apply');
    -- P is waiting ...
R> SELECT pg_wal_replay_resume();
 pg_wal_replay_resume
----------------------

(1 row)
P> SELECT count(*) AS rows_on_primary FROM items;
 rows_on_primary
-----------------
               4
(1 row)
```

Реплика теперь `sync`. Пока применение журнала приостановлено, `INSERT` при `synchronous_commit = on` вернулся сразу: журнал на реплике записан, ждать применения не нужно. А при `remote_apply` ведущий **завис** (`P is waiting`) до тех пор, пока реплика не возобновила применение: тогда запись подтверждена, и в таблице стало 4 строки. Цена синхронной репликации — задержка каждого коммита и зависимость от реплики: если она недоступна, запись на ведущем встаёт.

## Переключение

Если ведущий вышел из строя, ведомого **повышают** (promote) до ведущего:

```text
R> SELECT pg_is_in_recovery() AS in_recovery;
 in_recovery
-------------
 t
(1 row)
R> SELECT pg_promote(wait => true);
 pg_promote
------------
 t
(1 row)
R> SELECT pg_is_in_recovery() AS in_recovery, left(pg_walfile_name(pg_current_wal_lsn()), 8) AS timeline_in_wal_file_name;
 in_recovery | timeline_in_wal_file_name
-------------+---------------------------
 f           | 00000002
(1 row)
R> INSERT INTO items VALUES (100, 'written on the new primary');
R> SELECT count(*) AS rows FROM items;
 rows
------
    6
(1 row)
P> SELECT count(*) AS rows_on_old_primary FROM items;
P> SELECT left(pg_walfile_name(pg_current_wal_lsn()), 8) AS timeline_in_wal_file_name;
 rows_on_old_primary
---------------------
                   5
(1 row)

 timeline_in_wal_file_name
---------------------------
 00000001
(1 row)
```

Реплика перестала быть репликой (`in_recovery = f`) и приняла запись; имя файла журнала теперь начинается с `00000002` — **линия времени** (timeline) 2, тогда как у старого ведущего `00000001`. Старый ведущий остался со своей историей (5 строк против 6): если он вернётся и продолжит принимать записи, возникнет **расщепление мозга** (split brain) — два сервера считают себя ведущими. Поэтому после переключения старого ведущего необходимо остановить или отгородить (fencing).

## Что запомнить

- Репликация: копии для доступности и чтения; ведущий принимает записи, ведомые применяют журнал.
- Асинхронная репликация даёт лаг: чтение с реплики может быть устаревшим, а при отказе ведущего подтверждённые записи могут пропасть.
- Синхронная репликация защищает от потери, но увеличивает задержку коммита и делает запись зависимой от реплики.
- Повышение реплики создаёт новую линию времени; старого ведущего нужно отгородить.
- Реплика PostgreSQL доступна для чтения, но не для записи.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: High Availability, Load Balancing, and Replication](https://www.postgresql.org/docs/17/high-availability.html)
- [PostgreSQL 17: Log-Shipping Standby Servers](https://www.postgresql.org/docs/17/warm-standby.html)
- [PostgreSQL 17: pg_basebackup](https://www.postgresql.org/docs/17/app-pgbasebackup.html)
- [PostgreSQL 17: Logical Replication](https://www.postgresql.org/docs/17/logical-replication.html)
- [PostgreSQL 17: Logical Decoding](https://www.postgresql.org/docs/17/logicaldecoding.html)
- [PostgreSQL 17: Synchronous Commit (synchronous_commit)](https://www.postgresql.org/docs/17/runtime-config-wal.html#GUC-SYNCHRONOUS-COMMIT)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 5 (O'Reilly)
- Alex Petrov. Database Internals, part II (O'Reilly)
