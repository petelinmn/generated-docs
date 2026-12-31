---
title: "08 · Testing"
lang: en
track: go-databases
kind: module
doc: overview
slug: 08-testing
part: 2
levels: [1, 2, 3, 4]
tags: [go, postgresql, testing, integration-testing, testcontainers]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Testing

🌐 [Русский](overview.ru.md) · **English**

> Only a real database checks an SQL query. The question is how to give every test a clean database without waiting for minutes.

## In short

The module checks the stall's queries on PostgreSQL: a transaction with a rollback for every test, a copy of a database from a template for tests with several connections, a container for CI.

## Key ideas

- A fake database does not find an error in SQL.
- Rolling back a transaction is the cheapest cleanup.
- A copy of a database by a template is for parallelism and `COMMIT`.
- The schema is built by the same migrations as in production.
- Without a database tests are skipped explicitly, and in CI it is mandatory.

## Minimal example

The helpers are shown in [the basics](basics.en.md):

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

```bash
export TEST_DATABASE_URL="postgres://postgres:postgres@127.0.0.1:55432/postgres"
go test -v -run 'TestNameIsUnique|TestTake' .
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

## When to use it and when not

| What is checked | Tool |
|---|---|
| SQL, constraints, types | a real database |
| rules of the program | [a fake store](../10-design/overview.en.md) |
| the reaction to a broken connection | a fake that returns an error |
| a query plan on large data | a separate measurement and not a test |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a real database, a transaction rollback, errors |
| [2. Advanced](advanced.en.md) | races, containers, speed |
| [3. Expert](expert.en.md) | limits of the approach, a fake driver, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-databases 08-testing level 5` |
| 6. Tests | not created yet — `/learn go-databases 08-testing level 6` |

## Related materials

- [Migrations](../07-migrations/overview.en.md)
- [Testing web applications](../../../go-web/modules/09-testing/overview.en.md)
- [Testing databases in Rust](../../../rust-databases/modules/08-testing/overview.en.md)
