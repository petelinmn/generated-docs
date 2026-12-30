---
title: "Exercises: 02 · pgx"
lang: en
track: go-databases
kind: module
doc: exercises
slug: 02-pgx
part: 1
tags: [golang, pgx, postgresql, jsonb, batch]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Exercises: 02 · pgx

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The `goods` table from the first example is needed.

## 1. A generic selection

**Task:** a function `queryAll[T]` returning a slice of structs.

<details>
<summary>Hint</summary>


`Query` and `CollectRows` with `RowToStructByName[T]`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"context"
	"fmt"

	"github.com/jackc/pgx/v5"
)

type Item struct {
	ID   int
	Name string
}

func queryAll[T any](ctx context.Context, conn *pgx.Conn, sql string, args ...any) ([]T, error) {
	rows, err := conn.Query(ctx, sql, args...)
	if err != nil {
		return nil, err
	}
	return pgx.CollectRows(rows, pgx.RowToStructByName[T])
}

func main() {
	ctx := context.Background()
	conn, _ := pgx.Connect(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer conn.Close(ctx)
	fmt.Println(queryAll[Item](ctx, conn, "SELECT id, name FROM goods ORDER BY id"))
}
```

```text
[{1 Sencha} {2 Assam}] <nil>
```


</details>

## 2. Search by tag

**Task:** names of products with a given tag.

<details>
<summary>Hint</summary>


`$1 = ANY(tags)` and `pgx.RowTo[string]`.


</details>

<details>
<summary>Solution</summary>


```go
rows, err := conn.Query(ctx, "SELECT name FROM goods WHERE $1 = ANY(tags) ORDER BY name", tag)
if err != nil {
	return nil, err
}
return pgx.CollectRows(rows, pgx.RowTo[string])
```


</details>

## 3. Attributes into a struct

**Task:** read `attrs` into a struct rather than a `map`.

<details>
<summary>Hint</summary>


pgx decodes `jsonb` into any type `encoding/json` understands.


</details>

<details>
<summary>Solution</summary>


```go
type Attrs struct {
	Grams int `json:"grams"`
}

var attrs Attrs
err := conn.QueryRow(ctx, "SELECT attrs FROM goods WHERE name = $1", "Sencha").Scan(&attrs)
```


</details>

## 4. Bulk loading

**Task:** load a slice of structs through `COPY`.

<details>
<summary>Hint</summary>


`pgx.CopyFromSlice`.


</details>

<details>
<summary>Solution</summary>


```go
_, err := conn.CopyFrom(ctx, pgx.Identifier{"visits"}, []string{"page", "n"},
	pgx.CopyFromSlice(len(visits), func(i int) ([]any, error) {
		return []any{visits[i].Page, visits[i].N}, nil
	}))
```


</details>
