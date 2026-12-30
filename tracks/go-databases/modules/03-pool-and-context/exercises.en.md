---
title: "Exercises: 03 · Pool and context"
lang: en
track: go-databases
kind: module
doc: exercises
slug: 03-pool-and-context
part: 1
tags: [golang, connection-pool, context, pgx, timeouts]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Exercises: 03 · Pool and context

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A health check

**Task:** a function checks the database for no longer than a second.

<details>
<summary>Hint</summary>


`context.WithTimeout` and `pool.Ping`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"context"
	"fmt"
	"time"

	"github.com/jackc/pgx/v5/pgxpool"
)

func health(ctx context.Context, pool *pgxpool.Pool) error {
	ctx, cancel := context.WithTimeout(ctx, time.Second)
	defer cancel()
	return pool.Ping(ctx)
}

func main() {
	ctx := context.Background()
	good, _ := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer good.Close()
	bad, _ := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:1/postgres")
	defer bad.Close()
	fmt.Println(health(ctx, good))
	fmt.Println(health(ctx, bad) != nil)
}
```

```text
<nil>
true
```


</details>

## 2. Pool size

**Task:** `max_connections = 200`, a reserve of 20, 9 instances, 3 more are added during a rollout.

<details>
<summary>Hint</summary>


Count by the maximum number of instances.


</details>

<details>
<summary>Solution</summary>


(200 − 20) / 12 = 15 connections per instance.


</details>

## 3. A handler with a timeout

**Task:** limit a query to two seconds in an HTTP handler.

<details>
<summary>Hint</summary>


Start from `r.Context()`.


</details>

<details>
<summary>Solution</summary>


```go
ctx, cancel := context.WithTimeout(r.Context(), 2*time.Second)
defer cancel()
err := pool.QueryRow(ctx, "SELECT price FROM products WHERE id = $1", id).Scan(&price)
if errors.Is(err, context.DeadlineExceeded) {
	http.Error(w, "database timeout", http.StatusGatewayTimeout)
	return
}
```


</details>

## 4. No nested queries

**Task:** rewrite "list orders, then the items of each" so that two connections are not held.

<details>
<summary>Hint</summary>


Collect the rows first, then one query with `ANY($1)`.


</details>

<details>
<summary>Solution</summary>


```go
rows, _ := pool.Query(ctx, "SELECT id FROM orders")
ids, err := pgx.CollectRows(rows, pgx.RowTo[int]) // the connection is released here
if err != nil {
	return err
}
rows, _ = pool.Query(ctx, "SELECT order_id, name FROM items WHERE order_id = ANY($1)", ids)
items, err := pgx.CollectRows(rows, pgx.RowToStructByName[Item])
```


</details>
