---
title: "06 · GORM: продвинутая теория"
lang: ru
track: go-databases
kind: module
doc: advanced
slug: 06-gorm
part: 2
tags: [golang, gorm, orm, hooks, n-plus-one]
versions: "Go 1.27, GORM 1.31, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · GORM: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Связи и N+1

```go
package main

import (
	"fmt"
	"log"
	"strings"
	"context"
	"time"

	"gorm.io/driver/postgres"
	"gorm.io/gorm"
	"gorm.io/gorm/logger"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Customer struct {
	ID     uint
	Name   string
	Orders []Order
}

type Order struct {
	ID         uint
	CustomerID uint
	Total      int
}

// counter is a logger that only counts statements.
type counter struct {
	logger.Interface
	queries *[]string
}

func (c counter) Trace(_ context.Context, _ time.Time, fc func() (string, int64), _ error) {
	sql, _ := fc()
	*c.queries = append(*c.queries, sql)
}

func main() {
	var queries []string
	db, err := gorm.Open(postgres.Open(dsn), &gorm.Config{Logger: counter{logger.Discard, &queries}})
	if err != nil {
		log.Fatal(err)
	}
	db.Exec("DROP TABLE IF EXISTS orders, customers")
	if err := db.AutoMigrate(&Customer{}, &Order{}); err != nil {
		log.Fatal(err)
	}

	queries = nil
	for _, name := range []string{"anna", "boris", "vera"} {
		db.Create(&Customer{Name: name, Orders: []Order{{Total: 100}, {Total: 200}}})
	}
	inserts := 0
	for _, q := range queries {
		if strings.HasPrefix(q, "INSERT") {
			inserts++
		}
	}
	fmt.Println("inserts for 3 customers:", inserts)

	var customers []Customer
	queries = nil
	db.Order("id").Find(&customers)
	for i := range customers {
		var orders []Order
		db.Where("customer_id = ?", customers[i].ID).Find(&orders)
	}
	fmt.Println("in a loop:", len(queries))

	queries = nil
	customers = nil
	db.Order("id").Preload("Orders").Find(&customers)
	fmt.Println("preload:", len(queries), len(customers[0].Orders))
	fmt.Println(queries[0])
}
```

```text
inserts for 3 customers: 6
in a loop: 4
preload: 2 2
SELECT * FROM "orders" WHERE "orders"."customer_id" IN (1,2,3)
```

- `Create` со вложенным срезом сам вставил и заказы: по два запроса на покупателя.
- Запрос в цикле — это 1 + N.
- `Preload` делает 2 запроса: второй берёт заказы всех покупателей через `IN`.

`Joins("Customer")` присоединяет связь «к одному» тем же запросом.

## Транзакции и блокировки

```go
package main

import (
	"errors"
	"fmt"
	"log"

	"gorm.io/driver/postgres"
	"gorm.io/gorm"
	"gorm.io/gorm/clause"
	"gorm.io/gorm/logger"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Stock struct {
	Product string `gorm:"primaryKey"`
	Left    int    `gorm:"column:left_count"`
}

var ErrNotEnough = errors.New("not enough stock")

func take(db *gorm.DB, product string, n int) error {
	return db.Transaction(func(tx *gorm.DB) error {
		var s Stock
		if err := tx.Clauses(clause.Locking{Strength: "UPDATE"}).First(&s, "product = ?", product).Error; err != nil {
			return err
		}
		if s.Left < n {
			return ErrNotEnough
		}
		return tx.Model(&s).Update("left_count", gorm.Expr("left_count - ?", n)).Error
	})
}

func main() {
	db, err := gorm.Open(postgres.Open(dsn), &gorm.Config{Logger: logger.Default.LogMode(logger.Silent)})
	if err != nil {
		log.Fatal(err)
	}
	db.Exec("DROP TABLE IF EXISTS stocks")
	db.AutoMigrate(&Stock{})
	db.Create(&Stock{Product: "sencha", Left: 5})

	fmt.Println(take(db, "sencha", 3))
	fmt.Println(take(db, "sencha", 3))
	var s Stock
	db.First(&s)
	fmt.Println("left:", s.Left)
}
```

```text
<nil>
not enough stock
left: 2
```

- `db.Transaction` фиксирует при `nil` и откатывает при ошибке.
- Внутри используют **только** `tx`.
- `clause.Locking` добавляет `FOR UPDATE`, `gorm.Expr` меняет значение выражением.

## Связанные материалы

- [Транзакции](../04-transactions/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Стратегии загрузки в SQLAlchemy](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)

## Источники

- [Preload](https://gorm.io/docs/preload.html)
- [Transactions](https://gorm.io/docs/transactions.html)
- [Locking](https://gorm.io/docs/advanced_query.html#Locking)
