---
title: "09 · Массовые операции и производительность: базовая теория"
lang: ru
track: go-databases
kind: module
doc: basics
slug: 09-bulk-and-performance
part: 3
tags: [go, postgresql, performance, bulk-insert, query-optimization, pagination]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Массовые операции и производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-pgx/basics.ru.md), [модуль 03](../03-pool-and-context/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Ночная загрузка продаж идёт час. Страница заказов открывается три секунды, хотя каждый запрос занимает миллисекунду. Обе беды — от числа запросов. К концу модуля читатель умеет:

- выбирать способ вставки;
- находить и убирать N+1;
- читать план запроса.

## Модель: доставка воды

Представьте склад на другом конце города. Можно привезти сто бутылок за сто поездок, а можно за одну. Бутылки те же, но почти всё время уходит на дорогу — это **задержка сети** (round trip). Ещё на каждый отдельный `INSERT` склад запирает дверь и расписывается в журнале — это `COMMIT`. Массовые способы экономят и дорогу, и подписи.

```mermaid
flowchart LR
  A[INSERT x 10000] -->|10000 trips, 10000 commits| D[(database)]
  B[batch] -->|a few trips| D
  C[COPY] -->|one stream| D
```

## Подготовка

PostgreSQL на порту 55432, как в [модуле 01](../01-database-sql/basics.ru.md), и `go get github.com/jackc/pgx/v5`.

## Пять способов вставить

```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Sale struct {
	Tea   string
	Packs int
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	if _, err := pool.Exec(ctx, "DROP TABLE IF EXISTS sales; CREATE TABLE sales (tea text NOT NULL, packs int NOT NULL)"); err != nil {
		log.Fatal(err)
	}
	sales := make([]Sale, 10_000)
	for i := range sales {
		sales[i] = Sale{[]string{"Sencha", "Assam", "Oolong"}[i%3], i%5 + 1}
	}

	ways := []struct {
		name string
		run  func() error
	}{
		{"one by one", func() error {
			for _, s := range sales {
				if _, err := pool.Exec(ctx, "INSERT INTO sales VALUES ($1, $2)", s.Tea, s.Packs); err != nil {
					return err
				}
			}
			return nil
		}},
		{"one transaction", func() error {
			return pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
				for _, s := range sales {
					if _, err := tx.Exec(ctx, "INSERT INTO sales VALUES ($1, $2)", s.Tea, s.Packs); err != nil {
						return err
					}
				}
				return nil
			})
		}},
		{"batch", func() error {
			batch := &pgx.Batch{}
			for _, s := range sales {
				batch.Queue("INSERT INTO sales VALUES ($1, $2)", s.Tea, s.Packs)
			}
			return pool.SendBatch(ctx, batch).Close()
		}},
		{"unnest", func() error {
			teas, packs := make([]string, len(sales)), make([]int, len(sales))
			for i, s := range sales {
				teas[i], packs[i] = s.Tea, s.Packs
			}
			_, err := pool.Exec(ctx, "INSERT INTO sales SELECT * FROM unnest($1::text[], $2::int[])", teas, packs)
			return err
		}},
		{"copy", func() error {
			_, err := pool.CopyFrom(ctx, pgx.Identifier{"sales"}, []string{"tea", "packs"},
				pgx.CopyFromSlice(len(sales), func(i int) ([]any, error) {
					return []any{sales[i].Tea, sales[i].Packs}, nil
				}))
			return err
		}},
	}
	for _, way := range ways {
		started := time.Now()
		if err := way.run(); err != nil {
			log.Fatal(way.name, err)
		}
		fmt.Printf("%-16s %5d ms\n", way.name, time.Since(started).Milliseconds())
	}
	var count int
	pool.QueryRow(ctx, "SELECT count(*) FROM sales").Scan(&count)
	fmt.Println("rows:", count)
}
```

```text
one by one        9647 ms
one transaction   3414 ms
batch              176 ms
unnest              31 ms
copy                21 ms
rows: 50000
```

Разбор:

- **По одной** — запрос и `COMMIT` на каждую строку.
- **Одна транзакция** убирает `COMMIT`, остаётся дорога.
- **Batch** отправляет все запросы подряд, не дожидаясь ответов. Запросы могут быть разными.
- **unnest** передаёт два массива и раскладывает их в строки: один запрос с двумя параметрами. К нему можно добавить `ON CONFLICT` и `RETURNING`.
- **CopyFrom** использует протокол `COPY`: поток строк без разбора SQL. Одна плохая строка отменяет всё.

Программа и база стоят на одной машине. По сети с задержкой 1 мс десять тысяч отдельных запросов заняли бы ещё не меньше десяти секунд, а `COPY` почти не изменился бы.

## Запрос в цикле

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

// Counter is a tracer: it sees every query of the pool.
type Counter struct{ queries int }

func (c *Counter) TraceQueryStart(ctx context.Context, _ *pgx.Conn, _ pgx.TraceQueryStartData) context.Context {
	c.queries++
	return ctx
}

func (c *Counter) TraceQueryEnd(context.Context, *pgx.Conn, pgx.TraceQueryEndData) {}

type Line struct {
	OrderID int
	Tea     string
}

func main() {
	ctx := context.Background()
	config, err := pgxpool.ParseConfig(dsn)
	if err != nil {
		log.Fatal(err)
	}
	counter := &Counter{}
	config.ConnConfig.Tracer = counter
	pool, err := pgxpool.NewWithConfig(ctx, config)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS lines, orders;
		CREATE TABLE orders (id int PRIMARY KEY);
		CREATE TABLE lines (order_id int NOT NULL REFERENCES orders, tea text NOT NULL);
		INSERT INTO orders SELECT generate_series(1, 100);
		INSERT INTO lines SELECT 1 + n % 100, 'tea ' || n FROM generate_series(1, 300) AS n`)
	if err != nil {
		log.Fatal(err)
	}
	ids, err := queryIDs(ctx, pool)
	if err != nil {
		log.Fatal(err)
	}

	counter.queries = 0
	slow := map[int][]string{}
	for _, id := range ids { // a query for every order
		rows, _ := pool.Query(ctx, "SELECT tea FROM lines WHERE order_id = $1", id)
		teas, err := pgx.CollectRows(rows, pgx.RowTo[string])
		if err != nil {
			log.Fatal(err)
		}
		slow[id] = teas
	}
	fmt.Println("in a loop:", counter.queries, "queries,", len(slow), "orders")

	counter.queries = 0
	fast := map[int][]string{}
	rows, _ := pool.Query(ctx, "SELECT order_id, tea FROM lines WHERE order_id = ANY($1)", ids)
	lines, err := pgx.CollectRows(rows, pgx.RowToStructByPos[Line])
	if err != nil {
		log.Fatal(err)
	}
	for _, line := range lines {
		fast[line.OrderID] = append(fast[line.OrderID], line.Tea)
	}
	fmt.Println("with ANY:", counter.queries, "query,", len(fast), "orders")
}

func queryIDs(ctx context.Context, pool *pgxpool.Pool) ([]int, error) {
	rows, _ := pool.Query(ctx, "SELECT id FROM orders ORDER BY id LIMIT 100")
	return pgx.CollectRows(rows, pgx.RowTo[int])
}
```

```text
in a loop: 100 queries, 100 orders
with ANY: 1 query, 100 orders
```

Разбор:

- Сто заказов — сто запросов. Вместе с запросом списка получается 101: отсюда название **N+1**.
- `= ANY($1)` принимает срез Go как массив и забирает все строки разом. По заказам их раскладывает `map`.
- Счётчик сделан через `Tracer`: пул вызывает его на каждый запрос. Так N+1 находят в тестах.

Условие `IN ($1, $2, …)` с переменным числом параметров не нужно: `ANY` проще, а предел в 65 535 параметров не мешает.

## План запроса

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

func explain(ctx context.Context, pool *pgxpool.Pool, query string, args ...any) {
	rows, _ := pool.Query(ctx, "EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, BUFFERS OFF, SUMMARY OFF) "+query, args...)
	lines, err := pgx.CollectRows(rows, pgx.RowTo[string])
	if err != nil {
		log.Fatal(err)
	}
	for _, line := range lines {
		fmt.Println(line)
	}
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS visits;
		CREATE TABLE visits (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, customer int NOT NULL, page text NOT NULL);
		INSERT INTO visits (customer, page) SELECT n % 5000, 'page' FROM generate_series(1, 200000) AS n;
		SET max_parallel_workers_per_gather = 0;
		ANALYZE visits`)
	if err != nil {
		log.Fatal(err)
	}
	query := "SELECT id FROM visits WHERE customer = $1 ORDER BY id DESC LIMIT 3"
	explain(ctx, pool, "SELECT count(*) FROM visits WHERE customer = $1", 42)
	if _, err := pool.Exec(ctx, "CREATE INDEX visits_customer ON visits (customer, id)"); err != nil {
		log.Fatal(err)
	}
	fmt.Println()
	explain(ctx, pool, query, 42)
}
```

```text
Aggregate (actual rows=1 loops=1)
  ->  Seq Scan on visits (actual rows=40 loops=1)
        Filter: (customer = 42)
        Rows Removed by Filter: 199960

Limit (actual rows=3 loops=1)
  ->  Index Only Scan Backward using visits_customer on visits (actual rows=3 loops=1)
        Index Cond: (customer = 42)
        Heap Fetches: 3
```

Разбор:

- `Seq Scan` прочитал всю таблицу — двести тысяч строк ради сорока.
- С индексом `(customer, id)` база прочла ровно три строки: они уже лежат по порядку, сортировка не нужна.
- `Index Only Scan` означает, что хватило самого индекса.

`EXPLAIN` показывает план, `ANALYZE` ещё и выполняет запрос: с `DELETE` это удалит строки. Подробно — в [модуле о планах](../../../postgresql/modules/09-performance-explain/basics.ru.md).

## Когда использовать

| Критерий | `Batch` | `unnest` | `CopyFrom` | Временная таблица |
|---|---|---|---|---|
| скорость | высокая | очень высокая | наибольшая | наибольшая |
| `ON CONFLICT` | да | да | нет | да, вторым шагом |
| `RETURNING` | да | да | нет | да |
| разные запросы | да | нет | нет | нет |

## Попробуйте сами

<details>
<summary>Добавьте в середину данных `CopyFrom` строку с пустым (`nil`) чаем.</summary>


Придёт ошибка `23502`, и ни одна строка не сохранится: `COPY` — одна команда.


</details>

<details>
<summary>Создайте индекс `(id, customer)` вместо `(customer, id)`.</summary>


Он не поможет найти покупателя: база пойдёт по номерам и будет проверять каждую строку. Порядок столбцов важен.


</details>

## Ошибки новичка

- ❌ `INSERT` в цикле для тысяч строк → ✅ `unnest` или `CopyFrom`.
- ❌ Запрос внутри `for rows.Next()` → ✅ собрать номера и `ANY`.
- ❌ Склеить `VALUES` из строк → ✅ параметры-массивы.
- ❌ Индекс на каждый столбец → ✅ под настоящие запросы: каждый замедляет запись.

## Итоги

- Считайте запросы, а не только миллисекунды.
- `COPY` для объёма, `unnest` для гибкости.
- План объясняет, почему медленно.

**Дальше:** быстрые запросы ещё нужно разложить так, чтобы правила лавки не утонули в SQL, — [модуль 10](../10-design/overview.ru.md).

## Связанные материалы

- [pgx](../02-pgx/overview.ru.md)
- [Пул и context](../03-pool-and-context/overview.ru.md)
- [Планы запросов PostgreSQL](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Производительность в Rust](../../../rust-databases/modules/09-performance/overview.ru.md)

## Источники

- [pgx: CopyFrom](https://pkg.go.dev/github.com/jackc/pgx/v5#Conn.CopyFrom)
- [PostgreSQL: populating a database](https://www.postgresql.org/docs/17/populate.html)
