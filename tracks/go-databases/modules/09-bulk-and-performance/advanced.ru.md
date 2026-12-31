---
title: "09 · Массовые операции и производительность: продвинутая теория"
lang: ru
track: go-databases
kind: module
doc: advanced
slug: 09-bulk-and-performance
part: 3
tags: [go, postgresql, performance, bulk-insert, query-optimization, pagination]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Массовые операции и производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Листание большого списка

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

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS journal;
		CREATE TABLE journal (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, note text NOT NULL);
		INSERT INTO journal (note) SELECT 'note ' || n FROM generate_series(1, 500000) AS n;
		ANALYZE journal`)
	if err != nil {
		log.Fatal(err)
	}
	read := func(query string, args ...any) (first int64, spent time.Duration) {
		started := time.Now()
		rows, _ := pool.Query(ctx, query, args...)
		ids, err := pgx.CollectRows(rows, pgx.RowTo[int64])
		if err != nil {
			log.Fatal(err)
		}
		return ids[0], time.Since(started)
	}
	read("SELECT id FROM journal ORDER BY id LIMIT 20") // warm up
	a, offset := read("SELECT id FROM journal ORDER BY id LIMIT 20 OFFSET $1", 450_000)
	b, keyset := read("SELECT id FROM journal WHERE id > $1 ORDER BY id LIMIT 20", 450_000)
	fmt.Println("same page:", a == b)
	fmt.Println("the key is at least 10 times faster:", offset > 10*keyset)
}
```

```text
same page: true
the key is at least 10 times faster: true
```

`OFFSET 450000` читает и выбрасывает 450 тысяч строк. Условие по ключу сразу находит место в индексе. Ещё одно преимущество: новая запись не сдвигает страницы. Цена: нельзя прыгнуть на страницу 500, а порядок должен быть однозначным. Для сортировки по дате: `WHERE (created_at, id) < ($1, $2) ORDER BY created_at DESC, id DESC`.

## Большой ответ

```go
package main

import (
	"context"
	"fmt"
	"log"
	"runtime"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Row struct {
	ID   int
	Note string
}

func held() uint64 {
	runtime.GC()
	var m runtime.MemStats
	runtime.ReadMemStats(&m)
	return m.HeapAlloc >> 20
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	const query = "SELECT n, repeat('tea ', 25) FROM generate_series(1, 300000) AS n"

	rows, _ := pool.Query(ctx, query)
	all, err := pgx.CollectRows(rows, pgx.RowToStructByPos[Row])
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println("collected:", held() > 30, "(more than 30 MB held)")
	runtime.KeepAlive(all)
	all = nil

	rows, _ = pool.Query(ctx, query)
	var row Row
	count, peak := 0, uint64(0)
	_, err = pgx.ForEachRow(rows, []any{&row.ID, &row.Note}, func() error {
		if count++; count%100_000 == 0 {
			peak = max(peak, held())
		}
		return nil // here a row goes to a file or to the network
	})
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println("streamed:", count, "rows,", peak < 5, "(less than 5 MB held)")
}
```

```text
collected: true (more than 30 MB held)
streamed: 300000 rows, true (less than 5 MB held)
```

`CollectRows` хранит всё, `ForEachRow` — одну строку. Так выгружают миллион строк в файл. Пока идёт чтение, соединение занято, а транзакция открыта: медленный получатель держит соединение пула. Для очень долгих выгрузок читайте страницами по ключу.

## Порядок работы с медленным запросом

1. Найти его: `pg_stat_statements`, трассы, журнал `log_min_duration_statement`.
2. Посмотреть план с настоящими параметрами: `EXPLAIN (ANALYZE, BUFFERS)`.
3. Сравнить оценку строк с действительностью: сильное расхождение — `ANALYZE`.
4. Проверить индекс, лишние столбцы, лишние строки.
5. Измерить снова на данных похожего размера.

## Связанные материалы

- [pgx](../02-pgx/overview.ru.md)
- [Пул и context](../03-pool-and-context/overview.ru.md)
- [Планы запросов PostgreSQL](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Производительность в Rust](../../../rust-databases/modules/09-performance/overview.ru.md)

## Источники

- [Use the index, Luke: no offset](https://use-the-index-luke.com/no-offset)
- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
