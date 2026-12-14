---
title: "13 · Базы данных: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 13-databases
part: 2
tags: [golang, database, sql, transaction, connection-pool, sql-injection]
versions: "Go 1.27; database/sql; modernc.org/sqlite 1.64.0"
status: draft
updated: 2026-12-08
---

# 13 · Базы данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Запросы и безопасные параметры.

## Подключение и запросы

Драйвер регистрируется пустым импортом `_ "modernc.org/sqlite"`. Функция `open` в конце программы создаёт базу в памяти; в остальных примерах она такая же.

`main.go`:

```go
package main

import (
	"database/sql"
	"errors"
	"fmt"

	_ "modernc.org/sqlite"
)

type User struct {
	ID   int
	Name string
}

func main() {
	db := open(users)
	defer db.Close()

	res, err := db.Exec("INSERT INTO users (name) VALUES (?)", "Eve")
	if err != nil {
		panic(err)
	}
	id, _ := res.LastInsertId()
	fmt.Println("inserted id", id)

	var u User
	err = db.QueryRow("SELECT id, name FROM users WHERE id = ?", 1).Scan(&u.ID, &u.Name)
	fmt.Println(u, err)
	err = db.QueryRow("SELECT id, name FROM users WHERE id = ?", 99).Scan(&u.ID, &u.Name)
	fmt.Println("not found:", errors.Is(err, sql.ErrNoRows))

	rows, err := db.Query("SELECT id, name FROM users ORDER BY id")
	if err != nil {
		panic(err)
	}
	defer rows.Close() // returns the connection to the pool
	for rows.Next() {
		if err := rows.Scan(&u.ID, &u.Name); err != nil {
			panic(err)
		}
		fmt.Println(u.ID, u.Name)
	}
	if err := rows.Err(); err != nil { // Next also stops on errors
		panic(err)
	}
}

// open creates an in-memory database. One connection: every ":memory:"
// connection would otherwise get its own empty database.
func open(setup string) *sql.DB {
	db, err := sql.Open("sqlite", ":memory:")
	if err != nil {
		panic(err)
	}
	db.SetMaxOpenConns(1)
	if _, err := db.Exec(setup); err != nil {
		panic(err)
	}
	return db
}

const users = `
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT NOT NULL, city TEXT);
INSERT INTO users (name, city) VALUES ('Ann', 'Oslo'), ('Bob', NULL);`
```

```console
$ go run .
inserted id 3
{1 Ann} <nil>
not found: true
1 Ann
2 Bob
3 Eve
```

`sql.Open` не обязательно соединяется с базой: при старте сервиса вызывайте `PingContext`.

## NULL

`main.go`:

```go
package main

import (
	"database/sql"
	"fmt"

	_ "modernc.org/sqlite"
)

func main() {
	db := open(users)
	defer db.Close()
	const q = "SELECT city FROM users WHERE name = 'Bob'"

	var plain string
	fmt.Println(db.QueryRow(q).Scan(&plain))

	var null sql.Null[string]
	var ptr *string
	db.QueryRow(q).Scan(&null)
	db.QueryRow(q).Scan(&ptr)
	fmt.Println(null.Valid, ptr == nil)

	var city string
	db.QueryRow("SELECT COALESCE(city, 'unknown') FROM users WHERE name = 'Bob'").Scan(&city)
	fmt.Println(city)
}

// open creates an in-memory database. One connection: every ":memory:"
// connection would otherwise get its own empty database.
func open(setup string) *sql.DB {
	db, err := sql.Open("sqlite", ":memory:")
	if err != nil {
		panic(err)
	}
	db.SetMaxOpenConns(1)
	if _, err := db.Exec(setup); err != nil {
		panic(err)
	}
	return db
}

const users = `
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT NOT NULL, city TEXT);
INSERT INTO users (name, city) VALUES ('Ann', 'Oslo'), ('Bob', NULL);`
```

```console
$ go run .
sql: Scan error on column index 0, name "city": converting NULL to string is unsupported
false true
unknown
```

## SQL-инъекции

`main.go`:

```go
package main

import (
	"database/sql"
	"fmt"

	_ "modernc.org/sqlite"
)

func count(db *sql.DB, query string, args ...any) (n int) {
	if err := db.QueryRow(query, args...).Scan(&n); err != nil {
		panic(err)
	}
	return n
}

func main() {
	db := open(users)
	defer db.Close()
	input := "x' OR '1'='1"

	fmt.Println(count(db, "SELECT COUNT(*) FROM users WHERE name = '"+input+"'")) // injected
	fmt.Println(count(db, "SELECT COUNT(*) FROM users WHERE name = ?", input))    // just a value
}

// open creates an in-memory database. One connection: every ":memory:"
// connection would otherwise get its own empty database.
func open(setup string) *sql.DB {
	db, err := sql.Open("sqlite", ":memory:")
	if err != nil {
		panic(err)
	}
	db.SetMaxOpenConns(1)
	if _, err := db.Exec(setup); err != nil {
		panic(err)
	}
	return db
}

const users = `
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT NOT NULL, city TEXT);
INSERT INTO users (name, city) VALUES ('Ann', 'Oslo'), ('Bob', NULL);`
```

```console
$ go run .
2
0
```

Параметрами передаются только значения. Имена таблиц и столбцов так не передать: берите их из списка разрешённых. Синтаксис параметра зависит от базы: `?` в SQLite и MySQL, `$1` в PostgreSQL, `@name` в SQL Server.

> ⚠️ Проверить: 

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [12 · HTTP-сервисы](../../modules/12-http-services/overview.ru.md)
- [Транзакции в PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Шаблоны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md)

## Источники

- [database/sql](https://pkg.go.dev/database/sql)
- [Accessing a relational database](https://go.dev/doc/tutorial/database-access)
- [Managing connections](https://go.dev/doc/database/manage-connections)
- [Executing transactions](https://go.dev/doc/database/execute-transactions)
- [Avoiding SQL injection](https://go.dev/doc/database/sql-injection)
- [modernc.org/sqlite](https://pkg.go.dev/modernc.org/sqlite)
