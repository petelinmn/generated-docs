---
title: "Упражнения: Преобразования в dbt"
lang: ru
track: data-engineering
kind: module
doc: exercises
slug: 06-transformations-with-dbt
part: 2
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Упражнения: Преобразования в dbt

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Тест значений

**Задача:** разрешить в `customer` только `anna` и `boris`.

**Ожидаемый результат:** тест проходит.

<details><summary>Подсказка</summary>

`accepted_values`.

</details>

<details><summary>Решение</summary>

```yaml
      - name: customer
        data_tests:
          - accepted_values:
              arguments:
                values: [anna, boris]
```

</details>

## 2. 🟡 Чистый слой

**Задача:** модель, отбрасывающая отрицательные суммы, и витрина поверх неё.

**Ожидаемый результат:** витрина строится.

<details><summary>Подсказка</summary>

Тест перенести на новую модель.

</details>

<details><summary>Решение</summary>

```sql
-- models/clean_orders.sql
select * from {{ ref('stg_orders') }} where total >= 0
```

```sql
-- tests/no_negative_totals.sql
select * from {{ ref('clean_orders') }} where total < 0
```

В `customer_revenue` заменить ссылку на `ref('clean_orders')`.

</details>

## 3. 🔴 Отброшенное не теряется

**Задача:** заменить `tests/no_negative_totals.sql` тестом-предупреждением, показывающим число отрицательных строк источника.

**Ожидаемый результат:** `WARN`, сборка продолжается.

<details><summary>Подсказка</summary>

`config(severity='warn')`.

</details>

<details><summary>Решение</summary>

```sql
{{ config(severity='warn') }}
select * from {{ ref('stg_orders') }} where total < 0
```

</details>
