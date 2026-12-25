---
title: "Репликация: экспертная теория"
lang: ru
track: postgresql
kind: module
doc: expert
slug: 11-replication
part: 3
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Репликация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

```mermaid
flowchart LR
  B["backend"] --> W["WAL"]
  W --> S["walsender"]
  S --> R["walreceiver (standby)"]
  R --> P["startup process: replay"]
  W --> D["logical decoding"] --> A["apply worker (subscriber)"]
```

WAL делится на сегменты (по умолчанию 16 МБ). Имя файла кодирует линию времени (timeline) и позицию:

```sql
SELECT pg_current_wal_lsn(), pg_walfile_name(pg_current_wal_lsn());
```

```text
 pg_current_wal_lsn |     pg_walfile_name
--------------------+--------------------------
 0/3031E98          | 000000010000000000000003
```

Числа у вас будут другими; первые восемь цифр имени — номер линии времени.

## Справочник

### Параметры

| Параметр | По умолчанию | Где | Назначение |
|---|---|---|---|
| `wal_level` | `replica` | primary | `minimal`, `replica`, `logical`; смена требует перезапуска |
| `max_wal_senders` | `10` | primary | процессы передачи WAL |
| `max_replication_slots` | `10` | primary | число слотов |
| `wal_keep_size` | `0` | primary | запас WAL без слотов |
| `max_slot_wal_keep_size` | `-1` | primary | предел удержания слотом |
| `synchronous_standby_names` | пусто | primary | синхронные standby |
| `synchronous_commit` | `on` | сессия/транзакция | что ждать при `COMMIT` |
| `hot_standby` | `on` | standby | разрешить чтение |
| `hot_standby_feedback` | `off` | standby | сообщать primary о нужных строках |
| `max_standby_streaming_delay` | `30s` | standby | сколько ждать запрос перед отменой при конфликте |
| `primary_conninfo`, `primary_slot_name` | — | standby | подключение и слот |
| `recovery_target_timeline` | `latest` | standby | следовать за новой линией времени |
| `wal_log_hints` | `off` | primary | нужен `pg_rewind`, если нет контрольных сумм |

### Объекты и команды

| Что | Команда |
|---|---|
| физический слот | `pg_create_physical_replication_slot('name')`, `pg_basebackup -C -S` |
| удалить слот | `pg_drop_replication_slot('name')` |
| пауза применения | `pg_wal_replay_pause()`, `pg_wal_replay_resume()` |
| повышение | `pg_promote()` |
| публикация | `CREATE PUBLICATION p FOR TABLE t` / `FOR ALL TABLES` / `FOR TABLES IN SCHEMA s` |
| фильтры публикации | `WHERE (...)`, список столбцов, `publish = 'insert, update'` |
| секционированная таблица | `publish_via_partition_root` |
| подписка | `CREATE`, `ALTER ... ENABLE/DISABLE`, `ALTER ... REFRESH PUBLICATION`, `DROP SUBSCRIPTION` |
| replica identity | `ALTER TABLE t REPLICA IDENTITY DEFAULT \| USING INDEX i \| FULL \| NOTHING` |

Новую таблицу, добавленную в публикацию, подписчик начинает получать после `ALTER SUBSCRIPTION ... REFRESH PUBLICATION`.

### Прочее

- **Каскадная репликация:** standby сам отдаёт WAL следующим. Она только асинхронная.
- **Failover-слоты:** подписка с `failover = true` позволяет синхронизировать логический слот на физический standby.
- **Архивирование WAL** (`archive_mode`, `archive_command`) дополняет потоковую передачу и нужно для восстановления на момент времени.
- **`pg_rewind`** возвращает бывший primary без полной копии. Требует `wal_log_hints` или контрольных сумм, `full_page_writes` и WAL с момента расхождения.

## Конфликты на standby

Длинный запрос на standby может требовать версии строк, которые primary уже убрал `VACUUM`. По истечении `max_standby_streaming_delay` запрос отменяется. Варианты: увеличить задержку (растёт отставание) или включить `hot_standby_feedback` (на primary копятся мёртвые строки).

## Фильтры публикации

Публикация может отдавать только часть строк и столбцов. Фильтр и список столбцов для `UPDATE` и `DELETE` должны согласовываться с replica identity: если фильтр использует другой столбец, изменение отклоняется уже на издателе.

```sql
CREATE TABLE ev (id int PRIMARY KEY, region text, secret text);
CREATE PUBLICATION eu_only FOR TABLE ev (id, region) WHERE (region = 'eu');
INSERT INTO ev VALUES (1, 'eu', 's');
UPDATE ev SET region = 'us' WHERE id = 1;
```

