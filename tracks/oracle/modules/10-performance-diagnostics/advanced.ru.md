---
title: "Диагностика производительности: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 10-performance-diagnostics
part: 2
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Диагностика производительности: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Время сеанса

```sql
CREATE TABLE t AS SELECT level AS id, MOD(level, 10) AS g FROM dual CONNECT BY level <= 200000;
SELECT /* heavy */ COUNT(*) FROM t a WHERE EXISTS (SELECT 1 FROM t b WHERE b.g = a.g AND b.id = a.id);
SELECT sql_text, executions, buffer_gets, rows_processed FROM v$sql
WHERE sql_text LIKE 'SELECT /* heavy */%' AND parsing_schema_name = 'LEARN';
```

```sql
SELECT stat_name, ROUND(value / 1000) AS milliseconds FROM v$sess_time_model
WHERE sid = SYS_CONTEXT('USERENV', 'SID') AND stat_name IN ('DB time', 'DB CPU', 'sql execute elapsed time')
ORDER BY value DESC;
```

```text
STAT_NAME                                MILLISECONDS
---------------------------------------- ------------
DB CPU                                            255
DB time                                           254
sql execute elapsed time                          221
```

`DB time` — время работы на сервере: CPU плюс ожидания. Если `DB CPU` составляет почти весь `DB time`, сеанс занят вычислениями и чтением из памяти.

## Подписывайте сеансы

```sql
BEGIN
  DBMS_APPLICATION_INFO.SET_MODULE(module_name => 'billing', action_name => 'close-day');
END;
/
SELECT module, action FROM v$session WHERE sid = SYS_CONTEXT('USERENV', 'SID');
```

```text
PL/SQL procedure successfully completed.

MODULE       ACTION
------------ ------------
billing      close-day
```

`DBMS_APPLICATION_INFO` (и свойства драйвера) позволяют увидеть в `V$SESSION` и отчётах, какая часть приложения нагружает базу.

## История: ASH и AWR

```sql
SELECT COUNT(*) AS samples_exist FROM v$active_session_history WHERE ROWNUM <= 1;
```

```text
SAMPLES_EXIST
-------------
            1
```

```sql
SELECT name, value FROM v$parameter WHERE name IN ('statistics_level', 'control_management_pack_access') ORDER BY name;
```

```text
NAME                                          VALUE
--------------------------------------------- --------------------
control_management_pack_access                DIAGNOSTIC+TUNING
statistics_level                              TYPICAL
```

ASH раз в секунду сохраняет, что делает каждый активный сеанс; AWR раз в час делает снимки статистики. Отчёт AWR строят скриптом `@?/rdbms/admin/awrrpt.sql` — сравнивают два снимка. Без лицензии используют Statspack.

## Частые ошибки

- Менять параметры, не измерив, где время.
- Судить по «buffer cache hit ratio».
- Смотреть суммарную статистику с момента запуска вместо интервала проблемы.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Performance Tuning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgdba/index.html)
- [PL/SQL Packages: DBMS_MONITOR](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_MONITOR.html)
- [PL/SQL Packages: DBMS_APPLICATION_INFO](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_APPLICATION_INFO.html)
