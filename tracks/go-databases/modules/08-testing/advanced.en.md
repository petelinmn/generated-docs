---
title: "08 · Testing: advanced"
lang: en
track: go-databases
kind: module
doc: advanced
slug: 08-testing
part: 2
tags: [go, postgresql, testing, integration-testing, testcontainers]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## The last pack

A race cannot be checked in one transaction: real connections are needed.

```go
package shopdb

import (
	"errors"
	"sync"
	"sync/atomic"
	"testing"
)

func TestLastPack(t *testing.T) {
	t.Parallel()
	pool := ownDatabase(t)
	id, err := Add(t.Context(), pool, "Sencha", 3)
	if err != nil {
		t.Fatal(err)
	}

	var sold, refused atomic.Int64
	start := make(chan struct{})
	var buyers sync.WaitGroup
	for range 10 {
		buyers.Go(func() {
			<-start // everybody presses the button at once
			switch err := Take(t.Context(), pool, id, 1); {
			case err == nil:
				sold.Add(1)
			case errors.Is(err, ErrSoldOut):
				refused.Add(1)
			default:
				t.Error(err)
			}
		})
	}
	close(start)
	buyers.Wait()
	if sold.Load() != 3 || refused.Load() != 7 {
		t.Errorf("sold %d, refused %d", sold.Load(), refused.Load())
	}
}
```

```bash
export TEST_DATABASE_URL="postgres://postgres:postgres@127.0.0.1:55432/postgres"
go test -v -run TestLastPack -count=3 .
```

```text
--- PASS: TestLastPack (0.10s)
--- PASS: TestLastPack (0.10s)
--- PASS: TestLastPack (0.10s)
PASS
ok  	demo/shopdb	0.8s
```

Ten buyers pressed the button at once, exactly three packs were sold. The channel `start` releases everybody together, `-count=3` repeats the test: races do not show up every time. The test has its own database, so `t.Parallel()` is safe.

## A database in a container

In CI and on a new colleague's machine there may be no PostgreSQL. testcontainers starts a container from a test:

```go
package shopdb

import (
	"context"
	"testing"

	"github.com/testcontainers/testcontainers-go"
	"github.com/testcontainers/testcontainers-go/modules/postgres"
)

func startPostgres(t *testing.T) string {
	ctx := context.Background()
	container, err := postgres.Run(ctx, "postgres:17-alpine",
		postgres.WithDatabase("shop"),
		postgres.BasicWaitStrategies(), // the server restarts once during the first start
	)
	testcontainers.CleanupContainer(t, container)
	if err != nil {
		t.Fatal(err)
	}
	return container.MustConnectionString(ctx, "sslmode=disable")
}
```

> ⚠️ Verify: this fragment was written from the testcontainers-go documentation and was not run: a working Docker is needed.

A container starts for seconds, so it is raised once per package in `TestMain`, and isolation comes from transactions and templates. In GitHub Actions it is simpler to declare `services: postgres` and pass the address in a variable.

## Speed

- A test database does not need durability: `fsync=off`, `full_page_writes=off`, data in memory (`tmpfs`).
- Go packages are tested in parallel: the name of the template database must differ in every package.
- Data is created by functions with sensible values: `newTea(t, tx, withStock(3))`. A test shows only what matters to it.

## Without a database

```bash
unset TEST_DATABASE_URL
go test -v .
```

```text
TEST_DATABASE_URL is not set: database tests are skipped
ok  	demo/shopdb	0.2s
```

## Related materials

- [Migrations](../07-migrations/overview.en.md)
- [Testing web applications](../../../go-web/modules/09-testing/overview.en.md)
- [Testing databases in Rust](../../../rust-databases/modules/08-testing/overview.en.md)

## Sources

- [Testcontainers for Go: Postgres](https://golang.testcontainers.org/modules/postgres/)
- [GitHub Actions: PostgreSQL service containers](https://docs.github.com/en/actions/tutorials/use-containerized-services/create-postgresql-service-containers)
