---
title: "02 · pgx: базовая теория"
lang: ru
track: go-databases
kind: module
doc: basics
slug: 02-pgx
part: 1
tags: [golang, pgx, postgresql, jsonb, batch]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 02 · pgx: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-database-sql/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В `database/sql` каждая выборка — это цикл `Next`/`Scan`, а массивы и `jsonb` требуют обходных путей. Если база — только PostgreSQL, удобнее родной интерфейс pgx. К концу модуля читатель умеет:

- выполнять запросы через `pgx.Conn`;
- собирать строки в структуры;
- работать с массивами, `jsonb` и временем;
- отличать «не найдено».

## Модель: запрос и сборщик

```mermaid
flowchart LR
  Q["conn.Query"] --> R["pgx.Rows"] --> C["pgx.CollectRows(rows, scanner)"] --> S["[]T"]
```

**Сборщик** (`CollectRows`) проходит по строкам, превращает каждую функцией-сканером и закрывает результат.

| Сканер | Что получается |
|---|---|
| `pgx.RowTo[T]` | один столбец |
| `pgx.RowToStructByName[T]` | структура по именам столбцов |
| `pgx.RowToStructByPos[T]` | структура по порядку |
| `pgx.RowToMap` | `map[string]any` |

## Подготовка

Тот же сервер PostgreSQL и тот же модуль, что в [модуле 01](../01-database-sql/basics.ru.md). Выводы получены на PostgreSQL 17 и pgx 5.14.

## Запросы и типы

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

Разбор:

- `pgx.Connect` открывает одно соединение; пул — тема модуля 03.
- `[]string` ушёл в `text[]`, `map` — в `jsonb`, и обратно так же.
- Числа внутри `map[string]any` приходят как `float64`.
- Поле сопоставляется со столбцом по имени без учёта регистра и подчёркиваний; тег `db:"created_at"` задаёт имя явно и нужен, когда оно отличается от имени поля.
- Ошибку `Query` можно не проверять, если строки сразу отдаются сборщику: он вернёт её.
- `CollectExactlyOneRow` возвращает `pgx.ErrNoRows`, если строк нет, и ошибку, если их больше одной.

## Соответствие полей и столбцов

```go
package main

import (
	"context"
	"fmt"

	"github.com/jackc/pgx/v5"
)

type Short struct {
	ID    int
	Name  string
	Extra string
}

func main() {
	ctx := context.Background()
	conn, _ := pgx.Connect(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer conn.Close(ctx)

	rows, _ := conn.Query(ctx, "SELECT id, name FROM goods ORDER BY id LIMIT 1")
	_, err := pgx.CollectRows(rows, pgx.RowToStructByName[Short])
	fmt.Println(err)

	rows, _ = conn.Query(ctx, "SELECT id, name FROM goods ORDER BY id LIMIT 1")
	lax, err := pgx.CollectRows(rows, pgx.RowToStructByNameLax[Short])
	fmt.Printf("%+v %v\n", lax, err)

	var nickname *string
	err = conn.QueryRow(ctx, "SELECT NULL::text").Scan(&nickname)
	fmt.Println(nickname, err)
}
```

```text
cannot find field Extra in returned row
[{ID:1 Name:Sencha Extra:}] <nil>
<nil> <nil>
```

- `RowToStructByName` строг: лишнее поле без столбца — ошибка. Так ловятся опечатки.
- `…Lax` оставляет такое поле нулевым.
- `NULL` читается в указатель.

## Когда использовать

**pgx подходит** для сервисов на PostgreSQL: производительность, типы, `COPY`, `LISTEN`.

**Не нужен**, если сервис должен работать с разными базами.

| | `database/sql` + pgx/stdlib | pgx напрямую |
|---|---|---|
| Интерфейс | стандартный | свой |
| Сбор в структуры | вручную | `CollectRows` |
| Массивы, `jsonb` | ограниченно | напрямую |
| batch, `COPY`, `LISTEN` | нет | есть |

## Попробуйте сами

<details>
<summary>Уберите тег `db:"created_at"`. Что будет?</summary>


Ничего не изменится: без тега регистр и подчёркивания не учитываются, поэтому `CreatedAt` совпадает с `created_at`.


</details>

<details>
<summary>Что вернёт `CollectExactlyOneRow`, если запрос дал две строки?</summary>


Ошибку `pgx.ErrTooManyRows`.


</details>

## Ошибки новичка

- ❌ Использовать один `*pgx.Conn` из нескольких горутин → ✅ пул.
- ❌ Не проверять ошибку сборщика → ✅ она единственное место, где видна ошибка запроса.
- ❌ `SELECT *` с `RowToStructByName` → ✅ перечислять столбцы: новый столбец сломает сбор.

## Итоги

- `Query` + `CollectRows` заменяют цикл чтения.
- Типы PostgreSQL отображаются на типы Go.
- Строгое сопоставление по именам защищает от ошибок.

**Дальше:** одно соединение не выдержит параллельных запросов. Нужны пул и таймауты — [модуль 03](../03-pool-and-context/overview.ru.md).

## Связанные материалы

- [database/sql](../01-database-sql/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Базы данных в Go](../../../golang/modules/13-databases/overview.ru.md)
- [Обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)

## Источники

- [pgx](https://pkg.go.dev/github.com/jackc/pgx/v5)
- [CollectRows](https://pkg.go.dev/github.com/jackc/pgx/v5#CollectRows)
- [pgtype](https://pkg.go.dev/github.com/jackc/pgx/v5/pgtype)
