---
title: "02 · pgx: продвинутая теория"
lang: ru
track: go-databases
kind: module
doc: advanced
slug: 02-pgx
part: 1
tags: [golang, pgx, postgresql, jsonb, batch]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 02 · pgx: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Именованные аргументы и ошибки

```go
package main

import (
	"context"
	"errors"
	"fmt"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgconn"
)

func main() {
	ctx := context.Background()
	conn, _ := pgx.Connect(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer conn.Close(ctx)

	var id int
	err := conn.QueryRow(ctx,
		`INSERT INTO goods (name, tags) VALUES (@name, @tags)
		 ON CONFLICT (name) DO UPDATE SET tags = excluded.tags RETURNING id`,
		pgx.NamedArgs{"name": "Assam", "tags": []string{"black", "india"}}).Scan(&id)
	fmt.Println(id, err)

	_, err = conn.Exec(ctx, "INSERT INTO goods (name) VALUES ('Sencha')")
	if pgErr, ok := errors.AsType[*pgconn.PgError](err); ok {
		fmt.Println(pgErr.Code, pgErr.ConstraintName)
	}

	tag, _ := conn.Exec(ctx, "DELETE FROM goods WHERE name = 'nothing'")
	fmt.Println(tag, tag.RowsAffected())
}
```

```text
2 <nil>
23505 goods_name_key
DELETE 0 0
```

- `@name` pgx заменяет на позиционные параметры на стороне клиента.
- `ON CONFLICT … DO UPDATE` — вставка или обновление одной командой.
- `PgError` содержит код, имя ограничения, таблицу и столбец.
- `Exec` возвращает тег команды с числом строк.

## Batch и COPY

```go
package main

import (
	"context"
	"fmt"

	"github.com/jackc/pgx/v5"
)

func main() {
	ctx := context.Background()
	conn, _ := pgx.Connect(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer conn.Close(ctx)
	conn.Exec(ctx, "DROP TABLE IF EXISTS visits; CREATE TABLE visits (page text, n int)")

	batch := &pgx.Batch{}
	batch.Queue("INSERT INTO visits VALUES ($1, $2)", "home", 1)
	batch.Queue("INSERT INTO visits VALUES ($1, $2)", "cart", 2)
	batch.Queue("SELECT sum(n) FROM visits").QueryRow(func(row pgx.Row) error {
		var sum int
		err := row.Scan(&sum)
		fmt.Println("sum in batch:", sum)
		return err
	})
	fmt.Println("batch:", conn.SendBatch(ctx, batch).Close())

	rows := [][]any{{"a", 1}, {"b", 2}, {"c", 3}}
	copied, err := conn.CopyFrom(ctx, pgx.Identifier{"visits"}, []string{"page", "n"}, pgx.CopyFromRows(rows))
	fmt.Println("copied:", copied, err)

	// a batch is atomic by default: the failed statement cancels the others
	bad := &pgx.Batch{}
	bad.Queue("INSERT INTO visits VALUES ('x', 1)")
	bad.Queue("INSERT INTO visits VALUES ('y', 1/0)")
	err = conn.SendBatch(ctx, bad).Close()
	fmt.Println(err)
	var count int
	conn.QueryRow(ctx, "SELECT count(*) FROM visits").Scan(&count)
	fmt.Println("rows:", count)
}
```

```text
sum in batch: 3
batch: <nil>
copied: 3 <nil>
ERROR: division by zero (SQLSTATE 22012)
rows: 5
```

- Batch экономит обмены с сервером.
- Без явной транзакции команды batch выполняются в неявной: ошибка отменяет все — строка `x` не появилась.
- Ошибку отдаёт `Close`.
- `CopyFrom` использует протокол `COPY` и намного быстрее построчных вставок на больших объёмах; `ON CONFLICT` он не поддерживает.

## LISTEN и NOTIFY

```go
package main

import (
	"context"
	"fmt"
	"time"

	"github.com/jackc/pgx/v5"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()
	const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"
	listener, _ := pgx.Connect(ctx, dsn)
	defer listener.Close(ctx)
	sender, _ := pgx.Connect(ctx, dsn)
	defer sender.Close(ctx)

	listener.Exec(ctx, "LISTEN orders")
	sender.Exec(ctx, "SELECT pg_notify('orders', $1)", "order 42")

	notification, err := listener.WaitForNotification(ctx)
	fmt.Println(notification.Channel, notification.Payload, err)
}
```

```text
orders order 42 <nil>
```

- Слушателю нужно отдельное постоянное соединение.
- Уведомления не сохраняются: пока никто не слушает, они теряются.
- Для надёжной доставки нужна таблица-очередь (outbox), а уведомление служит только сигналом.

## Свои типы

Перечисления, составные типы и их массивы регистрируют на соединении через `conn.LoadType` и `TypeMap().RegisterType`; в пуле это делают в `AfterConnect`. `numeric` читается в `pgtype.Numeric` или в тип сторонней библиотеки десятичных чисел.

## Связанные материалы

- [database/sql](../01-database-sql/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Базы данных в Go](../../../golang/modules/13-databases/overview.ru.md)
- [Обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)

## Источники

- [Batch](https://pkg.go.dev/github.com/jackc/pgx/v5#Batch)
- [CopyFrom](https://pkg.go.dev/github.com/jackc/pgx/v5#Conn.CopyFrom)
- [NOTIFY](https://www.postgresql.org/docs/17/sql-notify.html)
