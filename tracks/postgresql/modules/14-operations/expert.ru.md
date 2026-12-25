---
title: "Эксплуатация: экспертная теория"
lang: ru
track: postgresql
kind: module
doc: expert
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Эксплуатация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Кроме обслуживающих клиентов процессов (backend) работают фоновые: checkpointer, background writer, walwriter, autovacuum launcher и workers. Контрольная точка (checkpoint) сбрасывает изменённые страницы на диск; она запускается по `checkpoint_timeout` (5 минут) или по объёму WAL (`max_wal_size`, 1 ГБ).

Идентификаторы транзакций 32-битные и закольцованы, поэтому старые строки нужно «замораживать» (freeze). Когда возраст достигает `autovacuum_freeze_max_age` (200 млн), запускается принудительный autovacuum.

## Справочник

### Параметры по умолчанию

| Параметр | По умолчанию | `context` |
|---|---|---|
| `max_connections` | 100 | postmaster |
| `shared_buffers` | 128MB | postmaster |
| `work_mem` | 4MB | user |
| `maintenance_work_mem` | 64MB | user |
| `effective_cache_size` | 4GB | user |
| `random_page_cost` | 4 | user |
| `max_wal_size` | 1GB | sighup |
| `checkpoint_timeout` | 5min | sighup |
| `autovacuum_max_workers` | 3 | postmaster |
| `autovacuum_naptime` | 1min | sighup |
| `log_autovacuum_min_duration` | 10min | sighup |
| `log_checkpoints` | on | sighup |
| `track_io_timing` | off | superuser |
| `deadlock_timeout` | 1s | superuser |

Это значения образа `postgres:17-alpine`. `effective_cache_size` — не память, а подсказка планировщику.

### Представления

| Представление | Что показывает |
|---|---|
| `pg_stat_activity` | сессии и ожидания |
| `pg_locks` | блокировки |
| `pg_stat_database` | транзакции, попадания в кэш, взаимоблокировки, временные файлы |
| `pg_stat_user_tables` | сканы, мёртвые строки, время vacuum |
| `pg_stat_user_indexes` | использование индексов |
| `pg_stat_io` | ввод-вывод по типам процессов |
| `pg_stat_checkpointer` (17) | контрольные точки |
| `pg_stat_progress_vacuum`, `..._create_index` | ход долгих операций |
| `pg_file_settings`, `pg_hba_file_rules` | разбор файлов конфигурации |

### Расширения и модули

`pg_available_extensions` перечисляет то, что можно установить: например `pgcrypto`, `pg_trgm`, `btree_gist`, `pg_buffercache`, `postgres_fdw`. `auto_explain` — не расширение, а модуль: его загружают через `shared_preload_libraries` или `LOAD`.

```sql
SELECT datname, age(datfrozenxid) AS xid_age FROM pg_database ORDER BY 2 DESC;
```

## Диагностика

| Симптом | Куда смотреть |
|---|---|
| всё медленно | `pg_stat_activity` (ожидания), `pg_stat_statements` |
| запросы висят | `pg_blocking_pids(pid)` |
| растёт диск | мёртвые строки, неактивные слоты, архив WAL, временные файлы |
| частые контрольные точки | `pg_stat_checkpointer.num_requested`, `max_wal_size` |
| не хватает соединений | пул, `idle in transaction` |

## Autovacuum после вставок

Кроме порога по мёртвым строкам есть порог по вставленным: `autovacuum_vacuum_insert_threshold` (1000) плюс `autovacuum_vacuum_insert_scale_factor` (0,2). Поэтому таблицы, куда только пишут, тоже регулярно проходят `VACUUM`, который обновляет карту видимости и замораживает строки.

## Подвохи

### reload «успешен», а значение не применено

`pg_reload_conf()` возвращает `t` и для параметра, требующего перезапуска. Смотрите `pending_restart` и `pg_file_settings`:

```sql
ALTER SYSTEM SET shared_buffers = '256MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SELECT setting, applied, error FROM pg_file_settings WHERE name = 'shared_buffers' ORDER BY seqno;
ALTER SYSTEM RESET shared_buffers;
SELECT pg_reload_conf();
```

