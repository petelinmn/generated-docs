---
title: "08 · Testing: basics"
lang: en
track: go-databases
kind: module
doc: basics
slug: 08-testing
part: 2
tags: [go, postgresql, testing, integration-testing, testcontainers]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-transactions/basics.en.md), [module 07](../07-migrations/basics.en.md), [tests in Go](../../../go-web/modules/09-testing/basics.en.md) · **Time:** ~1 h

## What this module is about

Columns were mixed up in a query. A test with a fake database passed: a fake returns what it was told. A customer found the error. By the end of the module the reader can:

- run tests on a real database;
- isolate them from each other;
- check constraints and errors.

## Model: a draft and a photocopier

Every pupil has to write on a clean sheet. There are two ways. A **draft**: write in pencil and erase everything, this is a transaction rolled back at the end of a test. A **photocopier**: fill in a sample in advance and make copies, this is a database by a **template**. A draft is almost free but visible only to its own connection. A copy is more expensive but is a separate real database.

```mermaid
flowchart TD
  M[TestMain: migrations into a template] --> A[test in a transaction]
  M --> B[test with its own copy]
  A --> R[rollback]
  B --> D[drop database]
```

## Setup

PostgreSQL on port 55432 as in [module 01](../01-database-sql/basics.en.md). An environment variable passes the address to the tests:

```bash
export TEST_DATABASE_URL="postgres://postgres:postgres@127.0.0.1:55432/postgres"
```

## What is checked

The file `store.go`:

```go
package shopdb

import (
	"context"
	"errors"
	"fmt"

	"github.com/jackc/pgerrcode"
	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgconn"
)

var (
	ErrNameTaken = errors.New("name is taken")
	ErrSoldOut   = errors.New("not enough stock")
)

// DB is what a pool, a connection and a transaction have in common.
type DB interface {
	Exec(ctx context.Context, sql string, args ...any) (pgconn.CommandTag, error)
	Query(ctx context.Context, sql string, args ...any) (pgx.Rows, error)
	QueryRow(ctx context.Context, sql string, args ...any) pgx.Row
}

const Schema = `CREATE TABLE teas (
	id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	name  text NOT NULL UNIQUE,
	stock int  NOT NULL CHECK (stock >= 0)
)`

func Add(ctx context.Context, db DB, name string, stock int) (id int64, err error) {
	err = db.QueryRow(ctx, "INSERT INTO teas (name, stock) VALUES ($1, $2) RETURNING id", name, stock).Scan(&id)
	var failed *pgconn.PgError
	if errors.As(err, &failed) && failed.Code == pgerrcode.UniqueViolation {
		return 0, ErrNameTaken
	}
	return id, err
}

func Take(ctx context.Context, db DB, id int64, quantity int) error {
	tag, err := db.Exec(ctx, "UPDATE teas SET stock = stock - $2 WHERE id = $1 AND stock >= $2", id, quantity)
	if err != nil {
		return fmt.Errorf("take %d of tea %d: %w", quantity, id, err)
	}
	if tag.RowsAffected() == 0 {
		return ErrSoldOut
	}
	return nil
}
```

The functions accept the interface `DB`: both a pool and a transaction suit it. So a test can pass its own.

## Helpers

The file `main_test.go`:

```go
package shopdb

import (
	"context"
	"fmt"
	"os"
	"strings"
	"testing"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

const template = "shop_template"

var admin string // the address of the server

func TestMain(m *testing.M) {
	admin = os.Getenv("TEST_DATABASE_URL")
	if admin == "" {
		fmt.Println("TEST_DATABASE_URL is not set: database tests are skipped")
		os.Exit(0)
	}
	ctx := context.Background()
	run(ctx, admin, "DROP DATABASE IF EXISTS "+template)
	run(ctx, admin, "CREATE DATABASE "+template)
	run(ctx, address(template), Schema) // in a real project: all migrations
	os.Exit(m.Run())
}

func address(database string) string {
	return admin[:strings.LastIndex(admin, "/")+1] + database
}

func run(ctx context.Context, dsn, sql string) {
	conn, err := pgx.Connect(ctx, dsn)
	if err != nil {
		panic(err)
	}
	defer conn.Close(ctx)
	if _, err := conn.Exec(ctx, sql); err != nil {
		panic(err)
	}
}

// inTx gives a transaction that is always rolled back.
func inTx(t *testing.T) pgx.Tx {
	t.Helper()
	conn, err := pgx.Connect(t.Context(), address(template))
	if err != nil {
		t.Fatal(err)
	}
	tx, err := conn.Begin(t.Context())
	if err != nil {
		t.Fatal(err)
	}
	t.Cleanup(func() { conn.Close(context.Background()) }) // the server rolls the transaction back
	return tx
}

// ownDatabase copies the template: slower than a transaction, but the test may commit.
func ownDatabase(t *testing.T) *pgxpool.Pool {
	t.Helper()
	name := strings.ToLower("shop_" + strings.ReplaceAll(t.Name(), "/", "_"))
	ctx := context.Background()
	run(ctx, admin, fmt.Sprintf("DROP DATABASE IF EXISTS %s WITH (FORCE)", name))
	run(ctx, admin, fmt.Sprintf("CREATE DATABASE %s TEMPLATE %s", name, template))
	pool, err := pgxpool.New(ctx, address(name))
	if err != nil {
		t.Fatal(err)
	}
	t.Cleanup(func() {
		pool.Close()
		run(ctx, admin, "DROP DATABASE "+name)
	})
	return pool
}
```

