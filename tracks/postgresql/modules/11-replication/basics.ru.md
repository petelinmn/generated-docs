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
status: draft
updated: 2026-11-30
---

# Репликация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы PostgreSQL](../01-postgresql-basics/basics.ru.md), [транзакции](../06-transactions/basics.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Один сервер базы данных — одна точка отказа: если он выйдет из строя, сервис остановится. В [модуле 01](../01-postgresql-basics/basics.ru.md) использовался один сервер, а в [модуле 06](../06-transactions/basics.ru.md) фиксация транзакции описывалась как запись на диск. Теперь та же запись отправляется на второй сервер. К концу модуля читатель умеет:

- поднять primary и standby в Docker и убедиться, что данные доходят до реплики;
- читать `pg_stat_replication` и `pg_replication_slots`;
- объяснять, чем асинхронная репликация отличается от синхронной;
- повысить standby до primary (`pg_promote`);
- не путать репликацию с резервным копированием.

## Модель: два журналиста и общий блокнот

**Журнал предзаписи (write-ahead log, WAL)** — последовательный журнал, в который PostgreSQL записывает каждое изменение до того, как изменит файлы таблиц. **Primary** — сервер, принимающий запись; **standby** — сервер, который непрерывно получает WAL от primary и применяет его, поэтому хранит копию. **Слот репликации (replication slot)** — запись на primary, которая запоминает, какую часть WAL получил standby, и не даёт её удалить. Аналогия: стенографист (primary) ведёт протокол, а второй сотрудник (standby) переписывает его вслед за ним; если стенографист ошибся и вычеркнул страницу, переписчик вычеркнет её тоже.

```mermaid
flowchart LR
  APP[Application] -->|writes| PRI[(primary)]
  PRI -->|WAL stream| SBY[(standby: read only)]
  PRI --- SLOT[replication slot standby1]
  APP2[Reports] -->|reads| SBY
```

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

## Сценарий: primary, standby и повышение реплики

Скрипт запускает два контейнера в отдельной сети, создаёт роль с правом репликации, снимает копию `pg_basebackup`, показывает запись на primary, чтение и отказ в записи на standby, перенос ошибочного `DROP TABLE`, слот репликации и повышение standby. В конце он удаляет контейнеры и сеть. Результаты получены на `postgres:17-alpine` (PostgreSQL 17.12). Запускать скрипт нужно в Git Bash (`MSYS_NO_PATHCONV=1` уже в нём) или Linux:

`repl.sh`:

```bash
#!/usr/bin/env bash
# Primary + standby on a throwaway network; everything is removed at the end.
set -u
exec 2>&1
export MSYS_NO_PATHCONV=1
cleanup() { docker rm -f learn-pri learn-sby >/dev/null 2>&1; docker network rm learn-pgnet >/dev/null 2>&1; }
trap cleanup EXIT
cleanup
q() { docker exec "$1" psql -U postgres -X -t -A -c "$2"; }   # tuples only, unaligned

docker network create learn-pgnet >/dev/null
docker run -d --name learn-pri --network learn-pgnet -e POSTGRES_PASSWORD=learn \
  postgres:17-alpine -c wal_level=replica -c max_wal_senders=5 >/dev/null
until docker exec learn-pri pg_isready -U postgres >/dev/null 2>&1; do sleep 1; done
sleep 2
docker exec learn-pri psql -U postgres -X -c "CREATE ROLE replicator WITH REPLICATION LOGIN PASSWORD 'repl'"
docker exec learn-pri sh -c "echo 'host replication replicator all scram-sha-256' >> /var/lib/postgresql/data/pg_hba.conf"
q learn-pri "SELECT pg_reload_conf()"

docker run -d --name learn-sby --network learn-pgnet -e PGPASSWORD=repl --user postgres --entrypoint sh \
  postgres:17-alpine -c 'pg_basebackup -h learn-pri -U replicator -D /tmp/data -R -X stream -C -S standby1 && chmod 700 /tmp/data && exec postgres -D /tmp/data' >/dev/null
until docker exec learn-sby pg_isready -U postgres >/dev/null 2>&1; do sleep 1; done
sleep 2

echo "--- primary: write"
docker exec learn-pri psql -U postgres -X -c "CREATE TABLE t (id int PRIMARY KEY, v text)" -c "INSERT INTO t VALUES (1, 'a')"
sleep 1
echo "--- primary: who is connected"
docker exec learn-pri psql -U postgres -X -c "SELECT application_name, state, sync_state FROM pg_stat_replication"
echo "--- standby: read"
docker exec learn-sby psql -U postgres -X -c "SELECT * FROM t" -c "SELECT pg_is_in_recovery()"
echo "--- standby: write"
docker exec learn-sby psql -U postgres -X -c "INSERT INTO t VALUES (2, 'b')"
echo "--- replication does not protect from mistakes"
docker exec learn-pri psql -U postgres -X -c "DROP TABLE t"
sleep 1
docker exec learn-sby psql -U postgres -X -c "SELECT * FROM t"
echo "--- replication slot on the primary"
docker exec learn-pri psql -U postgres -X -c "SELECT slot_name, slot_type, active FROM pg_replication_slots"
echo "--- promote the standby"
docker exec learn-sby psql -U postgres -X -c "SELECT pg_promote()"
sleep 3
docker exec learn-sby psql -U postgres -X -c "SELECT pg_is_in_recovery()" -c "CREATE TABLE after_promote (id int)" -c "INSERT INTO after_promote VALUES (1)"
```

