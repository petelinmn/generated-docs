---
title: "04 · Транзакции"
lang: ru
track: go-databases
kind: module
doc: overview
slug: 04-transactions
part: 1
levels: [1, 2, 3, 4]
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Транзакции

🌐 **Русский** · [English](overview.en.md)

> Транзакция делает несколько запросов одним действием: либо всё, либо ничего.

## Коротко

Модуль разбирает транзакции в pgx и `database/sql`, изоляцию, потерянное обновление, повтор и savepoint.

## Ключевые идеи

- Все запросы транзакции идут через `tx`, а не через пул.
- `defer tx.Rollback` ставят сразу после `Begin`.
- После ошибки в PostgreSQL транзакция отменена целиком.
- Уровень изоляции определяет, что увидят параллельные транзакции.
- Конфликт сериализации лечится повтором всей транзакции.

## Минимальный пример

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

var ErrNotEnough = errors.New("not enough stock")

func order(ctx context.Context, pool *pgxpool.Pool, product string, quantity int) error {
	return pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		if _, err := tx.Exec(ctx, "INSERT INTO orders (product, quantity) VALUES ($1, $2)", product, quantity); err != nil {
			return err
		}
		tag, err := tx.Exec(ctx,
			"UPDATE stock SET left_count = left_count - $2 WHERE product = $1 AND left_count >= $2",
			product, quantity)
		if err != nil {
			return err
		}
		if tag.RowsAffected() == 0 {
			return ErrNotEnough // the INSERT above is rolled back too
		}
		return nil
	})
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()

	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS orders, stock;
		CREATE TABLE stock (product text PRIMARY KEY, left_count int NOT NULL);
		CREATE TABLE orders (id serial PRIMARY KEY, product text NOT NULL, quantity int NOT NULL);
		INSERT INTO stock VALUES ('sencha', 5);`)
	if err != nil {
		log.Fatal(err)
	}

	for _, quantity := range []int{3, 4} {
		err := order(ctx, pool, "sencha", quantity)
		fmt.Printf("order %d: %v\n", quantity, err)
	}

	var left, orders int
	err = pool.QueryRow(ctx, "SELECT left_count, (SELECT count(*) FROM orders) FROM stock").Scan(&left, &orders)
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println("left:", left, "orders:", orders)
}
```

```text
order 3: <nil>
order 4: not enough stock
left: 2 orders: 1
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| несколько связанных изменений | транзакция |
| одно изменение с условием | один запрос `UPDATE ... WHERE` |
| вызов внешней службы | вне транзакции |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Begin`, `Commit`, `Rollback`, граница в коде |
| [2. Продвинутая теория](advanced.ru.md) | уровни изоляции, блокировки, повтор при конфликте |
| [3. Экспертная теория](expert.ru.md) | savepoint, идемпотентность, взаимные блокировки, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-databases 04-transactions level 5` |
| 6. Тесты | пока не создан — `/learn go-databases 04-transactions level 6` |

## Связанные материалы

- [Пул и context](../03-pool-and-context/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [03 · Транзакции (Rust databases)](../../../rust-databases/modules/03-transactions/overview.ru.md)
- [07 · Миграции (Go databases)](../07-migrations/overview.ru.md)
- [10 · Слой доступа к данным (Go databases)](../10-design/overview.ru.md)
- [05 · Данные и outbox (Go microservices)](../../../go-microservices/modules/05-data-and-outbox/overview.ru.md)