```text
ERROR:  cannot update table "ev"
DETAIL:  Column used in the publication WHERE expression is not part of the replica identity.
```

## Подвохи

### Отменённое ожидание — не отмена транзакции

Сообщение `canceling wait for synchronous replication` означает, что строка уже зафиксирована локально. Приложение, повторившее операцию, получит дубликат.

### statement_timeout не спасает

В нашем запуске `SET statement_timeout = '2s'` не прервал ожидание синхронной реплики: помогла только отмена через `pg_cancel_backend`.

### Старый primary принимает запись

После `pg_promote()` на standby вставка на старом primary по-прежнему успешна. Расхождение нужно предотвращать снаружи.

### Слот переживает standby

Удалённый контейнер standby оставляет слот `active = f`, и WAL продолжает копиться, пока слот не удалён.

## Компромиссы и альтернативы

| Вариант | Плюс | Минус |
|---|---|---|
| Асинхронная | не замедляет запись | возможна потеря последних транзакций |
| Синхронная | подтверждённое есть на двух узлах | задержка; зависимость от standby |
| Логическая | выборочно, между версиями | без DDL и последовательностей, конфликты |
| Копия диска/томов | не зависит от СУБД | уровень инфраструктуры |
| CDC из логического декодирования | события в брокер | отдельная система, контроль слота |

## Вопросы с собеседований

**1. Что такое WAL и зачем он репликации?**

<details><summary>Ответ</summary>

Журнал изменений, записываемый раньше файлов данных. Его воспроизведение даёт копию.

</details>

**2. Физическая и логическая репликация: разница?**

<details><summary>Ответ</summary>

Физическая копирует весь кластер побайтно, реплика только читает; логическая передаёт изменения строк выбранных таблиц, подписчик пишет сам.

</details>

**3. Возможна ли потеря данных при асинхронной репликации?**

<details><summary>Ответ</summary>

Да: транзакции, подтверждённые primary, но не дошедшие до standby.

</details>

**4. Что даёт `remote_apply`?**

<details><summary>Ответ</summary>

После `COMMIT` изменение видно на синхронном standby.

</details>

**5. Подвох: что будет, если единственный синхронный standby упал?**

<details><summary>Ответ</summary>

Фиксирующие транзакции ждут. Переход в асинхронный режим автоматически не происходит.

</details>

**6. Зачем слот и чем он опасен?**

<details><summary>Ответ</summary>

Удерживает WAL для потребителя; брошенный слот заполняет диск.

</details>

**7. Реплицируется ли DDL логически?**

<details><summary>Ответ</summary>

Нет.

</details>

**8. Почему `UPDATE` на таблице без ключа в публикации даёт ошибку?**

<details><summary>Ответ</summary>

Подписчику нечем найти строку: нет replica identity.

</details>

**9. Что с последовательностями при переезде логической репликацией?**

<details><summary>Ответ</summary>

Они не реплицируются; значения выставляют вручную.

</details>

**10. Что делает `pg_promote()`?**

<details><summary>Ответ</summary>

Заканчивает восстановление, standby начинает принимать запись на новой линии времени.

</details>

**11. Что такое split brain?**

<details><summary>Ответ</summary>

Два узла одновременно принимают запись; нужен fencing.

</details>

**12. Есть ли в PostgreSQL автоматический failover?**

<details><summary>Ответ</summary>

В ядре нет; используют внешние средства.

</details>

## Чек-лист code review

- Приложение не читает с реплики то, что только что записало, без учёта отставания.
- У каждого слота есть владелец, мониторинг и предел `max_slot_wal_keep_size`.
- Изменение схемы при логической репликации идёт сначала на подписчика.
- У реплицируемых таблиц есть replica identity.
- При синхронной репликации есть не меньше двух кандидатов.
- В плане переключения описано, как изолируется старый primary.

## Шпаргалка

- Копия: `pg_basebackup -R -X stream`.
- Мониторинг: `pg_stat_replication`, `pg_replication_slots`.
- Логическая: `wal_level=logical`, `PUBLICATION`, `SUBSCRIPTION`.
- Повышение: `pg_promote()`; старый primary изолировать.

## Связанные материалы

- [Репликация: system design](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Мультирегион и восстановление](../../../system-design/modules/16-multi-region-and-dr/overview.ru.md)

## Источники

- [Replication settings](https://www.postgresql.org/docs/17/runtime-config-replication.html)
- [Hot Standby](https://www.postgresql.org/docs/17/hot-standby.html)
- [CREATE PUBLICATION](https://www.postgresql.org/docs/17/sql-createpublication.html)
- [Logical Replication Failover](https://www.postgresql.org/docs/17/logical-replication-failover.html)
- [pg_rewind](https://www.postgresql.org/docs/17/app-pgrewind.html)
