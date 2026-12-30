---
title: "01 · database/sql: продвинутая теория"
lang: ru
track: go-databases
kind: module
doc: advanced
slug: 01-database-sql
part: 1
tags: [golang, database-sql, postgresql, sql, sql-injection]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 01 · database/sql: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Параметры и SQL-инъекция

```go
package main

import (
	"database/sql"
	"fmt"

	_ "github.com/jackc/pgx/v5/stdlib"
)

func count(db *sql.DB, query string, args ...any) (n int) {
	if err := db.QueryRow(query, args...).Scan(&n); err != nil {
		fmt.Println(err)
	}
	return n
}

func main() {
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()

	input := "x' OR '1'='1"
	unsafe := "SELECT count(*) FROM products WHERE name = '" + input + "'"
	fmt.Println("concatenated:", count(db, unsafe))
	fmt.Println("parameter:   ", count(db, "SELECT count(*) FROM products WHERE name = $1", input))
	fmt.Println("list:        ", count(db, "SELECT count(*) FROM products WHERE id = ANY($1)", []int{1, 2, 3}))
}
```

```text
concatenated: 2
parameter:    0
list:         2
```

- Склейка превратила данные в часть запроса: условие стало всегда истинным.
- Параметр передаётся отдельно от текста и остаётся значением.
- Параметром нельзя задать имя таблицы или столбца: их выбирают из списка разрешённых в коде.
- `= ANY($1)` заменяет сборку `IN (...)`; передачу среза поддерживает драйвер pgx, не любой.

## Ошибки базы и результат Exec

```go
package main

import (
	"database/sql"
	"errors"
	"fmt"

	"github.com/jackc/pgx/v5/pgconn"
	_ "github.com/jackc/pgx/v5/stdlib"
)

var ErrDuplicate = errors.New("already exists")

func addTag(db *sql.DB, name string) error {
	_, err := db.Exec("INSERT INTO tags (name) VALUES ($1)", name)
	if pgErr, ok := errors.AsType[*pgconn.PgError](err); ok && pgErr.Code == "23505" {
		return fmt.Errorf("tag %q: %w", name, ErrDuplicate)
	}
	return err
}

func main() {
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()
	db.Exec("DROP TABLE IF EXISTS tags; CREATE TABLE tags (name text PRIMARY KEY)")

	fmt.Println(addTag(db, "green"))
	err := addTag(db, "green")
	fmt.Println(errors.Is(err, ErrDuplicate), err)

	result, _ := db.Exec("UPDATE tags SET name = name WHERE name = $1", "black")
	affected, _ := result.RowsAffected()
	fmt.Println("affected:", affected)
	_, err = result.LastInsertId()
	fmt.Println(err)
}
```

```text
<nil>
true tag "green": already exists
affected: 0
LastInsertId is not supported by this driver
```

- Код ошибки PostgreSQL (SQLSTATE) надёжнее разбора текста.
- Драйверную ошибку переводят в свою на границе слоя доступа.
- `LastInsertId` в PostgreSQL не работает: используют `RETURNING`.

## Выделенное соединение и подготовленные запросы

```go
package main

import (
	"context"
	"database/sql"
	"fmt"

	_ "github.com/jackc/pgx/v5/stdlib"
)

func main() {
	ctx := context.Background()
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()

	conn, _ := db.Conn(ctx) // one physical connection until Close
	defer conn.Close()
	conn.ExecContext(ctx, "CREATE TEMP TABLE scratch (n int)")
	conn.ExecContext(ctx, "INSERT INTO scratch VALUES (1)")

	var n int
	err := conn.QueryRowContext(ctx, "SELECT count(*) FROM scratch").Scan(&n)
	fmt.Println("same connection:", n, err)
	err = db.QueryRowContext(ctx, "SELECT count(*) FROM scratch").Scan(&n)
	fmt.Println("another one:", err)

	statement, _ := db.PrepareContext(ctx, "SELECT $1::int * 2")
	defer statement.Close()
	for i := range 3 {
		statement.QueryRowContext(ctx, i).Scan(&n)
		fmt.Print(n, " ")
	}
	fmt.Println()
}
```

```text
same connection: 1 <nil>
another one: ERROR: relation "scratch" does not exist (SQLSTATE 42P01)
0 2 4
```

- Временные таблицы, `SET`, advisory-блокировки живут в соединении: нужен `db.Conn` или транзакция.
- `conn.Close` возвращает соединение в пул.
- `PrepareContext` разбирает запрос один раз для многих вызовов; `Stmt` закрывают.
- pgx и так кэширует подготовленные запросы, поэтому явный `Prepare` нужен редко.

## Транзакции

`db.BeginTx` занимает соединение до `Commit` или `Rollback`; все запросы внутри идут через `tx`, а не через `db`. Подробнее — [модуль 04 в дорожной карте](../../overview.ru.md) и [транзакции в SQL](../../../sql/modules/12-transactions-and-isolation/overview.ru.md).

## Связанные материалы

- [Базы данных в Go](../../../golang/modules/13-databases/overview.ru.md)
- [SQL в приложениях](../../../sql/modules/16-sql-in-applications/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [Avoiding SQL injection](https://go.dev/doc/database/sql-injection)
- [Managing connections](https://go.dev/doc/database/manage-connections)
- [PostgreSQL error codes](https://www.postgresql.org/docs/17/errcodes-appendix.html)
