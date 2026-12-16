---
title: "Упражнения: секционирование"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 08-partitioning
part: 2
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
status: draft
updated: 2026-12-16
---

# Упражнения: секционирование

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Отсечение

Запрос за февраль должен читать одну секцию.

<details><summary>Подсказка</summary>

Полуинтервал по `sold`.

</details>

<details><summary>Решение</summary>

```sql
EXPLAIN PLAN FOR SELECT SUM(amount) FROM sales WHERE sold >= DATE '2026-02-01' AND sold < DATE '2026-03-01';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PARTITION'));
EXPLAIN PLAN FOR SELECT SUM(amount) FROM sales WHERE TO_CHAR(sold, 'YYYY-MM') = '2026-02';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PARTITION'));
```

</details>

## 2. Индексы

Создайте локальный и глобальный индексы и проверьте статус.

<details><summary>Подсказка</summary>

`USER_INDEXES`.

</details>

<details><summary>Решение</summary>

```sql
CREATE INDEX sales_region_local ON sales (region) LOCAL;
CREATE INDEX sales_id_global ON sales (id);
SELECT index_name, partitioned, status FROM user_indexes WHERE table_name = 'SALES' ORDER BY 1;
```

</details>

## 3. Безопасное удаление

Удалите секцию, не ломая глобальный индекс.

<details><summary>Подсказка</summary>

`UPDATE GLOBAL INDEXES`.

</details>

<details><summary>Решение</summary>

```sql
ALTER INDEX sales_id_global REBUILD;
ALTER TABLE sales DROP PARTITION FOR (DATE '2026-02-15') UPDATE GLOBAL INDEXES;
SELECT index_name, status, orphaned_entries FROM user_indexes WHERE table_name = 'SALES' ORDER BY 1;
SELECT COUNT(*) AS rows_left FROM sales;
```

</details>
