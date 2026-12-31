---
title: "Упражнения: 08 · Тестирование"
lang: ru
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

# Упражнения: 08 · Тестирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Показать перепродажу

**Задача:** напишите тест, который всегда показывает ошибку «прочитал, проверил в Go, записал»: на складе одна пачка, продано две.

<details>
<summary>Подсказка</summary>


Заставьте обоих прочитать остаток до записи: `sync.WaitGroup` на две горутины.


</details>

<details>
<summary>Решение</summary>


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

Гонку сделали неизбежной: никто не пишет, пока не прочитали оба. Исправление — условие внутри `UPDATE`, как в `Take`.


</details>

## 2. Проверить откат

**Задача:** функция сохраняет заказ и списывает остаток в одной транзакции. Проверьте, что при нехватке товара заказа не остаётся.

<details>
<summary>Решение</summary>


Взять `ownDatabase`, вызвать функцию с количеством больше остатка, проверить ошибку `ErrSoldOut`, затем через пул `SELECT count(*) FROM orders` — ноль, и остаток прежний. Транзакция-черновик тоже подойдёт: внутренняя `Begin` станет точкой сохранения.


</details>

## 3. Обязательная база в CI

**Задача:** сделайте так, чтобы локально тесты без базы пропускались, а в CI падали.

<details>
<summary>Решение</summary>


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

GitHub Actions задаёт `CI=true` сам.


</details>
