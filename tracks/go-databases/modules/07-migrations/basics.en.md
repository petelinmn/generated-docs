---
title: "07 · Migrations: basics"
lang: en
track: go-databases
kind: module
doc: basics
slug: 07-migrations
part: 2
tags: [go, postgresql, migrations, zero-downtime, schema]
versions: "Go 1.27, goose 3.30, golang-migrate 4.20, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Migrations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-database-sql/basics.en.md), [module 04](../04-transactions/basics.en.md) · **Time:** ~1 h

## What this module is about

A developer added a column on their machine, rolled out the program, and it crashed: the production database has no such column. Somebody fixed the table by hand, and now nobody knows how the databases differ. By the end of the module the reader can:

- describe changes with files;
- apply them with a command and from a program;
- not break the running version.

## Model: a repair log

A building has a log: "1: built, 2: made a window". The same house can be repeated elsewhere by it. A database keeps the number of the last completed entry in a special table. A **migrator** compares the number with a folder of files and runs the missing ones. An old entry must not be rewritten: in some houses it has already been carried out.

```mermaid
flowchart LR
  F[files 1, 2, 3] --> M[migrator]
  V[(version table: 1)] --> M
  M -->|runs 2, then 3| D[(database)]
  M -->|saves 3| V
```

## Setup

PostgreSQL on port 55432 as in [module 01](../01-database-sql/basics.en.md), and a database for every experiment (any client can create them):

```bash
for name in migrate_cli migrate_app migrate_dirty migrate_lock; do
  docker exec learn-godb createdb -U postgres "$name"
done
```

The goose command:

```bash
go get -tool github.com/pressly/goose/v3/cmd/goose@latest
go tool goose --version
```

Below the command is written shortly: `goose`.

## The first migrations

`migrations/00001_create_teas.sql`:

```sql
-- +goose Up
CREATE TABLE teas (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name  text NOT NULL UNIQUE,
    price int  NOT NULL CHECK (price > 0)
);

-- +goose Down
DROP TABLE teas;
```

`migrations/00002_add_origin.sql`:

```sql
-- +goose Up
ALTER TABLE teas ADD COLUMN origin text NOT NULL DEFAULT 'unknown';

-- +goose Down
ALTER TABLE teas DROP COLUMN origin;
```

```bash
export GOOSE_DRIVER=postgres GOOSE_MIGRATION_DIR=migrations
export GOOSE_DBSTRING="postgres://postgres:postgres@127.0.0.1:55432/migrate_cli"
goose up
goose status
goose down
```

```text
OK   00001_create_teas.sql (5ms)
OK   00002_add_origin.sql (5ms)
goose: successfully migrated database to version: 2
    Applied At                  Migration
    =======================================
    Thu Dec 31 12:00:00 2026 -- 00001_create_teas.sql
    Thu Dec 31 12:00:00 2026 -- 00002_add_origin.sql
OK   00002_add_origin.sql (5ms)
```

Walkthrough:

- The comments `-- +goose Up` and `-- +goose Down` divide the file: do and undo.
- `up` ran both files and remembered the numbers in the table `goose_db_version`.
- Every file is a transaction of its own: on an error the changes of this file are undone.
- `down` undid the last one. This is convenient in development. In a production database `DROP COLUMN` erases data, so a new migration forward is written there more often.
- A new file is created by `goose create add_stock sql`; by default the number is a date and time, so two branches do not take one number.

## Running from a program

The files are put inside the program. `migrations/migrations.go`:

```go
package migrations

import "embed"

//go:embed *.sql
var FS embed.FS
```

```go
package main

import (
	"context"
	"database/sql"
	"fmt"
	"log"
	"sync"

	_ "github.com/jackc/pgx/v5/stdlib"
	"github.com/pressly/goose/v3"
	"github.com/pressly/goose/v3/lock"

	"demo/migrations"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/migrate_app"

func migrate(ctx context.Context, db *sql.DB) ([]*goose.MigrationResult, error) {
	locker, err := lock.NewPostgresSessionLocker() // only one copy migrates, the others wait
	if err != nil {
		return nil, err
	}
	provider, err := goose.NewProvider(goose.DialectPostgres, db, migrations.FS, goose.WithSessionLocker(locker))
	if err != nil {
		return nil, err
	}
	return provider.Up(ctx)
}

func main() {
	ctx := context.Background()
	db, err := sql.Open("pgx", dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()

	var copies sync.WaitGroup
	var mu sync.Mutex
	applied := 0
	for range 3 { // three copies of the program start at the same time
		copies.Go(func() {
			results, err := migrate(ctx, db)
			if err != nil {
				log.Fatal(err)
			}
			mu.Lock()
			defer mu.Unlock()
			applied += len(results)
		})
	}
	copies.Wait()
	fmt.Println("applied by all copies:", applied)

	var version int
	if err := db.QueryRowContext(ctx, "SELECT max(version_id) FROM goose_db_version").Scan(&version); err != nil {
		log.Fatal(err)
	}
	fmt.Println("version:", version)
}
```

```text
applied by all copies: 2
version: 2
```

Walkthrough:

- `go:embed` puts the files into the executable: the version of the program and the schema do not drift apart.
- Three copies started together, and the migrations were applied once. `WithSessionLocker` takes a lock in PostgreSQL: the first copy works, the others wait and find nothing to do.
- For `database/sql` the pgx driver from [module 02](../02-pgx/basics.en.md) is used.

Running at the start is simple. A separate rollout step is more reliable: an ordinary program has no right to change the schema, and a long migration does not disturb the start checks.

## When to use

| Criterion | goose | golang-migrate | Atlas |
|---|---|---|---|
| files | one per version | two: `up` and `down` | a schema or files |
| migrations in Go | yes | no | no |
| finds the difference itself | no | no | yes |
| a check of dangerous changes | no | no | yes |

## Try it yourself

<details>
<summary>Make a mistake in the second file and run `up`.</summary>


The first migration stays, the second is undone as a whole, `status` shows it as `Pending`.


</details>

<details>
<summary>Change an already applied file and run `up` again.</summary>


Nothing happens: goose compares numbers and not contents. The databases silently drift apart.


</details>

## Beginner mistakes

- ❌ Editing an applied file → ✅ a new migration.
- ❌ Changing the production database by hand → ✅ a file and a PR.
- ❌ `NOT NULL` without a default for a filled table → ✅ `DEFAULT` or the three steps from [advanced](advanced.en.md).
- ❌ Rolling out the code before the schema → ✅ first a compatible migration.

## Summary

- The schema lives in Git, the version number in the database.
- One migration is one change, forward.
- A lock does not let copies disturb each other.

**Next:** migrations are useful for tests too: a real database for checking queries is built from them: [module 08](../08-testing/overview.en.md).

## Related materials

- [Transactions](../04-transactions/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Alembic](../../../sqlalchemy/modules/08-alembic/overview.en.md)
- [Migrations in Rust](../../../rust-databases/modules/04-migrations/overview.en.md)

## Sources

- [goose](https://pressly.github.io/goose/)
- [golang-migrate](https://github.com/golang-migrate/migrate)
