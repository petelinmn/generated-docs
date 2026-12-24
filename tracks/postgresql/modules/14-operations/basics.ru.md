---
title: "Эксплуатация: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-30
---

# Эксплуатация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](../01-postgresql-basics/basics.ru.md), [производительность](../09-performance-explain/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Права настроены ([модуль 13](../13-security/basics.ru.md)), копии снимаются, теперь сервер нужно держать в рабочем состоянии: менять настройки без ущерба, видеть, что выполняется, и убирать за собой мёртвые строки. В [модуле 09](../09-performance-explain/basics.ru.md) планы читались на готовых данных; здесь внимание на самом сервере. К концу модуля читатель умеет:

- смотреть значение параметра, его источник и момент вступления в силу (`pg_settings`);
- менять параметры через `ALTER SYSTEM` и применять их без перезапуска, когда это возможно;
- находить долгие запросы в `pg_stat_activity` и отменять их;
- объяснять разницу между `VACUUM` и `VACUUM FULL`;
- знать, какие базовые метрики контролировать: диск, соединения, мёртвые строки.

## Модель: приборная панель

**Параметр (setting)** — настройка сервера (`work_mem`, `shared_buffers`). **Представление статистики (stats view)** — системная таблица со счётчиками, например `pg_stat_activity` (кто сейчас что выполняет) и `pg_stat_user_tables` (живые и мёртвые строки). **Мёртвая строка (dead tuple)** — устаревшая версия строки, которая остаётся в файле после `UPDATE` или `DELETE`, пока её не уберёт `VACUUM` (подробнее о версиях строк — в [модуле 06](../06-transactions/basics.ru.md)). Аналогия: приборная панель автомобиля — показывает, что происходит, и подсказывает, что менять, но руль и педали остаются отдельными.

```mermaid
flowchart LR
  CFG[postgresql.conf + postgresql.auto.conf] -->|reload or restart| SRV[server]
  SRV --> ST[(pg_settings, pg_stat_activity, pg_stat_user_tables)]
  ST -->|you read| OP[operator]
  OP -->|ALTER SYSTEM, pg_cancel_backend, VACUUM| SRV
```

## Зачем это нужно

Сервер в production нужно настроить, наблюдать и обслуживать: знать, откуда берётся значение параметра, что сейчас выполняется, хватает ли диска и работает ли `autovacuum`.

## Параметры

Значения видны в `pg_settings`. Столбец `context` говорит, когда изменение вступает в силу:

| `context` | Как применить |
|---|---|
| `postmaster` | только перезапуск |
| `sighup` | перечитать конфигурацию |
| `superuser`, `user` | можно менять в сессии |

`ALTER SYSTEM` записывает значение в `postgresql.auto.conf`, а `pg_reload_conf()` перечитывает файлы:

```sql
ALTER SYSTEM SET work_mem = '8MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SHOW work_mem;

ALTER SYSTEM SET shared_buffers = '256MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SELECT name, setting, pending_restart FROM pg_settings WHERE name = 'shared_buffers';
```

```text
 work_mem
----------
 8MB

      name      | setting | pending_restart
----------------+---------+-----------------
 shared_buffers | 16384   | t
```

`shared_buffers` не изменился (16384 страницы по 8 КБ = 128 МБ) и ждёт перезапуска. Отмените пробные изменения:

```sql
ALTER SYSTEM RESET shared_buffers;
ALTER SYSTEM RESET work_mem;
SELECT pg_reload_conf();
```

## Что сейчас происходит

```sql
SELECT pid, state, wait_event_type, wait_event, now() - query_start AS runs, left(query, 60) AS query
FROM pg_stat_activity
WHERE backend_type = 'client backend' AND pid <> pg_backend_pid();

SELECT pg_size_pretty(pg_database_size(current_database()));
```

`pg_cancel_backend(pid)` отменяет запрос, `pg_terminate_backend(pid)` закрывает соединение. Начинайте с первого.

## Логи

В Docker сервер пишет в stderr: `docker logs learn-postgres`. Полезно включить `log_min_duration_statement` (по умолчанию `-1`, выключено) и `log_lock_waits` (`off`).

## Сценарий: настройка, долгий запрос и мёртвые строки

Скрипт обращается к контейнеру PostgreSQL (в примере `learn-pgrw`, база `learn`; подставьте свой), поэтому изменения настроек откатываются в конце тем же скриптом. Он смотрит параметры, меняет `work_mem` и `shared_buffers`, запускает во втором сеансе долгий `pg_sleep(60)`, находит его в `pg_stat_activity` и отменяет, затем создаёт таблицу на 100 000 строк, удаляет половину и сравнивает размер после `VACUUM` и `VACUUM FULL`. Результаты получены на PostgreSQL 17.12; размеры зависят от окружения:

