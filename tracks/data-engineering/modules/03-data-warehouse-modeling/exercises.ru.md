---
title: "Упражнения: Моделирование хранилища"
lang: ru
track: data-engineering
kind: module
doc: exercises
slug: 03-data-warehouse-modeling
part: 1
tags: [data-engineering, data-warehouse, dimensional-modeling, star-schema, scd, olap]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Упражнения: Моделирование хранилища

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Сверка

**Задача:** сравнить сумму фактов с суммой по городам.

**Ожидаемый результат:** обе 75.

<details><summary>Подсказка</summary>

Два запроса.

</details>

<details><summary>Решение</summary>

```python
a = con.execute("SELECT sum(amount) FROM fact_sales").fetchone()[0]
b = con.execute("SELECT sum(amount) FROM fact_sales JOIN dim_customer USING (customer_key)").fetchone()[0]
assert a == b, (a, b)
```

</details>

## 2. 🟡 Новая версия

**Задача:** Борис переехал в Вильнюс 1 апреля. Оформить SCD 2.

**Ожидаемый результат:** две строки Бориса, одна текущая.

<details><summary>Подсказка</summary>

`UPDATE` и `INSERT` в транзакции.

</details>

<details><summary>Решение</summary>

```sql
BEGIN;
UPDATE dim_customer SET valid_to = '2026-04-01', is_current = false
WHERE customer_id = 'boris' AND is_current;
INSERT INTO dim_customer VALUES (4, 'boris', 'Vilnius', '2026-04-01', '9999-12-31', true);
COMMIT;
```

</details>

## 3. 🔴 Ключ по дате

**Задача:** для продажи по `customer_id` и дате найти `customer_key`.

**Ожидаемый результат:** для Анны на 1 марта — 2.

<details><summary>Подсказка</summary>

Полуинтервал.

</details>

<details><summary>Решение</summary>

```python
print(con.execute("""SELECT customer_key FROM dim_customer
    WHERE customer_id = ? AND DATE '2026-03-01' >= valid_from AND DATE '2026-03-01' < valid_to""",
    ["anna"]).fetchall())
```

</details>
