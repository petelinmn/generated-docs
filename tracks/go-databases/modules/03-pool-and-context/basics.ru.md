---
title: "03 · Пул и context: базовая теория"
lang: ru
track: go-databases
kind: module
doc: basics
slug: 03-pool-and-context
part: 1
tags: [golang, connection-pool, context, pgx, timeouts]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 03 · Пул и context: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-pgx/basics.ru.md), [context](../../../golang/modules/10-synchronization-and-context/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Сервис «Лавки чая» обслуживает много запросов одновременно. Открывать соединение на каждый дорого, а одно на всех использовать нельзя. К концу модуля читатель умеет:

- создавать пул `pgxpool`;
- ограничивать время запроса и ожидания;
- смотреть статистику пула.

## Модель: стойка проката

**Пул** — стойка с несколькими комплектами. Взял, поработал, вернул. Если всё разобрано, ждёшь в очереди.

```mermaid
flowchart LR
  H1["handler"] --> P["pool (MaxConns = 3)"]
  H2["handler"] --> P
  H3["handler"] --> P
  H4["handler (waits)"] -.-> P
  P --> DB["PostgreSQL: 3 backend processes"]
```

## Подготовка

Сервер и модуль из [модуля 01](../01-database-sql/basics.ru.md). `pgxpool` входит в pgx. Выводы получены на PostgreSQL 17 и pgx 5.14.

## Пул в действии

```go
package main

import (
	"context"
	"fmt"
	"log"
	"sync"
	"time"

	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

func main() {
	ctx := context.Background()
	config, err := pgxpool.ParseConfig(dsn)
	if err != nil {
		log.Fatal(err)
	}
	config.MaxConns = 3

	pool, err := pgxpool.NewWithConfig(ctx, config)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()

	var (
		wg    sync.WaitGroup
		mu    sync.Mutex
		pids  = map[uint32]int{}
		start = time.Now()
	)
	for range 9 {
		wg.Go(func() {
			var pid uint32
			err := pool.QueryRow(ctx, "SELECT pg_backend_pid() FROM pg_sleep(0.2)").Scan(&pid)
			if err != nil {
				log.Fatal(err)
			}
			mu.Lock()
			defer mu.Unlock()
			pids[pid]++
		})
	}
	wg.Wait()

	stat := pool.Stat()
	fmt.Println("connections used:", len(pids))
	fmt.Println("total:", stat.TotalConns(), "max:", stat.MaxConns())
	fmt.Println("acquires:", stat.AcquireCount(), "had to wait:", stat.EmptyAcquireCount() > 0)
	fmt.Println("about 3 rounds of 200ms:", time.Since(start) >= 600*time.Millisecond)
}
```

```text
connections used: 3
total: 3 max: 3
acquires: 9 had to wait: true
about 3 rounds of 200ms: true
```

Разбор:

- Девять запросов по 200 мс прошли через три соединения тремя волнами.
- `pg_backend_pid` показывает процесс сервера: разных значений не больше `MaxConns`.
- `EmptyAcquireCount` считает случаи, когда свободного соединения не было.
- `pool.QueryRow` берёт соединение и возвращает его после `Scan`.

## Отмена и таймауты

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"

	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx := context.Background()
	pool, _ := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres?pool_max_conns=1")
	defer pool.Close()

	short, cancel := context.WithTimeout(ctx, 200*time.Millisecond)
	defer cancel()
	start := time.Now()
	_, err := pool.Exec(short, "SELECT pg_sleep(5)")
	fmt.Println(errors.Is(err, context.DeadlineExceeded), time.Since(start) < time.Second)

	// the pool replaces the broken connection
	var one int
	fmt.Println(pool.QueryRow(ctx, "SELECT 1").Scan(&one), one)

	conn, _ := pool.Acquire(ctx) // the only connection is taken
	defer conn.Release()
	wait, cancelWait := context.WithTimeout(ctx, 200*time.Millisecond)
	defer cancelWait()
	err = pool.QueryRow(wait, "SELECT 1").Scan(&one)
	fmt.Println(errors.Is(err, context.DeadlineExceeded))
}
```

```text
true true
<nil> 1
true
```

Разбор:

- Дедлайн прервал пятисекундный запрос через 200 мс.
- Прерванное соединение закрывается, и пул открывает новое.
- Ожидание свободного соединения тоже ограничено тем же контекстом.

Без дедлайна запрос при занятом пуле ждёт сколько угодно. В HTTP-сервисе берут `r.Context()` и добавляют свой таймаут.

## Когда использовать

**Пул нужен** любому долгоживущему сервису.

**Не нужен** в коротком скрипте с одним запросом.

| Пул | Когда |
|---|---|
| `pgxpool` | код на pgx |
| `*sql.DB` | код на `database/sql` |
| PgBouncer | соединений от всех экземпляров слишком много |

## Попробуйте сами

<details>
<summary>Поставьте `MaxConns = 9` в первом примере. Что изменится?</summary>


Все запросы пойдут сразу: до девяти разных процессов и около 200 мс в сумме.


</details>

<details>
<summary>Что будет, если не вызвать `conn.Release()` после `Acquire`?</summary>


Соединение не вернётся в пул; после `MaxConns` таких утечек все запросы будут ждать.


</details>

## Ошибки новичка

- ❌ Пул на каждый HTTP-запрос → ✅ один на приложение.
- ❌ `context.Background()` в обработчике → ✅ `r.Context()` с таймаутом.
- ❌ Забытый `Release` → ✅ `defer conn.Release()`.
- ❌ Огромный пул «на всякий случай» → ✅ расчёт по возможностям сервера.

## Итоги

- Пул переиспользует соединения и ограничивает их число.
- Контекст ограничивает и ожидание, и запрос.
- `Stat` показывает, хватает ли пула.

**Дальше:** несколько запросов, которые должны выполниться вместе, объединяют в транзакцию — [модуль 04 в дорожной карте](../../overview.ru.md).

## Связанные материалы

- [database/sql](../01-database-sql/overview.ru.md)
- [pgx](../02-pgx/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Middleware](../../../go-web/modules/03-middleware/overview.ru.md)

## Источники

- [pgxpool](https://pkg.go.dev/github.com/jackc/pgx/v5/pgxpool)
- [Managing connections](https://go.dev/doc/database/manage-connections)
- [context](https://pkg.go.dev/context)
