---
title: "Курсоры и Shared Pool"
lang: ru
track: oracle
kind: module
doc: overview
slug: 07-cursors-and-shared-pool
part: 2
levels: [1, 2, 3, 4]
tags: [oracle, shared-pool, parsing, bind-variable, adaptive-cursor-sharing, cursor-sharing]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Курсоры и Shared Pool

🌐 **Русский** · [English](overview.en.md)

## Коротко

Разобранный запрос живёт в Shared Pool как **курсор** и переиспользуется по точному совпадению текста. Связанные переменные дают один курсор на все значения, литералы — курсор на каждое. Для перекошенных данных Oracle умеет **adaptive cursor sharing**: несколько планов одного запроса.

## Ключевые идеи

- Курсор переиспользуется по точному тексту
- Связанные переменные — по умолчанию
- Жёсткий разбор не масштабируется
- Первый разбор подсматривает значение
- Один запрос может иметь несколько планов
- DDL инвалидирует курсоры

## Минимальный пример

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, status VARCHAR2(10), pad VARCHAR2(50));
INSERT INTO t SELECT level, CASE WHEN level <= 100 THEN 'error' ELSE 'ok' END, RPAD('x', 50, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE INDEX t_status_ix ON t (status);
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR COLUMNS SIZE 254 status'); END;
/
```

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

## Когда это нужно

- **Нужно:** OLTP-приложения с большим числом коротких запросов.
- **Особенно:** при высоком CPU и ожиданиях `library cache` / `shared pool`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | курсор и связанные переменные |
| [2. Продвинутая](advanced.ru.md) | bind peeking и adaptive cursor sharing |
| [3. Экспертная](expert.ru.md) | виды разбора, `CURSOR_SHARING`, инвалидация |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Предыдущий модуль: оптимизатор](../06-optimizer-and-statistics/overview.ru.md)
- [Следующий модуль: секционирование](../08-partitioning/overview.ru.md)
- [PL/SQL: курсоры](../../../plsql/modules/03-cursors/overview.ru.md)
- [PL/SQL: динамический SQL](../../../plsql/modules/10-dynamic-sql/overview.ru.md)
- [SQL: SQL в приложениях](../../../sql/modules/16-sql-in-applications/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
