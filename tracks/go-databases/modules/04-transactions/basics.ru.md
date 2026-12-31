---
title: "04 · Транзакции: базовая теория"
lang: ru
track: go-databases
kind: module
doc: basics
slug: 04-transactions
part: 1
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Транзакции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-pgx/basics.ru.md), [модуль 03](../03-pool-and-context/basics.ru.md), [транзакции в SQL](../../../sql/modules/12-transactions-and-isolation/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Заказ в «Лавке чая» — это две записи: строка заказа и уменьшение остатка. Если программа упадёт между ними или товара не хватит, останется заказ без списания. К концу модуля читатель умеет:

- объединять запросы в транзакцию;
- гарантированно откатывать её при ошибке;
- не выйти случайно за её пределы.

## Модель: черновик перевода

**Транзакция** (transaction) — набор изменений, который применяется целиком при `COMMIT` или отменяется при `ROLLBACK`. Пока она не зафиксирована, другие соединения изменений не видят.

В Go транзакция — это объект, занимающий **одно соединение** из пула до конца.

```mermaid
sequenceDiagram
  participant G as Go
  participant C as one connection
  participant D as PostgreSQL
  G->>C: Begin
  C->>D: BEGIN
  G->>C: tx.Exec INSERT, tx.Exec UPDATE
  alt no error
    G->>C: Commit
    C->>D: COMMIT
  else error
    G->>C: Rollback
    C->>D: ROLLBACK
  end
```

## Подготовка

Нужен PostgreSQL; в примерах он слушает порт 55432. Запуск в контейнере:

```bash
docker run --name learn-godb -e POSTGRES_PASSWORD=postgres -p 127.0.0.1:55432:5432 -d postgres:17-alpine
```

## Два запроса как один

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

Разбор:

- `pgx.BeginFunc` начинает транзакцию, вызывает функцию и делает `Commit`, если она вернула `nil`, иначе `Rollback`.
- Второй заказ сначала вставил строку, а затем товара не хватило. Откат убрал и её: заказов один.
- Условие `left_count >= $2` проверяет остаток и списывает одним запросом.

## То же вручную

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

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	pool.Exec(ctx, "DROP TABLE IF EXISTS note; CREATE TABLE note (text text NOT NULL)")

	tx, err := pool.Begin(ctx)
	if err != nil {
		log.Fatal(err)
	}
	defer tx.Rollback(ctx) // does nothing after a successful Commit

	if _, err := tx.Exec(ctx, "INSERT INTO note VALUES ('first')"); err != nil {
		log.Fatal(err)
	}
	var inside, outside int
	tx.QueryRow(ctx, "SELECT count(*) FROM note").Scan(&inside)
	pool.QueryRow(ctx, "SELECT count(*) FROM note").Scan(&outside)
	fmt.Println("inside:", inside, "outside:", outside)

	_, err = tx.Exec(ctx, "INSERT INTO note VALUES (NULL)")
	fmt.Println("insert failed:", err != nil)
	_, err = tx.Exec(ctx, "SELECT 1")
	fmt.Println(err)

	err = tx.Commit(ctx)
	fmt.Println("commit:", err, errors.Is(err, pgx.ErrTxCommitRollback))
	fmt.Println("rollback after commit:", tx.Rollback(ctx))
	pool.QueryRow(ctx, "SELECT count(*) FROM note").Scan(&outside)
	fmt.Println("rows:", outside)
}
```

```text
inside: 1 outside: 0
insert failed: true
ERROR: current transaction is aborted, commands ignored until end of transaction block (SQLSTATE 25P02)
commit: commit unexpectedly resulted in rollback true
rollback after commit: tx is closed
rows: 0
```

- `defer tx.Rollback(ctx)` сразу после `Begin` закрывает все пути выхода, включая панику. После `Commit` он ничего не делает, только возвращает `ErrTxClosed`.
- Изменение видно внутри транзакции и не видно через пул: это разные соединения. Запрос через `pool` внутри транзакции — частая ошибка.
- После ошибки PostgreSQL отклоняет все команды (код 25P02) до конца транзакции.
- `Commit` такой транзакции на деле откатывает её; pgx сообщает об этом ошибкой `ErrTxCommitRollback`.

## Когда использовать

| Задача | Средство |
|---|---|
| несколько изменений вместе | транзакция |
| согласованное чтение нескольких таблиц | транзакция `RepeatableRead` только для чтения |
| одно выражение | транзакция уже есть внутри него |

Транзакцию держат **короткой**: внутри не ждут пользователя, HTTP-ответы и письма. Пока она открыта, соединение занято, а строки заблокированы.

## Попробуйте сами

<details>
<summary>Замените в `order` первый `tx.Exec` на `pool.Exec`. Что покажет вывод?</summary>


Заказов станет два: вставка прошла вне транзакции и не откатилась.


</details>

<details>
<summary>Что будет, если забыть и `Commit`, и `Rollback`?</summary>


Соединение не вернётся в пул; после нескольких таких вызовов запросы повиснут в ожидании, а блокировки останутся.


</details>

## Ошибки новичка

- ❌ `pool.Query` внутри транзакции → ✅ только `tx`.
- ❌ Нет `defer Rollback` → ✅ сразу после `Begin`.
- ❌ Игнорировать ошибку `Commit` → ✅ без успешного `Commit` данных нет.
- ❌ HTTP-запрос внутри транзакции → ✅ до или после неё.

## Итоги

- Транзакция — всё или ничего на одном соединении.
- `BeginFunc` берёт на себя завершение.
- Ошибка отменяет транзакцию целиком.
- Граница транзакции коротка и видна в коде.

**Дальше:** писать `Scan` для каждого запроса вручную утомительно. sqlc порождает этот код из SQL: [модуль 05](../05-sqlc/overview.ru.md).

## Связанные материалы

- [Пул и context](../03-pool-and-context/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)

## Источники

- [pgx: transactions](https://pkg.go.dev/github.com/jackc/pgx/v5#hdr-Transactions)
- [Executing transactions](https://go.dev/doc/database/execute-transactions)
- [PostgreSQL: BEGIN](https://www.postgresql.org/docs/17/sql-begin.html)
