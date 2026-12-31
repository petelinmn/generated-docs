---
title: "Упражнения: 09 · Производительность"
lang: ru
track: rust-databases
kind: module
doc: exercises
slug: 09-performance
part: 3
tags: [rust, sqlx, performance, bulk-insert, n-plus-one, connection-pool, explain]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 09 · Производительность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Пакетное обновление

**Задача:** обновите остатки тысячи товаров одним запросом.

<details>
<summary>Подсказка</summary>


`UPDATE … FROM UNNEST(…)`.


</details>

<details>
<summary>Решение</summary>


```rust
sqlx::query(
    "UPDATE products p SET stock = v.stock
     FROM UNNEST($1::bigint[], $2::int[]) AS v (id, stock) WHERE p.id = v.id",
)
.bind(&ids)
.bind(&stocks)
.execute(&pool)
.await?;
```


</details>

## 2. Следующая страница

**Задача:** заказы сортируются по `created_at DESC`, время повторяется. Напишите запрос следующей страницы и индекс.

<details>
<summary>Решение</summary>


```sql
SELECT id, created_at FROM orders
WHERE customer = $1 AND (created_at, id) < ($2, $3)
ORDER BY created_at DESC, id DESC
LIMIT 20;

CREATE INDEX ON orders (customer, created_at DESC, id DESC);
```


</details>

## 3. Найдите причину

**Задача:** обработчик в среднем отвечает 15 мс, под нагрузкой — 2 с. База загружена на 20%, запросы в ней занимают 5 мс. Где искать?

<details>
<summary>Решение</summary>


В ожидании соединения: пул мал или соединения заняты не запросами. Частая причина — внешний вызов HTTP внутри открытой транзакции. Измерьте время `acquire`, уберите сеть из транзакции и только потом увеличивайте пул.


</details>