Walkthrough:

- `TestMain` runs once per package: it creates a template database with the schema.
- `inTx` opens a transaction and does not finish it. The connection is closed, and the server undoes everything itself.
- Without the variable the tests are skipped with a message. Check in CI that the variable is set: otherwise a "green" run has checked nothing.

## Tests

The file `store_test.go`:

```go
package shopdb

import (
	"errors"
	"testing"
)

func TestNameIsUnique(t *testing.T) {
	tx := inTx(t)
	if _, err := Add(t.Context(), tx, "Sencha", 5); err != nil {
		t.Fatal(err)
	}
	if _, err := Add(t.Context(), tx, "Sencha", 1); !errors.Is(err, ErrNameTaken) {
		t.Errorf("err = %v, want ErrNameTaken", err)
	}
}

func TestTake(t *testing.T) {
	tests := map[string]struct {
		quantity int
		want     error
		left     int
	}{
		"part":     {2, nil, 3},
		"all":      {5, nil, 0},
		"too much": {6, ErrSoldOut, 5},
	}
	for name, test := range tests {
		t.Run(name, func(t *testing.T) {
			tx := inTx(t)
			id, err := Add(t.Context(), tx, "Sencha", 5) // the same name in every case: nothing is left behind
			if err != nil {
				t.Fatal(err)
			}
			if err := Take(t.Context(), tx, id, test.quantity); !errors.Is(err, test.want) {
				t.Errorf("err = %v, want %v", err, test.want)
			}
			var left int
			if err := tx.QueryRow(t.Context(), "SELECT stock FROM teas WHERE id = $1", id).Scan(&left); err != nil {
				t.Fatal(err)
			}
			if left != test.left {
				t.Errorf("left = %d, want %d", left, test.left)
			}
		})
	}
}
```

```text
--- PASS: TestNameIsUnique (0.02s)
--- PASS: TestTake (0.02s)
    --- PASS: TestTake/part (0.02s)
    --- PASS: TestTake/all (0.02s)
    --- PASS: TestTake/too_much (0.02s)
PASS
ok  	demo/shopdb	(cached)
```

Walkthrough:

- `TestNameIsUnique` checks both the `UNIQUE` constraint in the schema and the translation of the error code into `ErrNameTaken`.
- In all cases of `TestTake` the tea has the same name. This works because every case starts with an empty table.
- Not only the error is checked but the rest of the stock too: it did not change on a refusal.

After an error PostgreSQL cancels the whole transaction: the next query in it returns `25P02`. So checking an error is the last step of a test.

## When to use

| Criterion | Transaction | A copy by a template | `TRUNCATE` | A fake |
|---|---|---|---|---|
| price | a millisecond | tens of milliseconds | depends on tables | none |
| parallel tests | yes | yes | no | yes |
| several connections | no | yes | yes | — |
| checks SQL | yes | yes | yes | no |

## Try it yourself

<details>
<summary>Remove `AND stock >= $2` from `Take`.</summary>


The case `too much` fails: `CHECK` returns the error `23514` and not `ErrSoldOut`. A constraint in the schema is the last protection, but a customer needs a clear message.


</details>

<details>
<summary>Replace `inTx` in `TestTake` with a common pool.</summary>


The second case gets `ErrNameTaken`: the data of the first remained.


</details>

## Beginner mistakes

- ❌ SQLite instead of PostgreSQL "for speed" → ✅ the same database as in production.
- ❌ Your own `CREATE TABLE` for tests that differs from the migrations → ✅ the same migrations.
- ❌ The order of rows without `ORDER BY` → ✅ sorting in the query or in the test.
- ❌ Tests on a common database of a developer → ✅ a separate one.

## Summary

- Only the same DBMS checks SQL.
- A transaction with a rollback suits most tests.
- A template is needed when there are several connections.

**Next:** a right query may be slow. How to load thousands of rows and find extra queries: [module 09](../09-bulk-and-performance/overview.en.md).

## Related materials

- [Migrations](../07-migrations/overview.en.md)
- [Testing web applications](../../../go-web/modules/09-testing/overview.en.md)
- [Testing databases in Rust](../../../rust-databases/modules/08-testing/overview.en.md)

## Sources

- [PostgreSQL: template databases](https://www.postgresql.org/docs/17/manage-ag-templatedbs.html)
- [testing: TestMain](https://pkg.go.dev/testing#hdr-Main)
