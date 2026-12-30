---
title: "03 · Пул и context: продвинутая теория"
lang: ru
track: go-databases
kind: module
doc: advanced
slug: 03-pool-and-context
part: 1
tags: [golang, connection-pool, context, pgx, timeouts]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 03 · Пул и context: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Значения по умолчанию

```go
package main

import (
	"database/sql"
	"fmt"
	"runtime"

	"github.com/jackc/pgx/v5/pgxpool"
	_ "github.com/jackc/pgx/v5/stdlib"
)

func main() {
	const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"
	c, _ := pgxpool.ParseConfig(dsn)
	fmt.Println("MaxConns == max(4, NumCPU):", c.MaxConns == int32(max(4, runtime.NumCPU())))
	fmt.Println("MinConns:", c.MinConns, "MinIdleConns:", c.MinIdleConns)
	fmt.Println("MaxConnLifetime:", c.MaxConnLifetime, "jitter:", c.MaxConnLifetimeJitter)
	fmt.Println("MaxConnIdleTime:", c.MaxConnIdleTime, "HealthCheckPeriod:", c.HealthCheckPeriod)

	db, _ := sql.Open("pgx", dsn)
	defer db.Close()
	fmt.Println("database/sql MaxOpenConnections:", db.Stats().MaxOpenConnections)
}
```

```text
MaxConns == max(4, NumCPU): true
MinConns: 0 MinIdleConns: 0
MaxConnLifetime: 1h0m0s jitter: 0s
MaxConnIdleTime: 30m0s HealthCheckPeriod: 1m0s
database/sql MaxOpenConnections: 0
```

- `pgxpool`: `MaxConns` — большее из 4 и числа процессоров.
- `database/sql`: соединения не ограничены (0).
- Те же настройки задают в строке подключения: `pool_max_conns`, `pool_min_conns`, `pool_max_conn_lifetime`.

## Размер пула

Больше — не значит быстрее: сервер выполняет одновременно столько работы, сколько позволяют процессоры и диски.

| Что учесть | Пример |
|---|---|
| `max_connections` сервера | по умолчанию 100 |
| резерв для администрирования и миграций | 10 |
| экземпляры сервиса | 6 |
| пул на экземпляр | (100 − 10) / 6 = 15 |

При обновлении сервиса старые и новые экземпляры работают одновременно: это учитывают в расчёте. Начинают с малого и смотрят на `EmptyAcquireCount` и время ожидания.

## Таймауты на стороне сервера

```go
package main

import (
	"context"
	"errors"
	"fmt"

	"github.com/jackc/pgx/v5/pgconn"
	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx := context.Background()
	config, _ := pgxpool.ParseConfig("postgres://postgres:postgres@127.0.0.1:55432/postgres")
	config.ConnConfig.RuntimeParams["application_name"] = "tea-shop"
	config.ConnConfig.RuntimeParams["statement_timeout"] = "200ms"
	pool, _ := pgxpool.NewWithConfig(ctx, config)
	defer pool.Close()

	var name, limit string
	pool.QueryRow(ctx, "SELECT current_setting('application_name'), current_setting('statement_timeout')").Scan(&name, &limit)
	fmt.Println(name, limit)

	_, err := pool.Exec(ctx, "SELECT pg_sleep(5)")
	if pgErr, ok := errors.AsType[*pgconn.PgError](err); ok {
		fmt.Println(pgErr.Code, pgErr.Message)
	}
}
```

```text
tea-shop 200ms
57014 canceling statement due to statement timeout
```

| Параметр | Что обрывает |
|---|---|
| `statement_timeout` | долгий запрос |
| `lock_timeout` | ожидание блокировки |
| `idle_in_transaction_session_timeout` | забытую транзакцию |

Они защищают и тогда, когда клиент не отменил запрос. `application_name` виден в `pg_stat_activity`.

## Состояние соединения

```go
package main

import (
	"context"
	"fmt"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx := context.Background()
	config, _ := pgxpool.ParseConfig("postgres://postgres:postgres@127.0.0.1:55432/postgres")
	config.MaxConns = 1
	config.AfterConnect = func(_ context.Context, _ *pgx.Conn) error {
		fmt.Println("new connection")
		return nil
	}
	pool, _ := pgxpool.NewWithConfig(ctx, config)
	defer pool.Close()

	var value string
	pool.Exec(ctx, "SET search_path = secret")
	pool.QueryRow(ctx, "SHOW search_path").Scan(&value)
	fmt.Println("next user sees:", value)

	// SET LOCAL lives only until the end of the transaction
	pool.Exec(ctx, "RESET search_path")
	pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		_, err := tx.Exec(ctx, "SET LOCAL search_path = secret")
		return err
	})
	pool.QueryRow(ctx, "SHOW search_path").Scan(&value)
	fmt.Println("after transaction:", value)
}
```

```text
new connection
next user sees: secret
after transaction: "$user", public
```

- Соединение одно и то же, поэтому `SET` увидел следующий пользователь.
- `SET LOCAL` внутри транзакции безопасен.
- То же относится к временным таблицам, advisory-блокировкам уровня сессии и `LISTEN`.

## Связанные материалы

- [database/sql](../01-database-sql/overview.ru.md)
- [pgx](../02-pgx/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Middleware](../../../go-web/modules/03-middleware/overview.ru.md)

## Источники

- [Client connection defaults](https://www.postgresql.org/docs/17/runtime-config-client.html)
- [Connections and authentication](https://www.postgresql.org/docs/17/runtime-config-connection.html)
- [SET](https://www.postgresql.org/docs/17/sql-set.html)
