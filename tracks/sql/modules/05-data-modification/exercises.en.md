---
title: "Exercises: data modification"
lang: en
track: sql
kind: module
doc: exercises
slug: 05-data-modification
part: 1
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
status: draft
updated: 2026-12-15
---

# Exercises: data modification

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. INSERT

Add two products in one statement and return their `id`s.

<details><summary>Hint</summary>

`VALUES (...), (...) RETURNING id`.

</details>

<details><summary>Solution</summary>

`INSERT INTO items (sku,title,price) VALUES ('F6','Fan',20),('G7','Gel',5) RETURNING id;`

</details>

## 2. Upsert

Increase `A1`'s `qty` by 5, or insert it if absent.

<details><summary>Hint</summary>

`ON CONFLICT (sku)`.

</details>

<details><summary>Solution</summary>

`INSERT ... VALUES ('A1','Pen',5,1.5) ON CONFLICT (sku) DO UPDATE SET qty = items.qty + EXCLUDED.qty;`

</details>

## 3. Safe deletion

How to check which rows `DELETE FROM items WHERE qty < 3` will delete before running it?

<details><summary>Hint</summary>

A `SELECT` with the same condition, a transaction.

</details>

<details><summary>Solution</summary>

`SELECT * FROM items WHERE qty < 3;`, then `BEGIN; DELETE ... RETURNING *;` and `COMMIT` or `ROLLBACK`.

</details>

## 4. MERGE

Write a `MERGE` that updates `qty` of matched products and deletes products whose source quantity is 0.

<details><summary>Hint</summary>

`WHEN MATCHED AND s.qty = 0 THEN DELETE`.

</details>

<details><summary>Solution</summary>

`MERGE INTO items i USING staging s ON s.sku=i.sku WHEN MATCHED AND s.qty=0 THEN DELETE WHEN MATCHED THEN UPDATE SET qty=s.qty;`

</details>
