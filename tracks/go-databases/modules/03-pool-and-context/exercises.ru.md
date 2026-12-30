---
title: "Упражнения: 03 · Пул и context"
lang: ru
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

# Упражнения: 03 · Пул и context

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Проверка здоровья

**Задача:** функция проверяет базу не дольше секунды.

<details>
<summary>Подсказка</summary>


`context.WithTimeout` и `pool.Ping`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Размер пула

**Задача:** `max_connections = 200`, резерв 20, 9 экземпляров, при обновлении добавляются ещё 3.

<details>
<summary>Подсказка</summary>


Считайте по максимальному числу экземпляров.


</details>

<details>
<summary>Решение</summary>


(200 − 20) / 12 = 15 соединений на экземпляр.


</details>

## 3. Обработчик с таймаутом

**Задача:** в HTTP-обработчике ограничьте запрос двумя секундами.

<details>
<summary>Подсказка</summary>


Начните с `r.Context()`.


</details>

<details>
<summary>Решение</summary>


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

## 4. Без вложенных запросов

**Задача:** перепишите «список заказов, затем товары каждого» так, чтобы не держать два соединения.

<details>
<summary>Подсказка</summary>


Сначала соберите строки, затем один запрос с `ANY($1)`.


</details>

<details>
<summary>Решение</summary>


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
