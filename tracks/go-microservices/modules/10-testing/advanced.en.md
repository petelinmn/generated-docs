---
title: "10 · Testing: advanced"
lang: en
track: go-microservices
kind: module
doc: advanced
slug: 10-testing
part: 3
tags: [go, microservices, testing, contract-testing, testcontainers, integration-testing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## A real database

A fake of a database does not know about unique keys, locks and types. It is replaced by a real one, the address is in a variable:

`repo_test.go`:

```go
package orders

import (
	"context"
	"os"
	"testing"

	"github.com/jackc/pgx/v5/pgxpool"
)

func testDB(t *testing.T) *pgxpool.Pool {
	t.Helper()
	url := os.Getenv("TEST_DATABASE_URL")
	if url == "" {
		t.Skip("TEST_DATABASE_URL is not set")
	}
	db, err := pgxpool.New(t.Context(), url)
	if err != nil {
		t.Fatal(err)
	}
	t.Cleanup(db.Close)
	if _, err := db.Exec(t.Context(), `CREATE TABLE IF NOT EXISTS orders (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, request_id text UNIQUE)`); err != nil {
		t.Fatal(err)
	}
	return db
}

func save(ctx context.Context, db *pgxpool.Pool, requestID string) (created bool, err error) {
	tag, err := db.Exec(ctx, `INSERT INTO orders (request_id) VALUES ($1) ON CONFLICT DO NOTHING`, requestID)
	return tag.RowsAffected() == 1, err
}

func TestRepeatedRequestCreatesOneOrder(t *testing.T) {
	db := testDB(t)
	id := t.Name() // every test has rows of its own
	db.Exec(t.Context(), `DELETE FROM orders WHERE request_id = $1`, id)
	first, err1 := save(t.Context(), db, id)
	second, err2 := save(t.Context(), db, id)
	if !first || second || err1 != nil || err2 != nil {
		t.Fatal(first, second, err1, err2)
	}
}
```

```bash
go test -v .
TEST_DATABASE_URL=postgres://postgres:postgres@127.0.0.1:5432/shop go test -v .
```

```text
    repo_test.go:34: TEST_DATABASE_URL is not set
--- SKIP: TestRepeatedRequestCreatesOneOrder
--- PASS: TestRepeatedRequestCreatesOneOrder
```

- No address: the test is **skipped** and not failed: a newcomer has a green `go test ./...` at once.
- In CI a skip is dangerous: the variable was forgotten, and there are no checks. There a missing address is made an error.
- Every test has rows of its own: tests can run side by side.

More ways to separate: a transaction with a rollback at the end (quick, but the behaviour of `COMMIT` is not seen), a schema per test, a database per test from a template.

## A container from a test

The testcontainers library starts a database in Docker itself and removes it:

`db_test.go`:

```go
package orders

import (
	"testing"

	"github.com/jackc/pgx/v5/pgxpool"
	"github.com/testcontainers/testcontainers-go"
	"github.com/testcontainers/testcontainers-go/modules/postgres"
)

func startDB(t *testing.T) *pgxpool.Pool {
	t.Helper()
	testcontainers.SkipIfProviderIsNotHealthy(t)
	container, err := postgres.Run(t.Context(), "postgres:17-alpine", postgres.BasicWaitStrategies())
	testcontainers.CleanupContainer(t, container)
	if err != nil {
		t.Fatal(err)
	}
	url, err := container.ConnectionString(t.Context(), "sslmode=disable")
	if err != nil {
		t.Fatal(err)
	}
	db, err := pgxpool.New(t.Context(), url)
	if err != nil {
		t.Fatal(err)
	}
	t.Cleanup(db.Close)
	return db
}

func TestVersion(t *testing.T) {
	var version string
	if err := startDB(t).QueryRow(t.Context(), `SHOW server_version`).Scan(&version); err != nil {
		t.Fatal(err)
	}
	t.Log("PostgreSQL", version)
}
```

```bash
go test -v .
```

```text
    db_test.go:36: PostgreSQL 17.12
--- PASS: TestVersion
```

A container takes seconds to start, so there is one per package, in `TestMain`, and not one per test. The image version is the same as in production.

Cleaning up after a crash is done by a helper container Ryuk, it needs access to the Docker socket. Where this is forbidden, it is turned off (`TESTCONTAINERS_RYUK_DISABLED=true`) and one relies on `CleanupContainer`.

## Time without waiting

The test with `synctest` is in the [overview](overview.en.md). Inside the "bubble" the clock stands while at least one goroutine works and jumps forward when all are waiting. Repeats of 1, 2, 4, 8, 16 seconds and giving up at the 60th were checked in a fraction of a second.

A limitation: waiting for the network does not move the clock. Connections inside the bubble are made through `net.Pipe`.

## What to start for neighbours

| Neighbour | What to replace it with |
|---|---|
| HTTP | `httptest.NewServer` |
| gRPC | `bufconn`, a connection in memory |
| NATS | a server inside the test: it is written in Go itself |
| Kafka | `kfake` from franz-go or a container |
| PostgreSQL | a container |

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| SQLite instead of PostgreSQL in tests | different SQL, different locks | the same database |
| tests share data | fail now and then | own data for each |
| a fixed port | taken by a neighbour | port 0 |
| `t.Parallel` with a common table | a race | separate the data |
| without `-race` | a race in production | `go test -race` in CI |

## Related materials

- [Contracts](../03-contracts/overview.en.md)
- [Delivery](../11-delivery/overview.en.md)
- [Database tests in Go](../../../go-databases/modules/08-testing/overview.en.md)
- [Testing microservices](../../../microservices/modules/11-testing/overview.en.md)

## Sources

- [testing/synctest](https://pkg.go.dev/testing/synctest)
- [Testcontainers for Go: PostgreSQL](https://golang.testcontainers.org/modules/postgres/)
- [bufconn](https://pkg.go.dev/google.golang.org/grpc/test/bufconn)
