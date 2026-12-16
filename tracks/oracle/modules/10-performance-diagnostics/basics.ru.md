---
title: "Диагностика производительности: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 10-performance-diagnostics
part: 2
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Диагностика производительности: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Планы выполнения](../05-execution-plans/basics.ru.md), [Курсоры и Shared Pool](../07-cursors-and-shared-pool/basics.ru.md) · **Время:** ~4 ч

Модуль о том, как найти причину медленной работы. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Ожидания сеанса

```sql
BEGIN
  DBMS_SESSION.SLEEP(2);
END;
/
SELECT event, wait_class, total_waits, ROUND(time_waited / 100) AS seconds FROM v$session_event
WHERE sid = SYS_CONTEXT('USERENV', 'SID') AND event = 'PL/SQL lock timer';
```

```text
PL/SQL procedure successfully completed.

EVENT                              WAIT_CLASS     TOTAL_WAITS    SECONDS
---------------------------------- -------------- ----------- ----------
PL/SQL lock timer                  Idle                     1          2
```

Каждое ожидание имеет имя и класс. `Idle` — сеансу нечего делать, его при диагностике отбрасывают.

```sql
SELECT wait_class, COUNT(*) AS events FROM v$event_name GROUP BY wait_class ORDER BY events DESC FETCH FIRST 6 ROWS ONLY;
```

```text
WAIT_CLASS         EVENTS
-------------- ----------
Other                1725
Idle                  174
Cluster                89
User I/O               82
Concurrency            79
Administrative         61

6 rows selected.
```

## Тяжёлые запросы

```sql
CREATE TABLE t AS SELECT level AS id, MOD(level, 10) AS g FROM dual CONNECT BY level <= 200000;
SELECT /* heavy */ COUNT(*) FROM t a WHERE EXISTS (SELECT 1 FROM t b WHERE b.g = a.g AND b.id = a.id);
SELECT sql_text, executions, buffer_gets, rows_processed FROM v$sql
WHERE sql_text LIKE 'SELECT /* heavy */%' AND parsing_schema_name = 'LEARN';
```

```text
Table created.

  COUNT(*)
----------
    200000

SQL_TEXT                         EXECUTIONS BUFFER_GETS ROWS_PROCESSED
-------------------------------- ---------- ----------- --------------
SELECT /* heavy */ COUNT(*) FROM          1         744              1
 t a WHERE EXISTS (SELECT 1 FROM
 t b WHERE b.g = a.g AND b.id =
a.id)
```

`V$SQL` показывает выполнения, чтения из кэша (`buffer_gets`) и строки. Много буферов на одну возвращённую строку — кандидат на индекс или переписывание.

## Что запомнить

- Ищите, где тратится время
- DB time = CPU + ожидания
- Idle отбрасывают
- Подписывайте сеансы
- AWR/ASH — платные в EE
- Измеряйте до и после

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Performance Tuning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgdba/index.html)
- [PL/SQL Packages: DBMS_MONITOR](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_MONITOR.html)
- [PL/SQL Packages: DBMS_APPLICATION_INFO](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_APPLICATION_INFO.html)
