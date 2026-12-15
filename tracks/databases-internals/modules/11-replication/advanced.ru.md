---
title: "Репликация: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 11-replication
part: 3
tags: [replication, streaming-replication, logical-replication, replication-lag, failover, synchronous-replication, replication-slot, read-your-writes, wal-shipping, logical-decoding]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Репликация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Потеря данных при отказе: асинхронная против синхронной

Модель с двумя репликами (задержки 2 и 5 тактов), запись на каждом такте, ведущий умирает в момент `t = 9`. Новым ведущим становится реплика, получившая больше записей. Сколько **подтверждённых клиенту** записей потеряно?

```python
# (class Cluster from above)
for sync in (0, 1):
    c = Cluster(delays=[2, 5], sync=sync)
    acked = [(t, c.write(t, "x", t)) for t in range(0, 10)]               # a write every tick
    crash = 9                                                              # the primary dies at t = 9
    new_primary, have = c.survivors(crash)
    confirmed = [t for t, ack in acked if ack <= crash]                    # writes the clients were told are safe
    lost = [t for t in confirmed if sum(1 for (wt, _, _) in c.log if wt == t and wt + c.delays[new_primary] <= crash) == 0]
    print(f"sync={sync}: acknowledged before the crash: {len(confirmed)}, the new primary has {have} entries, acknowledged writes lost: {len(lost)}",
          "| latency of a write:", acked[0][1] - acked[0][0])
```

```text
sync=0: acknowledged before the crash: 10, the new primary has 8 entries, acknowledged writes lost: 2 | latency of a write: 0
sync=1: acknowledged before the crash: 8, the new primary has 8 entries, acknowledged writes lost: 0 | latency of a write: 2
```

При асинхронной репликации (`sync=0`) подтверждение приходит сразу (задержка записи 0), клиентам подтверждены 10 записей, а у нового ведущего только 8: **две подтверждённые записи потеряны**. При синхронной (`sync=1`, подтверждение после получения одной репликой) запись подтверждается на 2 такта позже, зато подтверждённых 8 и потерянных нет. Компромисс «скорость против сохранности» — основа выбора режима. Промежуточный вариант — **кворум**: ждать подтверждения от нескольких реплик из нескольких (в PostgreSQL — `ANY 1 (replica1, replica2)` или `FIRST 2 (...)` в `synchronous_standby_names`).

> ⚠️ Проверить: синтаксис `ANY`/`FIRST` в `synchronous_standby_names` приведён по документации PostgreSQL 17 («Synchronous Replication»); в среде проверена одна синхронная реплика.

## Логическая репликация

Физическая репликация копирует **байты** журнала: реплика — точная копия всего сервера (всех баз и таблиц) той же версии. **Логическая** репликация передаёт **изменения строк** («в таблице X вставлена строка …»): можно реплицировать отдельные таблицы, на другую версию и даже на другую систему. В PostgreSQL ведущий публикует таблицы (`PUBLICATION`), приёмник подписывается (`SUBSCRIPTION`). Для эксперимента подписчик — другая база того же сервера (ведущий настроен с `wal_level = logical`):

```text
subscriber> SELECT * FROM di11.docs;
 id |     name
----+--------------
  1 | existing row
(1 row)
publisher> INSERT INTO docs VALUES (2, 'two'), (3, 'three');
publisher> UPDATE docs SET name = 'TWO' WHERE id = 2;
publisher> DELETE FROM docs WHERE id = 3;
subscriber> SELECT * FROM di11.docs ORDER BY id;
 id |     name
----+--------------
  1 | existing row
  2 | TWO
(2 rows)
subscriber> INSERT INTO di11.docs VALUES (10, 'local row on the subscriber');
subscriber> SELECT * FROM di11.docs ORDER BY id;
 id |            name
----+-----------------------------
  1 | existing row
  2 | TWO
 10 | local row on the subscriber
(3 rows)
```