`ops.sh`:

```bash
#!/usr/bin/env bash
# Configuration, activity and maintenance in a throwaway PostgreSQL container.
set -u
exec 2>&1
export MSYS_NO_PATHCONV=1
C=learn-pgrw
q() { docker exec "$C" psql -U postgres -d learn -X -c "$1"; }

echo "--- where a parameter comes from and when it applies"
q "SELECT name, setting, unit, context, source FROM pg_settings WHERE name IN ('work_mem','shared_buffers','log_min_duration_statement') ORDER BY name"

echo "--- change work_mem for the whole server"
q "ALTER SYSTEM SET work_mem = '8MB'"
q "SELECT pg_reload_conf()"
sleep 1
q "SHOW work_mem"
q "SELECT name, setting, source, pending_restart FROM pg_settings WHERE name = 'work_mem'"

echo "--- a parameter that needs a restart"
q "ALTER SYSTEM SET shared_buffers = '256MB'"
q "SELECT pg_reload_conf()"
sleep 1
q "SELECT name, setting, pending_restart FROM pg_settings WHERE name = 'shared_buffers'"

echo "--- undo the experiments"
q "ALTER SYSTEM RESET shared_buffers"
q "ALTER SYSTEM RESET work_mem"
q "SELECT pg_reload_conf()"
sleep 1
q "SHOW work_mem"

echo "--- a long query in another session"
docker exec -d "$C" psql -U postgres -d learn -X -c "SELECT pg_sleep(60) /* long job */" 
sleep 2
q "SELECT state, wait_event_type, wait_event, left(query, 40) AS query FROM pg_stat_activity WHERE query LIKE '%long job%' AND pid <> pg_backend_pid()"
q "SELECT pg_cancel_backend(pid) AS cancelled FROM pg_stat_activity WHERE query LIKE '%long job%' AND pid <> pg_backend_pid()"
sleep 1
q "SELECT count(*) AS still_running FROM pg_stat_activity WHERE query LIKE '%long job%' AND pid <> pg_backend_pid() AND state = 'active'"

echo "--- dead rows and VACUUM"
q "DROP TABLE IF EXISTS m14_t" >/dev/null 2>&1
q "CREATE TABLE m14_t AS SELECT i AS id FROM generate_series(1, 100000) i"
q "DELETE FROM m14_t WHERE id <= 50000"
q "SELECT pg_stat_force_next_flush()" >/dev/null
q "SELECT n_live_tup, n_dead_tup FROM pg_stat_user_tables WHERE relname = 'm14_t'"
q "SELECT pg_size_pretty(pg_table_size('m14_t')) AS size_before"
q "VACUUM m14_t"
q "SELECT pg_size_pretty(pg_table_size('m14_t')) AS size_after_vacuum"
q "VACUUM FULL m14_t"
q "SELECT pg_size_pretty(pg_table_size('m14_t')) AS size_after_full"
q "DROP TABLE m14_t"
```

```text
--- where a parameter comes from and when it applies
            name            | setting | unit |  context   |       source       
----------------------------+---------+------+------------+--------------------
 log_min_duration_statement | -1      | ms   | superuser  | default
 shared_buffers             | 16384   | 8kB  | postmaster | configuration file
 work_mem                   | 4096    | kB   | user       | default
(3 rows)

--- change work_mem for the whole server
ALTER SYSTEM
 pg_reload_conf 
----------------
 t
(1 row)

 work_mem 
----------
 8MB
(1 row)

   name   | setting |       source       | pending_restart 
----------+---------+--------------------+-----------------
 work_mem | 8192    | configuration file | f
(1 row)

--- a parameter that needs a restart
ALTER SYSTEM
 pg_reload_conf 
----------------
 t
(1 row)

      name      | setting | pending_restart 
----------------+---------+-----------------
 shared_buffers | 16384   | t
(1 row)

--- undo the experiments
ALTER SYSTEM
ALTER SYSTEM
 pg_reload_conf 
----------------
 t
(1 row)

 work_mem 
----------
 4MB
(1 row)

--- a long query in another session
 state  | wait_event_type | wait_event |               query                
--------+-----------------+------------+------------------------------------
 active | Timeout         | PgSleep    | SELECT pg_sleep(60) /* long job */
(1 row)

 cancelled 
-----------
 t
(1 row)

 still_running 
---------------
             0
(1 row)

--- dead rows and VACUUM
SELECT 100000
DELETE 50000
 n_live_tup | n_dead_tup 
------------+------------
      50000 |      50000
(1 row)

 size_before 
-------------
 3584 kB
(1 row)

VACUUM
 size_after_vacuum 
-------------------
 3616 kB
(1 row)

VACUUM
 size_after_full 
-----------------
 1776 kB
(1 row)

DROP TABLE
```

