---
title: "04 · Транзакции: экспертная теория"
lang: ru
track: go-databases
kind: module
doc: expert
slug: 04-transactions
part: 1
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Транзакции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Savepoint

`Begin` у транзакции pgx создаёт savepoint — вложенный откат.

```go
package main

import (
	"context"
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
	pool.Exec(ctx, "DROP TABLE IF EXISTS item; CREATE TABLE item (name text PRIMARY KEY)")

	err = pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		for _, name := range []string{"sencha", "assam", "sencha", "puer"} {
			// Begin on a transaction creates a savepoint
			err := pgx.BeginFunc(ctx, tx, func(sp pgx.Tx) error {
				_, err := sp.Exec(ctx, "INSERT INTO item VALUES ($1)", name)
				return err
			})
			if err != nil {
				fmt.Println("skipped", name)
			}
		}
		return nil
	})
	rows, _ := pool.Query(ctx, "SELECT name FROM item ORDER BY name")
	names, _ := pgx.CollectRows(rows, pgx.RowTo[string])
	fmt.Println(names, err)
}
```

```text
skipped sencha
[assam puer sencha] <nil>
```

Ошибка дубликата отменила только свою вставку.

## `database/sql`

```go
package main

import (
	"context"
	"database/sql"
	"fmt"
	"log"

	_ "github.com/jackc/pgx/v5/stdlib"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

// DBTX is satisfied by both *sql.DB and *sql.Tx.
type DBTX interface {
	ExecContext(context.Context, string, ...any) (sql.Result, error)
}

func addNote(ctx context.Context, db DBTX, text string) error {
	_, err := db.ExecContext(ctx, "INSERT INTO memo VALUES ($1)", text)
	return err
}

func main() {
	ctx := context.Background()
	db, err := sql.Open("pgx", dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	db.ExecContext(ctx, "DROP TABLE IF EXISTS memo; CREATE TABLE memo (text text)")

	tx, err := db.BeginTx(ctx, &sql.TxOptions{Isolation: sql.LevelSerializable})
	if err != nil {
		log.Fatal(err)
	}
	if err := addNote(ctx, tx, "in transaction"); err != nil {
		log.Fatal(err)
	}
	if err := tx.Rollback(); err != nil {
		log.Fatal(err)
	}
	if err := addNote(ctx, db, "without transaction"); err != nil {
		log.Fatal(err)
	}

	var text string
	db.QueryRowContext(ctx, "SELECT text FROM memo").Scan(&text)
	fmt.Println(text)
	fmt.Println(tx.Commit())
}
```

```text
without transaction
sql: transaction has already been committed or rolled back
```

- Интерфейс с общими методами `*sql.DB` и `*sql.Tx` позволяет писать функции, работающие и внутри транзакции, и без неё.
- Контекст, переданный в `BeginTx`, при отмене откатывает транзакцию.
- Операции с завершённой транзакцией дают `sql.ErrTxDone`.

## Подвохи

- Ошибка `Commit` при обрыве связи не говорит, применились ли изменения: нужен ключ идемпотентности с уникальным ограничением.
- Взаимная блокировка возникает, когда транзакции берут строки в разном порядке; обновляйте в одном порядке (например, по ключу).
- `pgx.Tx` не безопасен для одновременного использования из горутин.
- Незакрытые `Rows` внутри транзакции дают ошибку `conn busy` на следующем запросе.
- Долгая открытая транзакция мешает очистке (vacuum); поможет `idle_in_transaction_session_timeout`.

## Вопросы с собеседований

<details>
<summary>Что гарантирует транзакция?</summary>


ACID: атомарность, согласованность, изоляцию, долговечность.


</details>

<details>
<summary>Зачем `defer Rollback`?</summary>


Откат на любом пути выхода.


</details>

<details>
<summary>Уровень изоляции PostgreSQL по умолчанию?</summary>


Read committed.


</details>

<details>
<summary>Что такое потерянное обновление?</summary>


Одна запись перетирает другую, вычисленную по тому же чтению.


</details>

<details>
<summary>Как его предотвратить?</summary>


Изменение выражением, `FOR UPDATE`, повышенная изоляция.


</details>

<details>
<summary>Что значит код 40001?</summary>


Конфликт сериализации, транзакцию повторяют.


</details>

<details>
<summary>Что такое savepoint?</summary>


Точка частичного отката.


</details>

<details>
<summary>Почему не вызывать внешние API внутри транзакции?</summary>


Долгие блокировки и повторный вызов при повторе.


</details>

<details>
<summary>Что делать при неясном исходе `Commit`?</summary>


Проверить по ключу идемпотентности.


</details>

<details>
<summary>Как избежать взаимных блокировок?</summary>


Единый порядок обращения к строкам.


</details>

## Чек-лист code review

- Внутри транзакции нет обращений к пулу.
- Есть `defer Rollback` или `BeginFunc`.
- Ошибка `Commit` обрабатывается.
- Повтор повторяет всю функцию без внешних эффектов.
- Транзакция не ждёт сети и пользователя.

## Связанные материалы

- [Пул и context](../03-pool-and-context/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)

## Источники

- [pgx.Tx](https://pkg.go.dev/github.com/jackc/pgx/v5#Tx)
- [database/sql: Tx](https://pkg.go.dev/database/sql#Tx)
- [idle_in_transaction_session_timeout](https://www.postgresql.org/docs/17/runtime-config-client.html)
