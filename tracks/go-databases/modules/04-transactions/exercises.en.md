---
title: "Exercises: 04 · Transactions"
lang: en
track: go-databases
kind: module
doc: exercises
slug: 04-transactions
part: 1
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 04 · Transactions

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Moving points

**Task:** move points between customers so that a balance never goes negative and no deadlocks occur.

<details>
<summary>Hint</summary>


Update rows in ascending identifier order.


</details>

<details>
<summary>Solution</summary>


```go
return pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
	_, err := tx.Exec(ctx,
		"SELECT 1 FROM account WHERE id = ANY($1) ORDER BY id FOR UPDATE", []int{from, to})
	if err != nil {
		return err
	}
	tag, err := tx.Exec(ctx,
		"UPDATE account SET points = points - $2 WHERE id = $1 AND points >= $2", from, amount)
	if err != nil {
		return err
	}
	if tag.RowsAffected() == 0 {
		return ErrNotEnough
	}
	_, err = tx.Exec(ctx, "UPDATE account SET points = points + $2 WHERE id = $1", to, amount)
	return err
})
```


</details>

## 2. An idempotent order

**Task:** a repeated client request must not create a second order.

<details>
<summary>Solution</summary>


Add a `request_id text UNIQUE` column and insert with `ON CONFLICT (request_id) DO NOTHING`. If `RowsAffected` is 0 the order exists already: do not write off stock and return the previous result.


</details>

## 3. A retry with a pause

**Task:** add a pause between attempts to `inTx`, respecting context cancellation.

<details>
<summary>Solution</summary>


```go
select {
case <-ctx.Done():
	return ctx.Err()
case <-time.After(time.Duration(rand.IntN(10<<min(attempt, 6))) * time.Millisecond):
}
```


</details>
