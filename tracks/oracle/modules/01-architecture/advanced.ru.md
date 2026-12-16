---
title: "Архитектура Oracle: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 01-architecture
part: 1
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Архитектура Oracle: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Память: SGA и PGA

**SGA** (system global area) — общая память экземпляра. **PGA** (program global area) — личная память каждого серверного процесса: сортировки, хеш-соединения, переменные сеанса.

```sql
SELECT name, ROUND(bytes / 1024 / 1024) AS mb FROM v$sgainfo
WHERE name IN ('Buffer Cache Size', 'Shared Pool Size', 'Redo Buffers', 'Maximum SGA Size')
ORDER BY bytes DESC;
```

```text
NAME                               MB
-------------------------- ----------
Maximum SGA Size                 1529
Buffer Cache Size                1104
Shared Pool Size                  384
Redo Buffers                        4
```

| Область SGA | Что хранит |
|---|---|
| Buffer Cache | копии блоков данных; читают и меняют блоки здесь |
| Shared Pool | разобранные запросы и планы, код PL/SQL, кэш словаря |
| Redo Buffers | записи об изменениях до записи в журнал |

## Фоновые процессы

```sql
SELECT pname FROM v$process
WHERE pname IN ('PMON', 'SMON', 'DBW0', 'LGWR', 'CKPT', 'MMON', 'RECO')
ORDER BY pname;
```

```text
PNAME
-----
CKPT
DBW0
LGWR
MMON
PMON
RECO
SMON

7 rows selected.
```

| Процесс | Задача |
|---|---|
| `DBW0` | пишет изменённые блоки из кэша в файлы данных |
| `LGWR` | пишет redo в журнал; `COMMIT` ждёт его |
| `CKPT` | отмечает контрольные точки |
| `SMON` | восстановление экземпляра после сбоя |
| `PMON` | убирает за упавшими процессами |
| `MMON` | собирает статистику диагностики |

`COMMIT` не ждёт записи блоков данных: достаточно, чтобы на диске оказался redo. Поэтому фиксация быстрая, а `DBW0` пишет блоки позже.

## Словарь данных

Всё о своих объектах — в представлениях `USER_*`; `ALL_*` показывает доступное вам, `DBA_*` — всю базу. Представления `V$` показывают состояние работающего экземпляра.

```sql
CREATE VIEW v_small AS SELECT id FROM t WHERE id < 10;
SELECT object_name, object_type, status FROM user_objects ORDER BY object_name;
SELECT column_name, data_type, data_length FROM user_tab_columns WHERE table_name = 'T' ORDER BY column_id;
```

```text
View created.

OBJECT_NAME    OBJECT_TYPE  STATUS
-------------- ------------ -------
T              TABLE        VALID
V_SMALL        VIEW         VALID

COLUMN_NAME  DATA_TYPE    DATA_LENGTH
------------ ------------ -----------
ID           NUMBER                22
PAD          VARCHAR2             100
```

## Регистр имён

```sql
CREATE TABLE "MixedCase" (x NUMBER);
SELECT table_name FROM user_tables ORDER BY table_name;
SELECT * FROM MixedCase;
```

```text
Table created.

TABLE_NAME
--------------
MixedCase
T

SELECT * FROM MixedCase
              *
ERROR at line 1:
ORA-00942: table or view "LEARN"."MIXEDCASE" does not exist
Help: https://docs.oracle.com/error-help/db/ora-00942/
```

Имена без кавычек Oracle приводит к **верхнему** регистру. Имя в кавычках сохраняется как есть, и дальше писать его придётся только в кавычках. PostgreSQL, наоборот, приводит к нижнему.

## Частые ошибки

- Подключаться к `CDB$ROOT` (сервис `FREE`) вместо PDB (`FREEPDB1`) и создавать объекты там.
- Работать под `SYS` или `SYSTEM`.
- Создавать таблицы с именами в кавычках.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Concepts: Introduction](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/introduction-to-oracle-database.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
- [Database Concepts: Memory Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/memory-architecture.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
- [Database Concepts: Logical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Free: Licensing Restrictions](https://docs.oracle.com/en/database/oracle/oracle-database/26/xeinl/licensing-restrictions.html)
