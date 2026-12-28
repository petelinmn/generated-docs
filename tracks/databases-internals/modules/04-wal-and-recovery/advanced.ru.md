---
title: "WAL и восстановление: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 04-wal-and-recovery
part: 1
tags: [wal, write-ahead-log, crash-recovery, checkpoint, aries, fsync, full-page-writes, group-commit, lsn, steal-no-force]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# WAL и восстановление: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Контрольные точки

Без ограничений журнал для восстановления пришлось бы повторять с момента создания базы. **Контрольная точка** (checkpoint) сбрасывает все грязные страницы на диск и записывает в журнал отметку: «всё, что было до этой позиции, уже на диске». Восстановление начинается с этой позиции (`redo starts at` в логе выше), а более старые сегменты журнала можно удалить.

```sql
SELECT checkpoint_lsn, redo_lsn, timeline_id FROM pg_control_checkpoint();
```

```text
 checkpoint_lsn |  redo_lsn  | timeline_id
----------------+------------+-------------
 0/87F79A50     | 0/87F799F8 |           1
(1 row)
```

`checkpoint_lsn` — позиция записи о контрольной точке, `redo_lsn` — позиция, с которой начнётся повтор. Контрольная точка запускается раз в `checkpoint_timeout` (по умолчанию 300 с) или когда журнал достигает `max_wal_size`. Чаще — короче восстановление, но больше записи страниц и больше полных образов (см. ниже).

Текущая позиция записи в журнал и файл сегмента:

```sql
SELECT pg_current_wal_lsn() AS a \gset
SELECT pg_current_wal_insert_lsn() >= :'a'::pg_lsn AS insert_ge_write, pg_walfile_name(:'a') AS wal_file;
```

```text
 insert_ge_write |         wal_file
-----------------+--------------------------
 t               | 000000010000000000000088
(1 row)
```

Имя файла `000000010000000000000088` — это временная линия (`00000001`) и номер сегмента.

## Полные образы страниц

Страница 8 КБ пишется ОС частями по 512 байт или 4 КБ: при сбое в середине записи на диске может оказаться «рваная» страница, часть старая, часть новая (torn page). Повторять изменения поверх такой страницы нельзя. Поэтому при **первом изменении страницы после контрольной точки** PostgreSQL записывает в журнал **полный образ страницы** (full-page image, FPI; параметр `full_page_writes`). Он виден в таблице выше: первая вставка записала образ (`fpi_length` 420 и 260), вторая — только саму запись.

Разница в размере журнала для одного обновления до и после образа:

```sql
CHECKPOINT;
SELECT pg_current_wal_lsn() AS a \gset
UPDATE acct SET bal = bal + 1 WHERE id = 5;
SELECT pg_current_wal_lsn() AS b \gset
UPDATE acct SET bal = bal + 1 WHERE id = 5;
SELECT pg_current_wal_lsn() AS c \gset
SELECT (:'b'::pg_lsn - :'a'::pg_lsn) AS first_update_bytes, (:'c'::pg_lsn - :'b'::pg_lsn) AS second_update_bytes;
```

```text
 first_update_bytes | second_update_bytes
--------------------+---------------------
                600 |                 112
(1 row)
```

Первое обновление после контрольной точки заняло 600 байт, второе — 112: почти всё — образ страницы. Отсюда два следствия: частые контрольные точки раздувают журнал (после каждой точки образы пишутся заново), а массовые изменения после неё «дороги» в первый заход. Объём журнала для вставки десяти тысяч строк в таблицу с индексом:

```sql
SELECT pg_current_wal_lsn() AS a \gset
INSERT INTO acct SELECT g, 0 FROM generate_series(1001, 11000) g;
SELECT pg_current_wal_lsn() AS b \gset
SELECT pg_size_pretty(:'b'::pg_lsn - :'a'::pg_lsn) AS wal_for_10000_rows;
```

```text
 wal_for_10000_rows
--------------------
 1274 kB
(1 row)
```

## Асинхронный коммит

`synchronous_commit = off` не заставляет ждать `fsync`: `COMMIT` возвращается сразу, а журнал сбрасывается фоновым процессом через короткий промежуток. Если сервер упадёт, **последние подтверждённые транзакции могут пропасть**, но база останется согласованной (PostgreSQL не нарушает порядок). Это компромисс между задержкой и потерей последних миллисекунд; его делают для некритичных данных, и параметр можно менять на уровне сессии или транзакции. Групповой коммит в PostgreSQL включён всегда: параллельные коммиты делят один `fsync`.

## ARIES: три фазы восстановления

Классический алгоритм ARIES (используется с вариациями в SQL Server, InnoDB, DB2) выполняет три прохода по журналу:

1. **Анализ** — от последней контрольной точки определяет, какие страницы были «грязными» и какие транзакции не завершились;
2. **Redo** — **повторяет историю**: применяет все записи, которых нет на страницах (`page_lsn < lsn` записи), в том числе незавершённых транзакций;
3. **Undo** — откатывает проигравшие транзакции, при этом каждый откат тоже записывается в журнал (compensation log records, CLR), чтобы авария в середине отката не привела к повторному откату.

Разбор из базовой теории повторяет эту структуру в упрощённом виде (анализ — поиск незавершённых транзакций, затем redo и undo). Принцип «повторить всё, затем откатить проигравших» позволяет работать с блокировками уровня строки: страницы могут содержать изменения разных транзакций.

## PostgreSQL: redo без undo

PostgreSQL устроен иначе. Он не обновляет строки на месте — `UPDATE` создаёт новую версию, а старая остаётся ([модуль 01](../01-storage-and-pages/basics.ru.md), [модуль 07](../07-mvcc/basics.ru.md)). Незавершённая транзакция оставляет на страницах версии строк, невидимые остальным, потому что её идентификатор не зафиксирован. Откат при восстановлении не нужен: достаточно считать эту транзакцию прерванной, а лишние версии потом уберёт `VACUUM`. Поэтому восстановление PostgreSQL — **только redo**, и строка `never committed` пропала без отката.

> ⚠️ Проверить: описание ARIES в SQL Server, InnoDB и DB2 дано по документации и учебникам; в этой среде запускался только PostgreSQL.

## Что журнал даёт кроме восстановления

- **Архив и PITR**: архив сегментов WAL плюс базовая копия позволяют восстановить базу на любой момент времени (`recovery_target_time`).
- **Репликация**: реплика применяет тот же поток записей ([модуль 11](../11-replication/basics.ru.md)); логическая репликация расшифровывает его в изменения строк (`wal_level = logical`).
- **Отладка**: `pg_walinspect` и утилита `pg_waldump` показывают записи журнала, как в примерах выше.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Reliability and the Write-Ahead Log](https://www.postgresql.org/docs/17/wal.html)
- [PostgreSQL 17: WAL Configuration](https://www.postgresql.org/docs/17/wal-configuration.html)
- [PostgreSQL 17: pg_walinspect](https://www.postgresql.org/docs/17/pgwalinspect.html)
- [PostgreSQL 17: Asynchronous Commit](https://www.postgresql.org/docs/17/wal-async-commit.html)
- [PostgreSQL 17: Write Ahead Log settings (full_page_writes, wal_level)](https://www.postgresql.org/docs/17/runtime-config-wal.html)
- Mohan et al. ARIES: A Transaction Recovery Method Supporting Fine-Granularity Locking, TODS, 1992
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
