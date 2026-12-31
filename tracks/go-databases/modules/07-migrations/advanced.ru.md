---
title: "07 · Миграции: продвинутая теория"
lang: ru
track: go-databases
kind: module
doc: advanced
slug: 07-migrations
part: 2
tags: [go, postgresql, migrations, zero-downtime, schema]
versions: "Go 1.27, goose 3.30, golang-migrate 4.20, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Миграции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [блокировки PostgreSQL](../../../postgresql/modules/06-transactions/basics.ru.md) · **Время:** ~1 ч

## Очередь за замком

`ALTER TABLE` добавляет столбец мгновенно, но ему нужен самый строгий замок:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"time"

	"github.com/jackc/pgx/v5/pgconn"
	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:55432/migrate_lock")
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	if _, err := pool.Exec(ctx, "CREATE TABLE teas (id int PRIMARY KEY, price int); INSERT INTO teas VALUES (1, 450)"); err != nil {
		log.Fatal(err)
	}

	report, err := pool.Begin(ctx) // a long report has read the table and is not finished
	if err != nil {
		log.Fatal(err)
	}
	report.Exec(ctx, "SELECT * FROM teas")

	migrated := make(chan error, 1)
	go func() {
		_, err := pool.Exec(ctx, "ALTER TABLE teas ADD COLUMN origin text")
		migrated <- err
	}()
	time.Sleep(100 * time.Millisecond)

	short, cancel := context.WithTimeout(ctx, 300*time.Millisecond)
	_, err = pool.Exec(short, "SELECT * FROM teas WHERE id = 1") // an ordinary customer
	cancel()
	fmt.Println("customer waited in vain:", errors.Is(err, context.DeadlineExceeded))
	report.Rollback(ctx)
	fmt.Println("migration:", <-migrated)

	report, _ = pool.Begin(ctx)
	report.Exec(ctx, "SELECT * FROM teas")
	_, err = pool.Exec(ctx, "SET lock_timeout = '200ms'; ALTER TABLE teas ADD COLUMN stock int")
	var refused *pgconn.PgError
	errors.As(err, &refused)
	fmt.Println("with lock_timeout:", refused.Code, refused.Message)
	report.Rollback(ctx)
}
```

```text
customer waited in vain: true
migration: <nil>
with lock_timeout: 55P03 canceling statement due to lock timeout
```

Долгий отчёт всего лишь читал таблицу. Миграция встала за ним, а обычный покупатель — за миграцией. Одна команда на миллисекунду остановила магазин. `lock_timeout` заставляет миграцию отступить: её повторят позже. Поставьте его в начале файла: `SET LOCAL lock_timeout = '2s';`.

## Расширить, перенести, сузить

Во время выкладки старая и новая версии работают одновременно. Переименовать `name` в `full_name` одной командой — сломать старую. Безопасный путь:

| Шаг | Схема | Программа |
|---|---|---|
| 1 | добавить `full_name`, можно `NULL` | старая |
| 2 | — | пишет в оба, читает старый |
| 3 | перенести данные порциями | та же |
| 4 | — | читает новый |
| 5 | — | пишет только в новый |
| 6 | удалить `name` | новая |

Шаг 3 и правило `NOT NULL` без долгого замка:

```go
package main

