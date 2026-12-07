---
title: "Exercises: 13 · Databases"
lang: en
track: golang
kind: module
doc: exercises
slug: 13-databases
part: 2
tags: [golang, database, sql, transaction, connection-pool, sql-injection]
versions: "Go 1.27; database/sql; modernc.org/sqlite 1.64.0"
status: draft
updated: 2026-12-07
---

# Exercises: 13 · Databases

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Search by city

**Task:** return the names of users without a city or from Oslo, alphabetically.

**Expected result:** `[Ann Bob]`.

<details><summary>Hint</summary>

`IS NULL OR city = ?`.

</details>

<details><summary>Solution</summary>

`main.go`:

```go
package main

import (
	"database/sql"
	"fmt"

	_ "modernc.org/sqlite"
)

func names(db *sql.DB, city string) ([]string, error) {
	rows, err := db.Query("SELECT name FROM users WHERE city IS NULL OR city = ? ORDER BY name", city)
	if err != nil {
		return nil, err
	}
	defer rows.Close()
	var out []string
	for rows.Next() {
		var n string
		if err := rows.Scan(&n); err != nil {
			return nil, err
		}
		out = append(out, n)
	}
	return out, rows.Err()
}

func main() {
	db := open(users)
	defer db.Close()
	fmt.Println(names(db, "Oslo"))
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
[Ann Bob] <nil>
```

</details>

## 2. All or nothing

**Task:** insert names in one transaction; a duplicate cancels the whole batch.

**Expected result:** After the failed batch there are still 2 rows.

<details><summary>Hint</summary>

`UNIQUE` and `defer tx.Rollback()`.

</details>

<details><summary>Solution</summary>

`main.go`:

```go
package main

import (
	"database/sql"
	"fmt"

	_ "modernc.org/sqlite"
)

func insertAll(db *sql.DB, names ...string) error {
	tx, err := db.Begin()
	if err != nil {
		return err
	}
	defer tx.Rollback()
	for _, n := range names {
		if _, err := tx.Exec("INSERT INTO tags (name) VALUES (?)", n); err != nil {
			return err
		}
	}
	return tx.Commit()
}

func main() {
	db := open("CREATE TABLE tags (name TEXT UNIQUE)")
	defer db.Close()
	fmt.Println(insertAll(db, "go", "sql"))
	fmt.Println(insertAll(db, "db", "go") != nil)

	var n int
	db.QueryRow("SELECT COUNT(*) FROM tags").Scan(&n)
	fmt.Println(n)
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
<nil>
true
2
```

</details>

## 3. A generic query

**Task:** a `queryAll[T]` function takes a query and a row-scanning function.

**Expected result:** `[Ann Bob]`.

<details><summary>Hint</summary>

The function receives `*sql.Rows`.

</details>

<details><summary>Solution</summary>

`main.go`:

```go
package main

import (
	"database/sql"
	"fmt"

	_ "modernc.org/sqlite"
)

func queryAll[T any](db *sql.DB, scan func(*sql.Rows) (T, error), query string, args ...any) ([]T, error) {
	rows, err := db.Query(query, args...)
	if err != nil {
		return nil, err
	}
	defer rows.Close()
	var out []T
	for rows.Next() {
		v, err := scan(rows)
		if err != nil {
			return nil, err
		}
		out = append(out, v)
	}
	return out, rows.Err()
}

func main() {
	db := open(users)
	defer db.Close()
	names, err := queryAll(db, func(r *sql.Rows) (s string, err error) {
		return s, r.Scan(&s)
	}, "SELECT name FROM users ORDER BY id")
	fmt.Println(names, err)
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
[Ann Bob] <nil>
```

</details>
