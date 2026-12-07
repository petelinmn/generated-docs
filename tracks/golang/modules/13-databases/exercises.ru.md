---
title: "Упражнения: 13 · Базы данных"
lang: ru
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

# Упражнения: 13 · Базы данных

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Поиск по городу

**Задача:** верните имена пользователей без города или из Oslo, по алфавиту.

**Ожидаемый результат:** `[Ann Bob]`.

<details><summary>Подсказка</summary>

`IS NULL OR city = ?`.

</details>

<details><summary>Решение</summary>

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

## 2. Всё или ничего

**Задача:** вставьте имена одной транзакцией; дубликат отменяет всю пачку.

**Ожидаемый результат:** После неудачной пачки строк по-прежнему 2.

<details><summary>Подсказка</summary>

`UNIQUE` и `defer tx.Rollback()`.

</details>

<details><summary>Решение</summary>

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

## 3. Обобщённая выборка

**Задача:** функция `queryAll[T]` принимает запрос и функцию сканирования строки.

**Ожидаемый результат:** `[Ann Bob]`.

<details><summary>Подсказка</summary>

Функция получает `*sql.Rows`.

</details>

<details><summary>Решение</summary>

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
