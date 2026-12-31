---
title: "06 · GORM"
lang: en
track: go-databases
kind: module
doc: overview
slug: 06-gorm
part: 2
levels: [1, 2, 3, 4]
tags: [golang, gorm, orm, hooks, n-plus-one]
versions: "Go 1.27, GORM 1.31, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · GORM

🌐 [Русский](overview.ru.md) · **English**

> GORM is an ORM for Go: queries are built from structs. The convenience is paid for by SQL not being visible in the code.

## In short

The module covers models, basic operations, associations, transactions, hooks and non-obvious queries.

## Key ideas

- A struct describes a table by naming conventions.
- Updating with a struct skips zero values.
- Associations are not loaded until asked for.
- Hooks and soft delete change behaviour unnoticed.
- An enabled SQL log shows what really happens.

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| a lot of uniform CRUD | GORM |
| complex queries, predictable SQL | pgx, sqlc |
| the schema in production | migrations, not `AutoMigrate` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | models, `Create`, `First`, `Where`, `Update` |
| [2. Advanced](advanced.en.md) | associations, `Preload`, transactions, zero values |
| [3. Expert](expert.en.md) | hooks, soft delete, hidden queries, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-databases 06-gorm level 5` |
| 6. Tests | not created yet — `/learn go-databases 06-gorm level 6` |

## Related materials

- [Transactions](../04-transactions/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Loading strategies in SQLAlchemy](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)
- [06 · SeaORM (Rust databases)](../../../rust-databases/modules/06-sea-orm/overview.en.md)