Подписчик получил уже существующую строку при подписке (**начальная копия**), а затем `INSERT`, `UPDATE` и `DELETE`: после изменений на подписчике остались строки 1 и 2 (`TWO`), строка 3 удалена. Локальная строка 10, добавленная на подписчике, остаётся: логическая репликация не мешает писать в приёмник (но конфликты, например по ключу, остановят применение).

Под капотом лежит **логическое декодирование** (logical decoding): журнал (WAL) разбирается в поток изменений строк. Плагин `test_decoding` показывает его в читаемом виде:

```text
publisher> INSERT INTO items VALUES (7, 'seven');
publisher> UPDATE items SET name = 'SEVEN' WHERE id = 7;
publisher> SELECT data FROM pg_logical_slot_get_changes('td_slot', NULL, NULL);
                            data
------------------------------------------------------------
 BEGIN 3336
 table di11.items: INSERT: id[integer]:7 name[text]:'seven'
 COMMIT 3336
 BEGIN 3337
 table di11.items: UPDATE: id[integer]:7 name[text]:'SEVEN'
 COMMIT 3337
(6 rows)
```

Каждая транзакция — `BEGIN … COMMIT`, внутри — `INSERT`/`UPDATE` с именами столбцов и значениями. Потребители такого потока — не только реплики, но и системы доставки изменений (change data capture, CDC) в [Kafka](../../../kafka/overview.ru.md) и поисковые индексы.

| | Физическая | Логическая |
|---|---|---|
| Что передаётся | байты журнала | изменения строк |
| Реплика | точная копия сервера, только чтение | отдельная база, можно писать |
| Версии | та же основная версия | разные версии, даже разные СУБД |
| Часть данных | нет (весь кластер) | да (выбранные таблицы) |
| Структура (DDL) | реплицируется (байты) | не реплицируется |
| Нагрузка | малая | выше (разбор и применение) |

## Слоты репликации и накопление журнала

**Слот** гарантирует, что ведущий не удалит журнал, который реплика ещё не получила. Обратная сторона: если реплика исчезла, а слот остался, журнал **копится бесконечно** и может заполнить диск. Состояние слотов видно в `pg_replication_slots`; ненужные слоты удаляют (`pg_drop_replication_slot`). Ограничение — `max_slot_wal_keep_size`.

## Аномалии чтения с реплик и как с ними жить

| Аномалия | Решение |
|---|---|
| Не вижу собственную запись | читать свои данные с ведущего (или с реплики, которая догнала позицию журнала записи) |
| Время идёт назад (разные реплики) | привязать пользователя к одной реплике |
| Устаревшие отчёты | допустить заранее (ограничение лага), мониторить задержку |
| Чтение сразу после записи в другом запросе | передавать позицию журнала (LSN) и ждать её на реплике |

## Чек-лист эксплуатации

- Мониторьте лаг (`pg_stat_replication`, на реплике — разность `pg_last_wal_receive_lsn` и `pg_last_wal_replay_lsn`) и слоты репликации.
- После переключения отгораживайте старого ведущего и проверьте линии времени.
- Читайте с реплики только то, что допускает устаревание; остальное — с ведущего.
- Для критичных данных используйте синхронную репликацию с кворумом.
- Регулярно проверяйте, что реплики восстанавливаются: резервные копии и реплики — разные вещи (ошибочный `DELETE` реплицируется).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: High Availability, Load Balancing, and Replication](https://www.postgresql.org/docs/17/high-availability.html)
- [PostgreSQL 17: Log-Shipping Standby Servers](https://www.postgresql.org/docs/17/warm-standby.html)
- [PostgreSQL 17: pg_basebackup](https://www.postgresql.org/docs/17/app-pgbasebackup.html)
- [PostgreSQL 17: Logical Replication](https://www.postgresql.org/docs/17/logical-replication.html)
- [PostgreSQL 17: Logical Decoding](https://www.postgresql.org/docs/17/logicaldecoding.html)
- [PostgreSQL 17: Synchronous Commit (synchronous_commit)](https://www.postgresql.org/docs/17/runtime-config-wal.html#GUC-SYNCHRONOUS-COMMIT)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 5 (O'Reilly)
- Alex Petrov. Database Internals, part II (O'Reilly)
