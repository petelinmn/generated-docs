---
title: "Упражнения: индексы"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 04-indexes
part: 1
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
status: draft
updated: 2026-12-16
---

# Упражнения: индексы

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Увидеть разницу

Получите план запроса по `customer_id` до и после создания индекса.

<details><summary>Подсказка</summary>

`EXPLAIN PLAN` и `DBMS_XPLAN.DISPLAY`.

</details>

<details><summary>Решение</summary>

```sql
CREATE INDEX orders_customer_ix ON orders (customer_id);
EXPLAIN PLAN FOR SELECT * FROM orders WHERE customer_id = 42;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +PREDICATE'));
```

</details>

## 2. Регистронезависимый поиск

Сделайте поиск по `email` без учёта регистра индексным.

<details><summary>Подсказка</summary>

Индекс по `UPPER(email)`.

</details>

<details><summary>Решение</summary>

```sql
CREATE INDEX orders_email_ix ON orders (email);
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
CREATE INDEX orders_email_up_ix ON orders (UPPER(email));
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

</details>

## 3. Частичная уникальность

Запретите повтор `email` только среди неудалённых записей.

<details><summary>Подсказка</summary>

Выражение `CASE`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE users_t (id NUMBER, email VARCHAR2(50), deleted CHAR(1));
CREATE UNIQUE INDEX users_live_email_ix ON users_t (CASE WHEN deleted IS NULL THEN LOWER(email) END);
INSERT INTO users_t VALUES (1, 'a@x.io', NULL);
INSERT INTO users_t VALUES (2, 'A@X.IO', 'Y');
INSERT INTO users_t VALUES (3, 'A@x.io', NULL);
```

</details>
