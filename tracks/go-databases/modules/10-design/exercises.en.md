---
title: "Exercises: 10 · The data access layer"
lang: en
track: go-databases
kind: module
doc: exercises
slug: 10-design
part: 3
tags: [go, repository-pattern, transactions, outbox, clean-architecture]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 10 · The data access layer

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Two editors

**Task:** Anna and Boris opened a card of a tea. Anna saved the price, then Boris the name. Do not let Boris silently erase Anna's price.

<details>
<summary>Hint</summary>


A column `version` and a condition in `UPDATE`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5/pgxpool"
)

var ErrChanged = errors.New("somebody has changed the tea, read it again")

type Card struct {
	ID, Version int
	Name        string
	Price       int
}

func read(ctx context.Context, pool *pgxpool.Pool, id int) (c Card, err error) {
	err = pool.QueryRow(ctx, "SELECT id, version, name, price FROM card WHERE id = $1", id).
		Scan(&c.ID, &c.Version, &c.Name, &c.Price)
	return c, err
}

func save(ctx context.Context, pool *pgxpool.Pool, c Card) error {
	tag, err := pool.Exec(ctx,
		"UPDATE card SET name = $3, price = $4, version = version + 1 WHERE id = $1 AND version = $2",
		c.ID, c.Version, c.Name, c.Price)
	if err != nil {
		return err
	}
	if tag.RowsAffected() == 0 {
		return ErrChanged
	}
	return nil
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `DROP TABLE IF EXISTS card;
		CREATE TABLE card (id int PRIMARY KEY, version int NOT NULL DEFAULT 1, name text NOT NULL, price int NOT NULL);
		INSERT INTO card (id, name, price) VALUES (7, 'Sencha', 450)`)
	if err != nil {
		log.Fatal(err)
	}
	anna, _ := read(ctx, pool, 7)
	boris, _ := read(ctx, pool, 7)
	anna.Price = 480
	boris.Name = "Sencha Fukamushi"
	fmt.Println("anna:", save(ctx, pool, anna))
	fmt.Println("boris:", save(ctx, pool, boris))
	fmt.Println(read(ctx, pool, 7))
}
```

```text
anna: <nil>
boris: somebody has changed the tea, read it again
{7 2 Sencha 480} <nil>
```

In HTTP the same is expressed with the headers `ETag` and `If-Match`, and a refusal with the code 412.


</details>

## 2. A second consumer

**Task:** the package `reports` has to read teas. Should it use `orders.Store`?

<details>
<summary>Solution</summary>


No: a report does not need `TakeStock` and `SaveOrder`. It declares its own interface or simply a function `Teas(ctx) ([]Tea, error)`. `orderspg` or a separate reading package implements it; Go checks the match itself.


</details>

## 3. A payment

**Task:** add a payment by card without holding a transaction during the call to the bank. What happens if the program crashes after the bank's answer?

<details>
<summary>Solution</summary>


The first transaction: an order `pending` and a payment number. A call to the bank with this number as the idempotency key. The second transaction: `paid`, or `failed` with the stock returned. After a crash a background task finds `pending` older than a minute and asks the bank about the status by the same key: the money is not taken twice.


</details>
