---
title: "09 · Массовые операции и производительность"
lang: ru
track: go-databases
kind: module
doc: overview
slug: 09-bulk-and-performance
part: 3
levels: [1, 2, 3, 4]
tags: [go, postgresql, performance, bulk-insert, query-optimization, pagination]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Массовые операции и производительность

🌐 **Русский** · [English](overview.en.md)

> База обычно быстра. Медленным бывает разговор с ней: десять тысяч коротких вопросов вместо одного.

## Коротко

Модуль загружает тысячи продаж пятью способами, находит лишние запросы, читает план из Go и листает большой журнал.

## Ключевые идеи

- Каждый запрос платит за дорогу туда и обратно.
- `COPY` — самая быстрая вставка, `unnest` — самая гибкая.
- Цикл с запросом внутри — это N+1.
- План показывает, что база сделала на самом деле.
- Большой ответ читают строка за строкой.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Способ |
|---|---|
| одна-две строки | обычный `INSERT` |
| десятки разных запросов | `Batch` |
| тысячи строк с `ON CONFLICT` | `unnest` |
| сотни тысяч строк | `CopyFrom` |
| перенос целых баз | `pg_dump`, `COPY` из файла |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пять способов вставки, N+1, план |
| [2. Продвинутая теория](advanced.ru.md) | листание, большие ответы, поиск медленного |
| [3. Экспертная теория](expert.ru.md) | режимы pgx, общий план, загрузка, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-databases 09-bulk-and-performance level 5` |
| 6. Тесты | пока не создан — `/learn go-databases 09-bulk-and-performance level 6` |

## Связанные материалы

- [pgx](../02-pgx/overview.ru.md)
- [Пул и context](../03-pool-and-context/overview.ru.md)
- [Планы запросов PostgreSQL](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Производительность в Rust](../../../rust-databases/modules/09-performance/overview.ru.md)
