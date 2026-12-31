---
title: "06 · GORM: basics"
lang: en
track: go-databases
kind: module
doc: basics
slug: 06-gorm
part: 2
tags: [golang, gorm, orm, hooks, n-plus-one]
versions: "Go 1.27, GORM 1.31, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · GORM: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-database-sql/basics.en.md), [module 04](../04-transactions/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The admin part of "Tea Stall" is forms over tables: create a product, find, change, delete. An **ORM** (object-relational mapping) saves writing SQL and `Scan` for such operations: a table is described by a struct. By the end of the module the reader can:

- describe a model and do the basic operations;
- see which SQL is sent;
- not fall into the zero-value trap.

## Model: a translator

The program speaks structs, the database SQL. GORM translates.

```mermaid
flowchart LR
  A["Go struct Product"] --> G[GORM] --> Q["INSERT / SELECT / UPDATE products"]
  Q --> D[(PostgreSQL)]
```

Conventions: the `Product` type is the `products` table, the `ID` field the primary key, the `CustomerID` field a foreign key to `Customer`.

## Setup

The same PostgreSQL on port 55432 as in [module 01](../01-database-sql/basics.en.md) is needed.

## Basic operations

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"gorm.io/driver/postgres"
	"gorm.io/gorm"
	"gorm.io/gorm/logger"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Product struct {
	ID    uint
	Name  string `gorm:"not null;unique"`
	Price int
	Stock int
}

func main() {
	ctx := context.Background()
	db, err := gorm.Open(postgres.Open(dsn), &gorm.Config{Logger: logger.Default.LogMode(logger.Silent)})
	if err != nil {
		log.Fatal(err)
	}
	db.Exec("DROP TABLE IF EXISTS products")
	if err := db.AutoMigrate(&Product{}); err != nil {
		log.Fatal(err)
	}

	sencha := Product{Name: "Sencha", Price: 450, Stock: 5}
	if err := gorm.G[Product](db).Create(ctx, &sencha); err != nil {
		log.Fatal(err)
	}
	fmt.Println("id after create:", sencha.ID)

	found, err := gorm.G[Product](db).Where("name = ?", "Sencha").First(ctx)
	fmt.Println(found.Name, found.Price, err)

	_, err = gorm.G[Product](db).Where("name = ?", "Puer").First(ctx)
	fmt.Println("not found:", errors.Is(err, gorm.ErrRecordNotFound))

	rows, err := gorm.G[Product](db).Where("id = ?", sencha.ID).Update(ctx, "price", 500)
	fmt.Println("updated:", rows, err)

	all, err := gorm.G[Product](db).Where("price > ?", 100).Order("id").Find(ctx)
	fmt.Println(len(all), all[0].Price, err)

	rows, err = gorm.G[Product](db).Where("id = ?", sencha.ID).Delete(ctx)
	fmt.Println("deleted:", rows, err)
}
```

```text
id after create: 1
Sencha 450 <nil>
not found: true
updated: 1 <nil>
1 500 <nil>
deleted: 1 <nil>
```

Walkthrough:

- `gorm.G[Product](db)` is the generic interface: it takes a `context` and returns a typed result with an error. Older code has `db.First(&p)` with an `.Error` check.
- `?` in a condition is a query parameter; values must not be put in as a string.
- `First` with no result returns `ErrRecordNotFound`; `Find` an empty slice with no error.
- `AutoMigrate` creates and extends tables; handy for examples, production uses migrations.

## The SQL that results

`DryRun` builds a query without executing it.

```go
package main

import (
	"fmt"

	"gorm.io/driver/postgres"
	"gorm.io/gorm"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Product struct {
	ID    uint
	Name  string
	Price int
	Stock int
}

func main() {
	db, err := gorm.Open(postgres.Open(dsn), &gorm.Config{DryRun: true})
	if err != nil {
		panic(err)
	}
	show := func(tx *gorm.DB) {
		fmt.Println(db.Dialector.Explain(tx.Statement.SQL.String(), tx.Statement.Vars...))
	}

	var p Product
	show(db.First(&p, 7))
	show(db.Where(&Product{Name: "Sencha", Price: 0}).Find(&[]Product{}))
	show(db.Model(&Product{ID: 7}).Updates(Product{Price: 500, Stock: 0}))
	show(db.Model(&Product{ID: 7}).Updates(map[string]any{"price": 500, "stock": 0}))
	show(db.Save(&Product{ID: 7, Name: "Sencha"}))
}
```

```text
SELECT * FROM "products" WHERE "products"."id" = 7 ORDER BY "products"."id" LIMIT 1
SELECT * FROM "products" WHERE "products"."name" = 'Sencha'
UPDATE "products" SET "price"=500 WHERE "id" = 7
UPDATE "products" SET "price"=500,"stock"=0 WHERE "id" = 7
UPDATE "products" SET "name"='Sencha',"price"=0,"stock"=0 WHERE "id" = 7
```

- A struct condition skipped `Price: 0`.
- `Updates` with a struct skipped `Stock: 0`, with a map it wrote it.
- `Save` updates **all** columns, empty ones included.

This is the most common GORM mistake: "cannot set stock to zero". For zero values use a `map`, `Select("stock")` or `Update` of one column.

## When to use

| Criterion | GORM | sqlc | pgx |
|---|---|---|---|
| simple CRUD | little code | SQL is written | everything is written |
| SQL visible | no | yes | yes |
| errors in a query | at run time | at generation | at run time |
| dynamic filters | convenient | awkward | by hand |

## Try it yourself

<details>
<summary>What does `Where(&Product{Price: 0})` return when searching for free products?</summary>


There will be no condition at all: all products come back. `Where("price = ?", 0)` is needed.


</details>

<details>
<summary>What changes in `crud` if `Where` before `Delete` is removed?</summary>


GORM returns `ErrMissingWhereClause`: deleting a whole table without a condition is forbidden by default.


</details>

## Beginner mistakes

- ❌ Not checking an operation's error → ✅ check every one.
- ❌ `Updates(struct)` to zero a value → ✅ a `map` or `Select`.
- ❌ `fmt.Sprintf` in `Where` → ✅ `?` parameters.
- ❌ `AutoMigrate` on a production database → ✅ migrations.

## Summary

- Structs and conventions replace routine SQL.
- Zero values in a struct are "invisible" to conditions and `Updates`.
- A missing record is an error only for `First`, `Take`, `Last`.
- It pays to look at the SQL.

**Next:** the schema changes along with the code, and `AutoMigrate` is not enough for that: [module 07 in the roadmap](../../overview.en.md).

## Related materials

- [Transactions](../04-transactions/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Loading strategies in SQLAlchemy](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)

## Sources

- [GORM: the generics way](https://gorm.io/docs/the_generics_way.html)
- [Update](https://gorm.io/docs/update.html)
- [Query](https://gorm.io/docs/query.html)
