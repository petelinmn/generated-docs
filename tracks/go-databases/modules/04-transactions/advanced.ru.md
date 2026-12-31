---
title: "04 · Транзакции: продвинутая теория"
lang: ru
track: go-databases
kind: module
doc: advanced
slug: 04-transactions
part: 1
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Транзакции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Изоляция и потерянное обновление

Две транзакции читают одно значение и записывают результат, вычисленный в программе.

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgconn"
	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

// two interleaved transactions read the same balance and write their own result
func run(ctx context.Context, pool *pgxpool.Pool, level pgx.TxIsoLevel) {
	pool.Exec(ctx, "DROP TABLE IF EXISTS account; CREATE TABLE account (id int PRIMARY KEY, points int); INSERT INTO account VALUES (1, 100)")

	a, _ := pool.BeginTx(ctx, pgx.TxOptions{IsoLevel: level})
	b, _ := pool.BeginTx(ctx, pgx.TxOptions{IsoLevel: level})
	defer a.Rollback(ctx)
	defer b.Rollback(ctx)

	var seenA, seenB int
	a.QueryRow(ctx, "SELECT points FROM account WHERE id = 1").Scan(&seenA)
	b.QueryRow(ctx, "SELECT points FROM account WHERE id = 1").Scan(&seenB)

	a.Exec(ctx, "UPDATE account SET points = $1 WHERE id = 1", seenA+10)
	if err := a.Commit(ctx); err != nil {
		log.Fatal(err)
	}
	_, err := b.Exec(ctx, "UPDATE account SET points = $1 WHERE id = 1", seenB+5)
	if err == nil {
		err = b.Commit(ctx)
	}
	var code string
	var pgErr *pgconn.PgError
	if errors.As(err, &pgErr) {
		code = pgErr.Code
	}
	var points int
	pool.QueryRow(ctx, "SELECT points FROM account").Scan(&points)
	fmt.Printf("%-15s points=%d error code=%q\n", level, points, code)
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	for _, level := range []pgx.TxIsoLevel{pgx.ReadCommitted, pgx.RepeatableRead, pgx.Serializable} {
		run(ctx, pool, level)
	}
}
```

```text
read committed  points=105 error code=""
repeatable read points=110 error code="40001"
serializable    points=110 error code="40001"
```

- `read committed` (по умолчанию): обе зафиксировались, прибавление 10 потеряно — 105 вместо 115.
- `repeatable read` и `serializable`: вторая получила ошибку `40001`, значение осталось 110.

Без повышения изоляции помогают изменение выражением (`points = points + 5`) или `SELECT ... FOR UPDATE`, который блокирует строку до конца транзакции.

## Повтор при конфликте

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"sync"
	"sync/atomic"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgconn"
	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

func retryable(err error) bool {
	var pgErr *pgconn.PgError
	return errors.As(err, &pgErr) && (pgErr.Code == "40001" || pgErr.Code == "40P01")
}

// inTx repeats the whole function: it must have no effects outside the transaction.
func inTx(ctx context.Context, pool *pgxpool.Pool, retries *atomic.Int64, fn func(pgx.Tx) error) error {
	var err error
	for attempt := 0; attempt < 20; attempt++ {
		err = pgx.BeginTxFunc(ctx, pool, pgx.TxOptions{IsoLevel: pgx.Serializable}, fn)
		if !retryable(err) {
			return err
		}
		retries.Add(1)
	}
	return err
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	pool.Exec(ctx, "DROP TABLE IF EXISTS counter; CREATE TABLE counter (n int); INSERT INTO counter VALUES (0)")

	var wg sync.WaitGroup
	var retries atomic.Int64
	for range 8 {
		wg.Go(func() {
			err := inTx(ctx, pool, &retries, func(tx pgx.Tx) error {
				var n int
				if err := tx.QueryRow(ctx, "SELECT n FROM counter").Scan(&n); err != nil {
					return err
				}
				_, err := tx.Exec(ctx, "UPDATE counter SET n = $1", n+1)
				return err
			})
			if err != nil {
				log.Fatal(err)
			}
		})
	}
	wg.Wait()

	var n int
	pool.QueryRow(ctx, "SELECT n FROM counter").Scan(&n)
	fmt.Println("n:", n, "had retries:", retries.Load() > 0)
}
```

```text
n: 8 had retries: true
```

- Повторяют **всю** транзакцию: прочитанные значения устарели.
- Коды `40001` (сериализация) и `40P01` (взаимная блокировка) безопасны для повтора.
- Функция не должна менять ничего вне базы: она выполнится несколько раз.
- Число попыток ограничивают; в нагруженной системе добавляют паузу со случайным разбросом.

## Связанные материалы

- [Пул и context](../03-pool-and-context/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)

## Источники

- [Transaction isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [Serialization failure handling](https://www.postgresql.org/docs/17/mvcc-serialization-failure-handling.html)
- [Explicit locking](https://www.postgresql.org/docs/17/explicit-locking.html)