```text
 setting | applied |            error
---------+---------+------------------------------
 128MB   | f       |
 256MB   | f       | setting could not be applied
```

### Статистика обновляется не мгновенно

Счётчики в `pg_stat_*` сбрасываются процессами с задержкой; поэтому в примерах есть `pg_stat_force_next_flush()` и пауза.

### VACUUM не удаляет то, что кому-то видно

Открытая старая транзакция, неактивный слот репликации или `hot_standby_feedback` удерживают горизонт. В выводе `VACUUM (VERBOSE)` это строка `are dead but not yet removable`.

## Компромиссы и альтернативы

| Вариант | Плюс | Минус |
|---|---|---|
| Свой сервер | полный контроль | всё обслуживание на вас |
| Управляемый сервис | бэкапы и failover из коробки | ограничения на расширения и настройки |
| Оператор в Kubernetes | автоматизация | нужно знать и Kubernetes |

## Вопросы с собеседований

**1. Как узнать, нужен ли перезапуск?**

<details><summary>Ответ</summary>

`context = postmaster`, после изменения — `pending_restart`.

</details>

**2. Отмена запроса против завершения сессии?**

<details><summary>Ответ</summary>

`pg_cancel_backend` и `pg_terminate_backend`.

</details>

**3. Зачем нужен `VACUUM`?**

<details><summary>Ответ</summary>

Переиспользовать место мёртвых строк, обновить карту видимости и заморозить старые строки.

</details>

**4. Что такое wraparound?**

<details><summary>Ответ</summary>

Закольцовывание 32-битных ID транзакций; предотвращается заморозкой.

</details>

**5. Подвох: `work_mem` 64 МБ и 100 соединений — максимум памяти 6,4 ГБ?**

<details><summary>Ответ</summary>

Нет, может быть больше: лимит на каждую операцию, а в запросе их несколько, плюс параллельные процессы.

</details>

**6. Чем `VACUUM FULL` опасен?**

<details><summary>Ответ</summary>

Переписывает таблицу под `ACCESS EXCLUSIVE` и требует свободного места.

</details>

**7. Зачем пул соединений?**

<details><summary>Ответ</summary>

Соединение — процесс; тысячи процессов дороги.

</details>

**8. Где искать самые дорогие запросы?**

<details><summary>Ответ</summary>

`pg_stat_statements`, по суммарному времени.

</details>

**9. Почему таблица растёт при работающем autovacuum?**

<details><summary>Ответ</summary>

Долгие транзакции или слоты держат горизонт; пороги слишком велики; обновления быстрее очистки.

</details>

**10. Что вызывает контрольную точку?**

<details><summary>Ответ</summary>

Таймаут, объём WAL, команда `CHECKPOINT`, некоторые служебные операции.

</details>

## Чек-лист code review

- Для изменённого параметра указано, нужен ли перезапуск, и проверено, что значение применилось.
- Заданы `statement_timeout`, `lock_timeout` и `idle_in_transaction_session_timeout` для ролей приложения.
- Число соединений всех экземпляров с учётом пула укладывается в `max_connections`.
- Autovacuum не отключён, для крупных таблиц с частыми изменениями заданы свои пороги.
- Есть оповещения о долгих транзакциях, мёртвых строках, неактивных слотах и свободном месте.

## Шпаргалка

- `pg_settings`, `ALTER SYSTEM`, `pg_reload_conf()`.
- `pg_stat_activity`, `pg_stat_statements`, `pg_stat_user_tables`.
- Таймауты на роли приложения.

## Связанные материалы

- [Наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)
- [Резервные копии](../12-backups-and-recovery/overview.ru.md)

## Источники

- [Server Configuration](https://www.postgresql.org/docs/17/runtime-config.html)
- [The Cumulative Statistics System](https://www.postgresql.org/docs/17/monitoring-stats.html)
- [Routine Vacuuming](https://www.postgresql.org/docs/17/routine-vacuuming.html)
- [auto_explain](https://www.postgresql.org/docs/17/auto-explain.html)
