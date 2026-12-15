---
title: "Упражнения: изменение данных"
lang: ru
track: sql
kind: module
doc: exercises
slug: 05-data-modification
part: 1
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
status: draft
updated: 2026-12-15
---

# Упражнения: изменение данных

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. INSERT

Добавьте два товара одним запросом и верните их `id`.

<details><summary>Подсказка</summary>

`VALUES (...), (...) RETURNING id`.

</details>

<details><summary>Решение</summary>

`INSERT INTO items (sku,title,price) VALUES ('F6','Fan',20),('G7','Gel',5) RETURNING id;`

</details>

## 2. Upsert

Увеличьте `qty` товара `A1` на 5, а если его нет — вставьте.

<details><summary>Подсказка</summary>

`ON CONFLICT (sku)`.

</details>

<details><summary>Решение</summary>

`INSERT ... VALUES ('A1','Pen',5,1.5) ON CONFLICT (sku) DO UPDATE SET qty = items.qty + EXCLUDED.qty;`

</details>

## 3. Безопасное удаление

Как проверить, какие строки удалит `DELETE FROM items WHERE qty < 3`, прежде чем выполнять?

<details><summary>Подсказка</summary>

`SELECT` с тем же условием, транзакция.

</details>

<details><summary>Решение</summary>

`SELECT * FROM items WHERE qty < 3;`, затем `BEGIN; DELETE ... RETURNING *;` и `COMMIT` или `ROLLBACK`.

</details>

## 4. MERGE

Напишите `MERGE`, который обновляет `qty` совпавших товаров и удаляет товары, чьё количество в источнике равно 0.

<details><summary>Подсказка</summary>

`WHEN MATCHED AND s.qty = 0 THEN DELETE`.

</details>

<details><summary>Решение</summary>

`MERGE INTO items i USING staging s ON s.sku=i.sku WHEN MATCHED AND s.qty=0 THEN DELETE WHEN MATCHED THEN UPDATE SET qty=s.qty;`

</details>
