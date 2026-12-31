---
title: "Упражнения: 05 · sqlc"
lang: ru
track: go-databases
kind: module
doc: exercises
slug: 05-sqlc
part: 2
tags: [golang, sqlc, code-generation, sql, pgx]
versions: "Go 1.27, sqlc 1.32, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 05 · sqlc

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Новый запрос

**Задача:** напишите запрос, увеличивающий остаток и возвращающий новое значение.

<details>
<summary>Решение</summary>


```sql
-- name: Restock :one
UPDATE products SET stock = stock + sqlc.arg(quantity)
WHERE id = sqlc.arg(id)
RETURNING stock;
```


</details>

## 2. Список по идентификаторам

**Задача:** выберите товары по списку идентификаторов.

<details>
<summary>Решение</summary>


```sql
-- name: ProductsByIDs :many
SELECT * FROM products WHERE id = ANY(sqlc.arg(ids)::bigint[]) ORDER BY id;
```


</details>

## 3. Подмена в тесте

**Задача:** проверьте обработчик без базы.

<details>
<summary>Подсказка</summary>


Интерфейс `Querier`.


</details>

<details>
<summary>Решение</summary>


```go
type fake struct{ db.Querier }

func (fake) GetProduct(context.Context, int64) (db.Product, error) {
	return db.Product{}, pgx.ErrNoRows
}
```

Встроенный интерфейс позволяет реализовать только нужный метод. Сами запросы проверяют на настоящей базе.


</details>
