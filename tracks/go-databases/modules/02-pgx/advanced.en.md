---
title: "02 · pgx: advanced"
lang: en
track: go-databases
kind: module
doc: advanced
slug: 02-pgx
part: 1
tags: [golang, pgx, postgresql, jsonb, batch]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 02 · pgx: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Named arguments and errors

```go
package main

import (
	"context"
	"errors"
	"fmt"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgconn"
)

func main() {
	ctx := context.Background()
	conn, _ := pgx.Connect(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer conn.Close(ctx)

	var id int
	err := conn.QueryRow(ctx,
		`INSERT INTO goods (name, tags) VALUES (@name, @tags)
		 ON CONFLICT (name) DO UPDATE SET tags = excluded.tags RETURNING id`,
		pgx.NamedArgs{"name": "Assam", "tags": []string{"black", "india"}}).Scan(&id)
	fmt.Println(id, err)

	_, err = conn.Exec(ctx, "INSERT INTO goods (name) VALUES ('Sencha')")
	if pgErr, ok := errors.AsType[*pgconn.PgError](err); ok {
		fmt.Println(pgErr.Code, pgErr.ConstraintName)
	}

	tag, _ := conn.Exec(ctx, "DELETE FROM goods WHERE name = 'nothing'")
	fmt.Println(tag, tag.RowsAffected())
}
```

```text
2 <nil>
23505 goods_name_key
DELETE 0 0
```

- pgx replaces `@name` with positional parameters on the client side.
- `ON CONFLICT … DO UPDATE` is insert or update in one command.
- `PgError` holds the code, constraint name, table and column.
- `Exec` returns a command tag with the number of rows.

## Batch and COPY

```go
package main

import (
	"context"
	"fmt"

	"github.com/jackc/pgx/v5"
)

func main() {
	ctx := context.Background()
	conn, _ := pgx.Connect(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer conn.Close(ctx)
	conn.Exec(ctx, "DROP TABLE IF EXISTS visits; CREATE TABLE visits (page text, n int)")

	batch := &pgx.Batch{}
	batch.Queue("INSERT INTO visits VALUES ($1, $2)", "home", 1)
	batch.Queue("INSERT INTO visits VALUES ($1, $2)", "cart", 2)
	batch.Queue("SELECT sum(n) FROM visits").QueryRow(func(row pgx.Row) error {
		var sum int
		err := row.Scan(&sum)
		fmt.Println("sum in batch:", sum)
		return err
	})
	fmt.Println("batch:", conn.SendBatch(ctx, batch).Close())

	rows := [][]any{{"a", 1}, {"b", 2}, {"c", 3}}
	copied, err := conn.CopyFrom(ctx, pgx.Identifier{"visits"}, []string{"page", "n"}, pgx.CopyFromRows(rows))
	fmt.Println("copied:", copied, err)

	// a batch is atomic by default: the failed statement cancels the others
	bad := &pgx.Batch{}
	bad.Queue("INSERT INTO visits VALUES ('x', 1)")
	bad.Queue("INSERT INTO visits VALUES ('y', 1/0)")
	err = conn.SendBatch(ctx, bad).Close()
	fmt.Println(err)
	var count int
	conn.QueryRow(ctx, "SELECT count(*) FROM visits").Scan(&count)
	fmt.Println("rows:", count)
}
```

```text
sum in batch: 3
batch: <nil>
copied: 3 <nil>
ERROR: division by zero (SQLSTATE 22012)
rows: 5
```

- A batch saves round trips to the server.
- Without an explicit transaction the batch commands run in an implicit one: an error cancels them all — the row `x` did not appear.
- The error is returned by `Close`.
- `CopyFrom` uses the `COPY` protocol and is much faster than row-by-row inserts on large volumes; it does not support `ON CONFLICT`.

## LISTEN and NOTIFY

```go
package main

import (
	"context"
	"fmt"
	"time"

	"github.com/jackc/pgx/v5"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()
	const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"
	listener, _ := pgx.Connect(ctx, dsn)
	defer listener.Close(ctx)
	sender, _ := pgx.Connect(ctx, dsn)
	defer sender.Close(ctx)

	listener.Exec(ctx, "LISTEN orders")
	sender.Exec(ctx, "SELECT pg_notify('orders', $1)", "order 42")

	notification, err := listener.WaitForNotification(ctx)
	fmt.Println(notification.Channel, notification.Payload, err)
}
```

```text
orders order 42 <nil>
```

- A listener needs a separate permanent connection.
- Notifications are not stored: while nobody listens they are lost.
- Reliable delivery needs a queue table (outbox), with the notification serving only as a signal.

## Your own types

Enums, composite types and their arrays are registered on a connection through `conn.LoadType` and `TypeMap().RegisterType`; in a pool this is done in `AfterConnect`. `numeric` is read into `pgtype.Numeric` or a type of a third-party decimal library.

## Related materials

- [database/sql](../01-database-sql/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Databases in Go](../../../golang/modules/13-databases/overview.en.md)
- [Generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)

## Sources

- [Batch](https://pkg.go.dev/github.com/jackc/pgx/v5#Batch)
- [CopyFrom](https://pkg.go.dev/github.com/jackc/pgx/v5#Conn.CopyFrom)
- [NOTIFY](https://www.postgresql.org/docs/17/sql-notify.html)
