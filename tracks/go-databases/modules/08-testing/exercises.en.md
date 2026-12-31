---
title: "Exercises: 08 · Testing"
lang: en
track: go-databases
kind: module
doc: exercises
slug: 08-testing
part: 2
tags: [go, postgresql, testing, integration-testing, testcontainers]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 08 · Testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Show overselling

**Task:** write a test that always shows the error "read, checked in Go, wrote": one pack in stock, two sold.

<details>
<summary>Hint</summary>


Make both read the stock before writing: a `sync.WaitGroup` for two goroutines.


</details>

<details>
<summary>Solution</summary>


```go
package shopdb

import (
	"sync"
	"sync/atomic"
	"testing"
)

// The usual mistake: read, check in Go, write.
func TestNaiveTakeOversells(t *testing.T) {
	pool := ownDatabase(t)
	id, err := Add(t.Context(), pool, "Sencha", 1)
	if err != nil {
		t.Fatal(err)
	}
	var sold atomic.Int64
	var read, buyers sync.WaitGroup
	read.Add(2)
	for range 2 {
		buyers.Go(func() {
			var stock int
			err := pool.QueryRow(t.Context(), "SELECT stock FROM teas WHERE id = $1", id).Scan(&stock)
			read.Done()
			read.Wait() // both have seen the last pack
			if err != nil || stock < 1 {
				return
			}
			if _, err := pool.Exec(t.Context(), "UPDATE teas SET stock = $2 WHERE id = $1", id, stock-1); err == nil {
				sold.Add(1)
			}
		})
	}
	buyers.Wait()
	t.Logf("in stock 1, sold %d", sold.Load())
}
```

```bash
export TEST_DATABASE_URL="postgres://postgres:postgres@127.0.0.1:55432/postgres"
go test -v -run TestNaive .
```

```text
    naive_test.go:34: in stock 1, sold 2
--- PASS: TestNaiveTakeOversells (0.10s)
PASS
ok  	demo/shopdb	(cached)
```

The race was made inevitable: nobody writes until both have read. The fix is a condition inside `UPDATE`, as in `Take`.


</details>

## 2. Check a rollback

**Task:** a function saves an order and takes the stock in one transaction. Check that no order remains when there is not enough stock.

<details>
<summary>Solution</summary>


Take `ownDatabase`, call the function with a quantity larger than the stock, check the error `ErrSoldOut`, then through the pool `SELECT count(*) FROM orders` is zero and the stock is as before. A draft transaction suits too: the inner `Begin` becomes a savepoint.


</details>

## 3. A mandatory database in CI

**Task:** make tests without a database skip locally and fail in CI.

<details>
<summary>Solution</summary>


```go
if admin == "" {
	if os.Getenv("CI") != "" {
		fmt.Println("TEST_DATABASE_URL is required in CI")
		os.Exit(1)
	}
	fmt.Println("database tests are skipped")
	os.Exit(0)
}
```

GitHub Actions sets `CI=true` itself.


</details>
