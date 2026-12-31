---
title: "Упражнения: 09 · Массовые операции и производительность"
lang: ru
track: go-databases
kind: module
doc: exercises
slug: 09-bulk-and-performance
part: 3
tags: [go, postgresql, performance, bulk-insert, query-optimization, pagination]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 09 · Массовые операции и производительность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Обновить прайс-лист

**Задача:** поставщик присылает прайс. Новые чаи добавить, изменившиеся цены обновить, одинаковые не трогать, вернуть оба числа.

<details>
<summary>Подсказка</summary>


`COPY` во временную таблицу, затем `INSERT … ON CONFLICT … WHERE`. У новой строки `xmax = 0`.


</details>

<details>
<summary>Решение</summary>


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

type Price struct {
	Tea   string
	Cents int
}

func load(ctx context.Context, pool *pgxpool.Pool, prices []Price) (inserted, updated int, err error) {
	err = pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		if _, err := tx.Exec(ctx, "CREATE TEMP TABLE incoming (LIKE prices) ON COMMIT DROP"); err != nil {
			return err
		}
		_, err := tx.CopyFrom(ctx, pgx.Identifier{"incoming"}, []string{"tea", "cents"},
			pgx.CopyFromSlice(len(prices), func(i int) ([]any, error) {
				return []any{prices[i].Tea, prices[i].Cents}, nil
			}))
		if err != nil {
			return err
		}
		return tx.QueryRow(ctx, `
			WITH merged AS (
				INSERT INTO prices SELECT * FROM incoming
				ON CONFLICT (tea) DO UPDATE SET cents = excluded.cents
				WHERE prices.cents <> excluded.cents
				RETURNING xmax = 0 AS fresh
			)
			SELECT count(*) FILTER (WHERE fresh), count(*) FILTER (WHERE NOT fresh) FROM merged`).
			Scan(&inserted, &updated)
	})
	return inserted, updated, err
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `DROP TABLE IF EXISTS prices; CREATE TABLE prices (tea text PRIMARY KEY, cents int NOT NULL);
		INSERT INTO prices VALUES ('Sencha', 450), ('Assam', 300)`)
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println(load(ctx, pool, []Price{{"Sencha", 480}, {"Assam", 300}, {"Oolong", 720}}))
}
```

```text
1 1 <nil>
```

`ON COMMIT DROP` удаляет временную таблицу вместе с транзакцией. Приём с `xmax` — особенность реализации PostgreSQL, а не обещание документации.


</details>

## 2. Тест против N+1

**Задача:** сделайте так, чтобы тест падал, если страница заказов делает больше трёх запросов.

<details>
<summary>Решение</summary>


Взять `Counter` из [базовой теории](basics.ru.md) как `Tracer` пула в тесте, создать 1 заказ и измерить число запросов, затем 10 заказов и измерить снова. Числа должны совпасть. Такое сравнение надёжнее постоянного предела: оно ловит именно рост.


</details>

## 3. Выгрузка без долгого соединения

**Задача:** выгрузите 10 миллионов строк так, чтобы не держать транзакцию час.

<details>
<summary>Решение</summary>


Читать страницами по ключу: `WHERE id > $1 ORDER BY id LIMIT 10000`, каждая страница — отдельный запрос, последний номер — следующая граница. Снимок при этом не единый: строки, изменённые по ходу, попадут в новом виде. Если нужен точный срез, выгружать с реплики одной транзакцией `REPEATABLE READ`.


</details>
