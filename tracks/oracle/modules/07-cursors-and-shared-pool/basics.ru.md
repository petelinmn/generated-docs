---
title: "Курсоры и Shared Pool: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 07-cursors-and-shared-pool
part: 2
tags: [oracle, shared-pool, parsing, bind-variable, adaptive-cursor-sharing, cursor-sharing]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Курсоры и Shared Pool: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Архитектура Oracle](../01-architecture/basics.ru.md), [Оптимизатор и статистика](../06-optimizer-and-statistics/basics.ru.md) · **Время:** ~4 ч

Модуль о разборе запросов и о том, почему приложениям нужны связанные переменные. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

100 000 строк, `error` у ста из них; на `status` есть индекс и гистограмма.

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, status VARCHAR2(10), pad VARCHAR2(50));
INSERT INTO t SELECT level, CASE WHEN level <= 100 THEN 'error' ELSE 'ok' END, RPAD('x', 50, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE INDEX t_status_ix ON t (status);
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR COLUMNS SIZE 254 status'); END;
/
```

```text
Table created.

100000 rows created.

Commit complete.

Index created.

PL/SQL procedure successfully completed.
```

## Тексты должны совпадать

```sql
SELECT COUNT(*) FROM t WHERE id = 1;
select count(*) from t where id = 1;
SELECT COUNT(*)  FROM t WHERE id = 1;
SELECT sql_text, executions FROM v$sql
WHERE UPPER(sql_text) LIKE 'SELECT COUNT(*)%FROM T WHERE ID = 1' AND parsing_schema_name = 'LEARN'
ORDER BY sql_text;
```

```text
  COUNT(*)
----------
         1

  COUNT(*)
----------
         1

  COUNT(*)
----------
         1

SQL_TEXT                         EXECUTIONS
-------------------------------- ----------
SELECT COUNT(*)  FROM t WHERE id          1
 = 1

SELECT COUNT(*) FROM t WHERE id           1
= 1

select count(*) from t where id           1
= 1
```

Три «одинаковых» запроса дали три курсора: регистр и пробелы — часть ключа. Отсюда правило: формируйте SQL в приложении одинаково и передавайте значения переменными.

## Связанные переменные против литералов

```sql
DECLARE
  v_n NUMBER;
  FUNCTION hard_parses RETURN NUMBER IS
    v NUMBER;
  BEGIN
    SELECT s.value INTO v FROM v$mystat s JOIN v$statname n ON n.statistic# = s.statistic#
    WHERE n.name = 'parse count (hard)';
    RETURN v;
  END;
BEGIN
  v_n := hard_parses;
  FOR i IN 1..1000 LOOP
    EXECUTE IMMEDIATE 'SELECT /* a */ id FROM t WHERE id = ' || i;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('literals: hard parses ' || CASE WHEN hard_parses - v_n >= 1000 THEN '>= 1000' ELSE '< 1000' END);
  v_n := hard_parses;
  FOR i IN 1..1000 LOOP
    EXECUTE IMMEDIATE 'SELECT /* b */ id FROM t WHERE id = :id' USING i;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('binds: hard parses ' || CASE WHEN hard_parses - v_n < 20 THEN '< 20' ELSE '>= 20' END);
END;
/
```

```text
literals: hard parses >= 1000
binds: hard parses < 20

PL/SQL procedure successfully completed.
```

Тысяча разных литералов — тысяча жёстких разборов; с переменной `:id` разбор один. Жёсткий разбор дорог: CPU и защёлки Shared Pool не масштабируются с числом сеансов.

## Что запомнить

- Курсор переиспользуется по точному тексту
- Связанные переменные — по умолчанию
- Жёсткий разбор не масштабируется
- Первый разбор подсматривает значение
- Один запрос может иметь несколько планов
- DDL инвалидирует курсоры

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [SQL Tuning Guide: Improving Real-World Performance Through Cursor Sharing](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/improving-rwp-cursor-sharing.html)
- [Database Concepts: Memory Architecture (Shared Pool)](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/memory-architecture.html)
- [Database Reference: CURSOR_SHARING](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/CURSOR_SHARING.html)
