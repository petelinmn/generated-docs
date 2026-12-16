---
title: "Производительность PL/SQL"
lang: ru
track: plsql
kind: module
doc: overview
slug: 12-performance
part: 3
levels: [1, 2, 3, 4]
tags: [plsql, performance, context-switch, result-cache, udf-pragma, nocopy, plsql-warnings]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Производительность PL/SQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

Главные потери в PL/SQL — не в вычислениях, а на границе с SQL: построчные циклы и функции в запросах. Сначала переписывают на SQL и пачки, потом кэшируют (`RESULT_CACHE`, кэш скалярного подзапроса), и только потом настраивают мелочи: типы, `NOCOPY`, компиляцию. Всё — после измерения.

## Ключевые идеи

- Сначала измерить
- Дорога граница SQL и PL/SQL
- Кэшировать повторные вычисления
- `DETERMINISTIC` — обещание программиста
- `NOCOPY` меняет семантику
- Предупреждения компилятора бесплатны

## Минимальный пример

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, grp NUMBER);
INSERT INTO t SELECT level, MOD(level, 10) FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE OR REPLACE PACKAGE stats_pkg IS
  g_calls PLS_INTEGER := 0;
END;
/
CREATE OR REPLACE FUNCTION label_of(p_grp NUMBER) RETURN VARCHAR2 IS
BEGIN
  stats_pkg.g_calls := stats_pkg.g_calls + 1;
  RETURN 'group ' || p_grp;
END;
/
```

```sql
DECLARE
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
  v_n NUMBER;
BEGIN
  stats_pkg.g_calls := 0;
  SELECT COUNT(label_of(grp)) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('function per row: ' || stats_pkg.g_calls || ' calls, '
    || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  v_start := DBMS_UTILITY.GET_TIME;
  SELECT COUNT('group ' || grp) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('expression in SQL: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
END;
/
```

```text
function per row: 100000 calls, .12 s
expression in SQL: .01 s

PL/SQL procedure successfully completed.
```

## Когда это нужно

- **Нужно:** когда измерение показало, что узкое место в PL/SQL.
- **Не нужно:** заранее.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | переключения и типы |
| [2. Продвинутая](advanced.ru.md) | кэш подзапроса, `RESULT_CACHE`, `UDF` |
| [3. Экспертная](expert.ru.md) | `NOCOPY`, предупреждения, компиляция, профиль |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: транзакции](../11-transactions-in-plsql/overview.ru.md)
- [Следующий модуль: объектные типы](../13-object-types-and-pipelined/overview.ru.md)
- [Oracle: диагностика производительности](../../../oracle/modules/10-performance-diagnostics/overview.ru.md)
- [Oracle: курсоры и Shared Pool](../../../oracle/modules/07-cursors-and-shared-pool/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
