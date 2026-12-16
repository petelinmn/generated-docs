---
title: "Упражнения: оптимизатор и статистика"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 06-optimizer-and-statistics
part: 2
tags: [oracle, optimizer, statistics, histogram, cardinality, hint, dbms-stats]
status: draft
updated: 2026-12-16
---

# Упражнения: оптимизатор и статистика

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Увидеть перекос

Сравните оценку для `status = 'error'` без гистограммы и с ней.

<details><summary>Подсказка</summary>

`method_opt`.

</details>

<details><summary>Решение</summary>

```sql
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR COLUMNS SIZE 254 status'); END;
/
SELECT column_name, num_distinct, histogram FROM user_tab_col_statistics WHERE table_name = 'T' AND column_name = 'STATUS';
EXPLAIN PLAN FOR SELECT * FROM t WHERE status = 'error';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +COST'));
EXPLAIN PLAN FOR SELECT * FROM t WHERE status = 'ok';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +COST'));
```

</details>

## 2. Связанные столбцы

Исправьте оценку для города и страны.

<details><summary>Подсказка</summary>

Расширенная статистика.

</details>

<details><summary>Решение</summary>

```sql
DECLARE
  v VARCHAR2(100);
BEGIN
  v := DBMS_STATS.CREATE_EXTENDED_STATS(USER, 'T', '(city, country)');
  DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR ALL COLUMNS SIZE 254');
END;
/
EXPLAIN PLAN FOR SELECT * FROM t WHERE city = 'Perm' AND country = 'RU';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS'));
```

</details>

## 3. Отчёт по хинтам

Напишите заведомо неверный хинт и найдите это в отчёте.

<details><summary>Подсказка</summary>

`+HINT_REPORT`.

</details>

<details><summary>Решение</summary>

```sql
EXPLAIN PLAN FOR SELECT /*+ FULL(t) */ * FROM t WHERE id = 1;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC'));
EXPLAIN PLAN FOR SELECT /*+ FULL(typo) */ * FROM t WHERE id = 1;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +HINT_REPORT'));
```

</details>
