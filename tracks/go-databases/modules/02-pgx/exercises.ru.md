---
title: "Упражнения: 02 · pgx"
lang: ru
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

# Упражнения: 02 · pgx

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Нужна таблица `goods` из первого примера.

## 1. Обобщённая выборка

**Задача:** функция `queryAll[T]`, возвращающая срез структур.

<details>
<summary>Подсказка</summary>


`Query` и `CollectRows` с `RowToStructByName[T]`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Поиск по тегу

**Задача:** названия товаров с заданным тегом.

<details>
<summary>Подсказка</summary>


`$1 = ANY(tags)` и `pgx.RowTo[string]`.


</details>

<details>
<summary>Решение</summary>


```go
rows, err := conn.Query(ctx, "SELECT name FROM goods WHERE $1 = ANY(tags) ORDER BY name", tag)
if err != nil {
	return nil, err
}
return pgx.CollectRows(rows, pgx.RowTo[string])
```


</details>

## 3. Атрибуты в структуру

**Задача:** читайте `attrs` не в `map`, а в структуру.

<details>
<summary>Подсказка</summary>


pgx разбирает `jsonb` в любой тип, понятный `encoding/json`.


</details>

<details>
<summary>Решение</summary>


```go
type Attrs struct {
	Grams int `json:"grams"`
}

var attrs Attrs
err := conn.QueryRow(ctx, "SELECT attrs FROM goods WHERE name = $1", "Sencha").Scan(&attrs)
```


</details>

## 4. Массовая загрузка

**Задача:** загрузите срез структур через `COPY`.

<details>
<summary>Подсказка</summary>


`pgx.CopyFromSlice`.


</details>

<details>
<summary>Решение</summary>


```go
_, err := conn.CopyFrom(ctx, pgx.Identifier{"visits"}, []string{"page", "n"},
	pgx.CopyFromSlice(len(visits), func(i int) ([]any, error) {
		return []any{visits[i].Page, visits[i].N}, nil
	}))
```


</details>