import (
	"context"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:55432/migrate_lock")
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS customers;
		CREATE TABLE customers (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL, full_name text);
		INSERT INTO customers (name) SELECT 'customer ' || n FROM generate_series(1, 25000) AS n`)
	if err != nil {
		log.Fatal(err)
	}

	last, batches := int64(0), 0
	for {
		var next *int64
		err := pool.QueryRow(ctx, `
			WITH part AS (
				SELECT id FROM customers WHERE id > $1 ORDER BY id LIMIT 5000
			), changed AS (
				UPDATE customers SET full_name = name
				FROM part WHERE customers.id = part.id AND full_name IS NULL
			)
			SELECT max(id) FROM part`, last).Scan(&next)
		if err != nil {
			log.Fatal(err)
		}
		if next == nil {
			break
		}
		last = *next
		batches++ // each batch is a short transaction of its own
	}

	_, err = pool.Exec(ctx, `ALTER TABLE customers ADD CONSTRAINT full_name_set CHECK (full_name IS NOT NULL) NOT VALID`)
	fmt.Println("rule for new rows:", err)
	_, err = pool.Exec(ctx, `ALTER TABLE customers VALIDATE CONSTRAINT full_name_set`)
	fmt.Println("old rows checked:", err)
	_, err = pool.Exec(ctx, `ALTER TABLE customers ALTER COLUMN full_name SET NOT NULL`)
	fmt.Println("not null:", err, "batches:", batches)
}
```

```text
rule for new rows: <nil>
old rows checked: <nil>
not null: <nil> batches: 5
```

- Каждая порция — короткая транзакция: строки не заперты надолго, а прерванный перенос продолжится.
- `NOT VALID` проверяет только новые строки, `VALIDATE` читает старые под слабым замком. После этого `SET NOT NULL` не просматривает таблицу заново.

Большой перенос лучше делать отдельной программой, а не миграцией: он может идти часами.

## Прерванная миграция в golang-migrate

```go
package main

import (
	"errors"
	"fmt"
	"log"
	"testing/fstest"

	"github.com/golang-migrate/migrate/v4"
	_ "github.com/golang-migrate/migrate/v4/database/pgx/v5"
	"github.com/golang-migrate/migrate/v4/source/iofs"
)

const dsn = "pgx5://postgres:postgres@127.0.0.1:55432/migrate_dirty"

func open(second string) *migrate.Migrate {
	files := fstest.MapFS{ // the same names on disk: a pair of files for every version
		"000001_create.up.sql":   {Data: []byte("CREATE TABLE teas (id int PRIMARY KEY, name text)")},
		"000001_create.down.sql": {Data: []byte("DROP TABLE teas")},
		"000002_price.up.sql":    {Data: []byte(second)},
		"000002_price.down.sql":  {Data: []byte("ALTER TABLE teas DROP COLUMN price")},
	}
	source, err := iofs.New(files, ".")
	if err != nil {
		log.Fatal(err)
	}
	m, err := migrate.NewWithSourceInstance("iofs", source, dsn)
	if err != nil {
		log.Fatal(err)
	}
	return m
}

func main() {
	broken := open("ALTER TABLE tea ADD COLUMN price int")
	fmt.Println("failed:", broken.Up() != nil)
	fmt.Println(broken.Version())
	fmt.Println(broken.Up())
	broken.Close()

	fixed := open("ALTER TABLE teas ADD COLUMN price int")
	defer fixed.Close()
	fmt.Println("force:", fixed.Force(1)) // the version we have checked by hand
	fmt.Println("up:", fixed.Up())
	fmt.Println("again:", errors.Is(fixed.Up(), migrate.ErrNoChange))
}
```

```text
failed: true
2 true <nil>
Dirty database version 2. Fix and force version.
force: <nil>
up: <nil>
again: true
```

golang-migrate отмечает версию «грязной» до запуска файла. После сбоя он отказывается работать, пока человек не проверит базу и не назовёт настоящую версию через `force`. В этом примере PostgreSQL отменил единственную команду файла, поэтому верна версия 1. Если команд несколько, оберните их в `BEGIN … COMMIT`: иначе часть может остаться.

## Индекс без остановки записи

```sql
-- +goose NO TRANSACTION
-- +goose Up
CREATE INDEX CONCURRENTLY IF NOT EXISTS teas_price ON teas (price);
```

`CONCURRENTLY` не запрещает запись, но не работает в транзакции. При сбое остаётся негодный индекс (`INVALID`): его удаляют и создают снова.

## Связанные материалы

- [Транзакции](../04-transactions/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Alembic](../../../sqlalchemy/modules/08-alembic/overview.ru.md)
- [Миграции в Rust](../../../rust-databases/modules/04-migrations/overview.ru.md)

## Источники

- [PostgreSQL: ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [goose: annotations](https://pressly.github.io/goose/documentation/annotations/)
