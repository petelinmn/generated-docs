---
title: "02 · pgx"
lang: ru
track: go-databases
kind: module
doc: overview
slug: 02-pgx
part: 1
levels: [1, 2, 3, 4]
tags: [golang, pgx, postgresql, jsonb, batch]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 02 · pgx

🌐 **Русский** · [English](overview.en.md)

> pgx — драйвер и набор инструментов для PostgreSQL. Его родной интерфейс даёт то, чего нет в `database/sql`: сбор строк в структуры, типы PostgreSQL, batch, `COPY` и уведомления.

## Коротко

Модуль разбирает подключение, запросы, `CollectRows`, массивы и `jsonb`, именованные аргументы, ошибки, пакетную отправку и подвох с кэшем запросов.

## Ключевые идеи

- `pgx.CollectRows` читает, сканирует и закрывает строки за один вызов.
- Срезы и `map` соответствуют массивам и `jsonb`.
- Ошибка `Query` проявляется и при сборе строк.
- Batch отправляет несколько команд за один обмен.
- pgx кэширует подготовленные запросы.

## Минимальный пример

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"time"

	"github.com/jackc/pgx/v5"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Product struct {
	ID        int
	Name      string
	Tags      []string
	Attrs     map[string]any
	CreatedAt time.Time `db:"created_at"`
}

func main() {
	ctx := context.Background()
	conn, err := pgx.Connect(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer conn.Close(ctx)

	_, err = conn.Exec(ctx, `DROP TABLE IF EXISTS goods;
		CREATE TABLE goods (
			id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
			name text NOT NULL UNIQUE,
			tags text[] NOT NULL DEFAULT '{}',
			attrs jsonb NOT NULL DEFAULT '{}',
			created_at timestamptz NOT NULL DEFAULT '2026-12-30 09:00+00')`)
	if err != nil {
		log.Fatal(err)
	}
	_, err = conn.Exec(ctx, "INSERT INTO goods (name, tags, attrs) VALUES ($1, $2, $3), ($4, $5, $6)",
		"Sencha", []string{"green", "japan"}, map[string]any{"grams": 100},
		"Assam", []string{"black"}, map[string]any{"grams": 250})
	if err != nil {
		log.Fatal(err)
	}

	rows, _ := conn.Query(ctx, "SELECT id, name, tags, attrs, created_at FROM goods ORDER BY id")
	products, err := pgx.CollectRows(rows, pgx.RowToStructByName[Product])
	if err != nil {
		log.Fatal(err)
	}
	for _, p := range products {
		fmt.Println(p.ID, p.Name, p.Tags, p.Attrs, p.CreatedAt.UTC().Format(time.DateTime))
	}

	rows, _ = conn.Query(ctx, "SELECT name FROM goods WHERE $1 = ANY(tags)", "black")
	names, err := pgx.CollectRows(rows, pgx.RowTo[string])
	fmt.Println(names, err)

	rows, _ = conn.Query(ctx, "SELECT name FROM goods WHERE id = $1", 99)
	_, err = pgx.CollectExactlyOneRow(rows, pgx.RowTo[string])
	fmt.Println(errors.Is(err, pgx.ErrNoRows), err)
}
```

```text
1 Sencha [green japan] map[grams:100] 2026-12-30 09:00:00
2 Assam [black] map[grams:250] 2026-12-30 09:00:00
[Assam] <nil>
true no rows in result set
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Сервис на PostgreSQL | pgx |
| Несколько СУБД или библиотека, ждущая `*sql.DB` | [database/sql](../01-database-sql/overview.ru.md) |
| Типизированный код из SQL | sqlc поверх pgx ([модуль 05](../05-sqlc/overview.ru.md)) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | нативный интерфейс, `CollectRows`, типы PostgreSQL |
| [2. Продвинутая теория](advanced.ru.md) | именованные аргументы, batch, `COPY`, `LISTEN/NOTIFY`, ошибки |
| [3. Экспертная теория](expert.ru.md) | режимы выполнения, кэш запросов, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-databases 02-pgx level 5` |
| 6. Тесты | пока не создан — `/learn go-databases 02-pgx level 6` |

## Связанные материалы

- [database/sql](../01-database-sql/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Базы данных в Go](../../../golang/modules/13-databases/overview.ru.md)
- [Обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)
- [01 · sqlx: запросы и пул (Rust databases)](../../../rust-databases/modules/01-sqlx-basics/overview.ru.md)
- [09 · Массовые операции и производительность (Go databases)](../09-bulk-and-performance/overview.ru.md)
- [08 · Тестирование (Go databases)](../08-testing/overview.ru.md)
