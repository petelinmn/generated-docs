---
title: "Exercises: 01 · database/sql"
lang: en
track: go-databases
kind: module
doc: exercises
slug: 01-database-sql
part: 1
tags: [golang, database-sql, postgresql, sql, sql-injection]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Exercises: 01 · database/sql

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The `products` table from the first example is needed.

## 1. A price by name

**Task:** a function returns the price or its own "not found" error.

<details>
<summary>Hint</summary>


`errors.Is(err, sql.ErrNoRows)`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"context"
	"database/sql"
	"errors"
	"fmt"

	_ "github.com/jackc/pgx/v5/stdlib"
)

var ErrNotFound = errors.New("product not found")

func priceOf(ctx context.Context, db *sql.DB, name string) (int, error) {
	var price int
	err := db.QueryRowContext(ctx, "SELECT price FROM products WHERE name = $1", name).Scan(&price)
	if errors.Is(err, sql.ErrNoRows) {
		return 0, ErrNotFound
	}
	if err != nil {
		return 0, fmt.Errorf("price of %q: %w", name, err)
	}
	return price, nil
}

func main() {
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()
	for _, name := range []string{"Sencha", "Puer"} {
		fmt.Println(priceOf(context.Background(), db, name))
	}
}
```

```text
450 <nil>
0 product not found
```


</details>

## 2. A list

**Task:** a function returns all products as a slice.

<details>
<summary>Hint</summary>


`Query`, `defer Close`, `Err`.


</details>

<details>
<summary>Solution</summary>


```go
func list(ctx context.Context, db *sql.DB) ([]Product, error) {
	rows, err := db.QueryContext(ctx, "SELECT id, name, price FROM products ORDER BY id")
	if err != nil {
		return nil, err
	}
	defer rows.Close()

	var products []Product
	for rows.Next() {
		var p Product
		if err := rows.Scan(&p.ID, &p.Name, &p.Price); err != nil {
			return nil, err
		}
		products = append(products, p)
	}
	return products, rows.Err()
}
```


</details>

## 3. Sorting by choice

**Task:** the client chooses the sort column; injection is impossible.

<details>
<summary>Hint</summary>


An allow list.


</details>

<details>
<summary>Solution</summary>


```go
var columns = map[string]string{"name": "name", "price": "price"}

func orderedQuery(sortBy string) (string, error) {
	column, ok := columns[sortBy]
	if !ok {
		return "", fmt.Errorf("unknown sort %q", sortBy)
	}
	return "SELECT id, name, price FROM products ORDER BY " + column, nil
}
```


</details>

## 4. Pool settings

**Task:** limit the pool to 10 connections and an age of 30 minutes.

<details>
<summary>Hint</summary>


Three `Set…` methods.


</details>

<details>
<summary>Solution</summary>


```go
db.SetMaxOpenConns(10)
db.SetMaxIdleConns(10)
db.SetConnMaxLifetime(30 * time.Minute)
```


</details>