```text
CREATE ROLE
t
--- primary: write
CREATE TABLE
INSERT 0 1
--- primary: who is connected
 application_name |   state   | sync_state 
------------------+-----------+------------
 walreceiver      | streaming | async
(1 row)

--- standby: read
 id | v 
----+---
  1 | a
(1 row)

 pg_is_in_recovery 
-------------------
 t
(1 row)

--- standby: write
ERROR:  cannot execute INSERT in a read-only transaction
--- replication does not protect from mistakes
DROP TABLE
ERROR:  relation "t" does not exist
LINE 1: SELECT * FROM t
                      ^
--- replication slot on the primary
 slot_name | slot_type | active 
-----------+-----------+--------
 standby1  | physical  | t
(1 row)

--- promote the standby
 pg_promote 
------------
 t
(1 row)

 pg_is_in_recovery 
-------------------
 f
(1 row)

CREATE TABLE
INSERT 0 1
```

### Разбор

- Первая строка вывода `t` после `CREATE ROLE` — результат `pg_reload_conf()`: новая строка в `pg_hba.conf` применена без перезапуска.
- `pg_stat_replication` на primary показывает `walreceiver`, состояние `streaming` и `sync_state = async`: standby подключён, репликация асинхронная.
- На standby `SELECT * FROM t` вернул строку, вставленную на primary, а `pg_is_in_recovery()` — `t`: сервер находится в режиме приёма WAL. Запись отклонена: `cannot execute INSERT in a read-only transaction`.
- После `DROP TABLE t` на primary на standby таблицы тоже нет (`relation "t" does not exist`): репликация переносит и ошибки, поэтому она не заменяет резервные копии.
- `pg_replication_slots` показывает слот `standby1`, физический (`physical`) и активный.
- После `pg_promote()` `pg_is_in_recovery()` — `f`, и сервер принимает запись (`after_promote`). Старый primary при этом нужно заново подключать как реплику: он больше не главный.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| замена сервера при аварии | физическая репликация + повышение standby | единственный сервер |
| разгрузить отчёты и чтение | чтение с hot standby | реплика для записи (она только для чтения) |
| перенести часть таблиц или обновить мажорную версию | логическая репликация | физическая: копирует весь кластер одной версии |
| откат ошибочного `DROP TABLE` | [резервные копии и восстановление на момент времени](../12-backups-and-recovery/basics.ru.md) | репликация: ошибка копируется |
| ни одна подтверждённая транзакция не должна потеряться | синхронная репликация | асинхронная (по умолчанию) |

Сравнение с аналогами: [Kafka](../../../kafka/overview.ru.md) реплицирует журнал сообщений между брокерами по тому же принципу «записать в журнал и передать», а [Redis](../../../redis/overview.ru.md) использует асинхронную репликацию с режимом реплики. Общие понятия отказоустойчивости описаны в [распределённых системах](../../../distributed-systems/overview.ru.md).

## Попробуйте сами

1. На standby выполните `CREATE TABLE x (id int)`. Что вернёт сервер?
2. После `pg_promote()` вставьте строку на бывшем standby и проверьте, увидит ли её старый primary.
3. Остановите standby (`docker stop learn-sby`) и посмотрите `pg_replication_slots` на primary. Что изменится и чем это опасно?

<details>
<summary>Ответы</summary>

1. Ошибка `cannot execute CREATE TABLE in a read-only transaction`: на standby запрещены любые изменения, не только `INSERT` (ответ по документации hot standby; вариант с `INSERT` проверен в сценарии).
2. Нет: после повышения серверы независимы, строка есть только на новом primary. Старый primary содержит свой собственный набор данных и должен быть пересоздан как реплика.
3. Слот станет неактивным (`active = f`), но продолжит удерживать WAL, который не получил standby. Если реплику не вернуть и слот не удалить (`pg_drop_replication_slot`), WAL будет копиться, пока не закончится диск.

</details>

## Ошибки новичка

- ❌ Считать реплику бэкапом → ✅ отдельные копии и проверка восстановления.
- ❌ Читать с реплики сразу после записи → ✅ она может отставать.
- ❌ Оставить слот без потребителя → ✅ он копит WAL, пока не кончится диск.

## Итоги

- Физическая репликация передаёт WAL: standby хранит копию всего кластера и доступен для чтения.
- По умолчанию репликация асинхронная: подтверждённые транзакции могут потеряться при аварии primary.
- Слот репликации защищает нужный WAL от удаления, но неиспользуемый слот заполняет диск.
- `pg_promote()` превращает standby в primary; старый primary требует пересоздания как реплики.
- Репликация копирует и ошибки, поэтому резервные копии нужны всегда.

**Дальше:** как делать резервные копии и восстанавливаться на нужный момент времени — в [модуле 12](../12-backups-and-recovery/basics.ru.md).

## Связанные материалы

- [Репликация и секционирование: system design](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Транзакции](../06-transactions/overview.ru.md)

## Источники

- [Log-Shipping Standby Servers](https://www.postgresql.org/docs/17/warm-standby.html)
- [pg_basebackup](https://www.postgresql.org/docs/17/app-pgbasebackup.html)
