---
title: "Упражнения: диагностика производительности"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 10-performance-diagnostics
part: 2
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
status: draft
updated: 2026-12-16
---

# Упражнения: диагностика производительности

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Найти ожидание

Выполните паузу и найдите её в ожиданиях сеанса.

<details><summary>Подсказка</summary>

`V$SESSION_EVENT`.

</details>

<details><summary>Решение</summary>

```sql
BEGIN
  DBMS_SESSION.SLEEP(2);
END;
/
SELECT event, wait_class, total_waits, ROUND(time_waited / 100) AS seconds FROM v$session_event
WHERE sid = SYS_CONTEXT('USERENV', 'SID') AND event = 'PL/SQL lock timer';
```

</details>

## 2. Дорогой запрос

Выполните запрос и посмотрите его буферы.

<details><summary>Подсказка</summary>

`V$SQL`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE t AS SELECT level AS id, MOD(level, 10) AS g FROM dual CONNECT BY level <= 200000;
SELECT /* heavy */ COUNT(*) FROM t a WHERE EXISTS (SELECT 1 FROM t b WHERE b.g = a.g AND b.id = a.id);
SELECT sql_text, executions, buffer_gets, rows_processed FROM v$sql
WHERE sql_text LIKE 'SELECT /* heavy */%' AND parsing_schema_name = 'LEARN';
```

</details>

## 3. Подписать сеанс

Задайте модуль и действие.

<details><summary>Подсказка</summary>

`DBMS_APPLICATION_INFO`.

</details>

<details><summary>Решение</summary>

```sql
BEGIN
  DBMS_APPLICATION_INFO.SET_MODULE(module_name => 'billing', action_name => 'close-day');
END;
/
SELECT module, action FROM v$session WHERE sid = SYS_CONTEXT('USERENV', 'SID');
```

</details>
