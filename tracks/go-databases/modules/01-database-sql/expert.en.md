---
title: "01 · database/sql: expert"
lang: en
track: go-databases
kind: module
doc: expert
slug: 01-database-sql
part: 1
tags: [golang, database-sql, postgresql, sql, sql-injection]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 01 · database/sql: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## How *sql.DB works

```mermaid
flowchart TB
  Q["query"] --> I{"idle connection?"}
  I -->|"yes"| U["use it"]
  I -->|"no, below limit"| N["open new"]
  I -->|"no, at limit"| W["wait (until ctx is done)"]
  U --> R["release"] --> K{"idle slots free?"}
  K -->|"yes"| IDLE["keep idle"]
  K -->|"no"| X["close"]
```

| Setting | Default | Meaning |
|---|---|---|
| `SetMaxOpenConns` | 0 — unlimited | total connections |
| `SetMaxIdleConns` | 2 | kept idle |
| `SetConnMaxLifetime` | 0 — unlimited | connection age |
| `SetConnMaxIdleTime` | 0 — unlimited | idle time |

`db.Stats()` shows busy and idle connections and waiting (`WaitCount`, `WaitDuration`).

## Type conversions

```go
package main

import (
	"database/sql"
	"fmt"
	"time"

	_ "github.com/jackc/pgx/v5/stdlib"
)

type Status string

func main() {
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()

	var small int8
	fmt.Println(db.QueryRow("SELECT 1000").Scan(&small))

	var status Status
	var at time.Time
	var price string
	var raw any
	err := db.QueryRow("SELECT 'paid', '2026-12-30 10:00:00+00'::timestamptz, 12.50::numeric, 5::bigint").
		Scan(&status, &at, &price, &raw)
	fmt.Println(err, status, at.UTC().Format(time.RFC3339), price)
	fmt.Printf("%T\n", raw)
}
```

```text
sql: Scan error on column index 0, name "?column?": converting driver.Value type int64 ("1000") to a int8: value out of range
<nil> paid 2026-12-30T10:00:00Z 12.50
int64
```

- `Scan` checks overflow.
- A named string type is read without extra code.
- `numeric` is read as a string or a decimal type; `float64` loses money precision.
- `any` receives the type chosen by the driver.
- Your own type is plugged in with `sql.Scanner` and `driver.Valuer`.

## Gotchas

- `Scan` of `QueryRow` is mandatory: until it is called the connection is not released.
- Cancelling a query context may close the whole connection.
- `db.Exec("BEGIN")` does not open a transaction for later calls: they may go to another connection.
- Several commands in one string work only without parameters and depend on the driver.
- `sql.RawBytes` is valid only until the next `Next`.

## Interview questions

<details>
<summary>What is `*sql.DB`?</summary>


A concurrency-safe pool of connections.


</details>

<details>
<summary>Does `sql.Open` connect?</summary>


Not necessarily; `Ping` checks.


</details>

<details>
<summary>Why `rows.Err()`?</summary>


`Next` returns `false` both at the end and on an error.


</details>

<details>
<summary>What does `QueryRow` give when there are no rows?</summary>


`Scan` returns `sql.ErrNoRows`.


</details>

<details>
<summary>How to read `NULL`?</summary>


`sql.Null[T]`, `sql.NullString` or a pointer.


</details>

<details>
<summary>Why is concatenating SQL dangerous?</summary>


Data becomes code.


</details>

<details>
<summary>Why is `db.Exec("BEGIN")` a mistake?</summary>


Different calls may land on different connections.


</details>

<details>
<summary>What happens without `SetMaxOpenConns`?</summary>


Under load the server's `max_connections` can be exhausted.


</details>

<details>
<summary>Why `ConnMaxLifetime`?</summary>


Reconnections after a server switch and password rotation.


</details>

<details>
<summary>How to get the id of an inserted row in PostgreSQL?</summary>


`INSERT … RETURNING`.


</details>

## Code review checklist

- One pool per application, with limits.
- Parameters only.
- `Close` and `Err` on `Rows`.
- The `Context` variants everywhere.
- Inside a transaction only `tx`.
- Database errors do not reach the client.

## Related materials

- [Databases in Go](../../../golang/modules/13-databases/overview.en.md)
- [SQL in applications](../../../sql/modules/16-sql-in-applications/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [DB.Stats](https://pkg.go.dev/database/sql#DB.Stats)
- [sql.Scanner](https://pkg.go.dev/database/sql#Scanner)
- [Canceling in-progress operations](https://go.dev/doc/database/cancel-operations)