### Разбор

- `pg_settings` показывает значение (`work_mem` — 4096 КБ), источник (`default` или `configuration file`) и `context`: `user` меняется в сеансе, `postmaster` — только перезапуском.
- После `ALTER SYSTEM SET work_mem = '8MB'` и `pg_reload_conf()` `SHOW work_mem` возвращает `8MB`, а источник — `configuration file`: значение записано в `postgresql.auto.conf`. Перезапуск не нужен.
- `shared_buffers` после перечитывания не изменился (`16384`), а `pending_restart = t`: новое значение вступит в силу только после перезапуска. `ALTER SYSTEM RESET` убирает пробные записи, и `work_mem` снова `4MB`.
- Долгий запрос виден в `pg_stat_activity`: `state = active`, `wait_event = PgSleep`. `pg_cancel_backend` вернул `t`, и после него активных запросов не осталось. Соединение при этом сохраняется; `pg_terminate_backend` закрыл бы его.
- После удаления половины строк `n_dead_tup` равен 50 000. Размер после `VACUUM` почти не изменился (3584 → 3616 КБ): освобождённое место остаётся в файле для новых строк. `VACUUM FULL` переписал таблицу и вернул место системе (1776 КБ), но блокирует таблицу на время работы.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| изменить настройку навсегда | `ALTER SYSTEM` + `pg_reload_conf()` (или перезапуск для `postmaster`) | править файл вручную на нескольких серверах |
| изменить настройку для одной сессии | `SET work_mem = …` | менять сервер целиком |
| запрос завис или долго идёт | `pg_cancel_backend`, затем при необходимости `pg_terminate_backend` | сразу останавливать сервер |
| много мёртвых строк, место нужно для новых данных | `VACUUM` (и настройка `autovacuum`) | `VACUUM FULL` на рабочей таблице |
| нужно вернуть место системе | `VACUUM FULL` в окно обслуживания | постоянный `VACUUM FULL` |

Сравнение с аналогами: метрики PostgreSQL собирают системы [наблюдаемости](../../../observability/overview.ru.md) (экспортёр читает те же представления статистики), а в Kubernetes сервер обычно работает под оператором, который берёт на себя перезапуски ([Kubernetes](../../../kubernetes/overview.ru.md)).

## Попробуйте сами

1. В сеансе выполните `SET work_mem = '1MB'; SHOW work_mem;` и откройте второй сеанс. Какое значение увидит второй?
2. Замените `pg_cancel_backend` на `pg_terminate_backend` в сценарии. Что изменится для клиента, выполнявшего запрос?
3. Запустите `VACUUM FULL` на таблице в одном сеансе и `SELECT` в другом. Что произойдёт со вторым?

<details>
<summary>Ответы</summary>

1. Второй увидит `4MB`: `SET` действует только в своём сеансе, а `ALTER SYSTEM` меняет значение по умолчанию для всех новых сеансов.
2. Клиент потеряет соединение (`FATAL: terminating connection due to administrator command`), а не получит только ошибку отмены запроса (`canceling statement due to user request`). Формулировки взяты из документации сервера, в сценарии проверен вариант с отменой.
3. `VACUUM FULL` берёт блокировку `ACCESS EXCLUSIVE`, и `SELECT` ждёт его окончания (по документации); поэтому его запускают в окно обслуживания.

</details>

## Ошибки новичка

- ❌ Менять настройки без измерений → ✅ сначала найти узкое место.
- ❌ Отключить `autovacuum` → ✅ настраивать его.
- ❌ Не следить за диском → ✅ заполненный диск останавливает сервер.

## Итоги

- `pg_settings` показывает значение, источник и `context`: от него зависит, хватит ли перечитывания или нужен перезапуск.
- `ALTER SYSTEM` пишет в `postgresql.auto.conf`; `pg_reload_conf()` применяет параметры, кроме `postmaster`-уровня.
- `pg_stat_activity` показывает выполняющиеся запросы; `pg_cancel_backend` отменяет запрос, `pg_terminate_backend` закрывает соединение.
- `VACUUM` освобождает место внутри файла для новых строк, `VACUUM FULL` возвращает его системе, но блокирует таблицу.
- Диск, соединения и мёртвые строки — базовый набор метрик для постоянного наблюдения.

**Дальше:** модуль завершает базовую часть трека PostgreSQL. Подробности настройки, `autovacuum` и диагностики — в [продвинутой теории](advanced.ru.md) этого модуля.

## Связанные материалы

- [Производительность и EXPLAIN](../09-performance-explain/overview.ru.md)
- [Наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)

## Источники

- [Setting Parameters](https://www.postgresql.org/docs/17/config-setting.html)
- [Monitoring Database Activity](https://www.postgresql.org/docs/17/monitoring-stats.html)
