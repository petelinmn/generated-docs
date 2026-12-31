---
title: "05 · sqlc: базовая теория"
lang: ru
track: go-databases
kind: module
doc: basics
slug: 05-sqlc
part: 2
tags: [golang, sqlc, code-generation, sql, pgx]
versions: "Go 1.27, sqlc 1.32, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · sqlc: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-pgx/basics.ru.md), [модуль 04](../04-transactions/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

С pgx на каждый запрос «Лавки чая» пишут структуру, список аргументов и `Scan`. Добавили столбец — забыли поправить `Scan`, и ошибка всплывает при выполнении. **sqlc** делает этот код сам из SQL и проверяет запросы по схеме заранее. К концу модуля читатель умеет:

- описать схему и запросы;
- сгенерировать код и вызвать его;
- использовать его в транзакции.

## Модель: переводчик на этапе сборки

**Генерация кода** (code generation) — программа пишет исходный код до компиляции.

```mermaid
flowchart LR
  S[schema.sql] --> C[sqlc generate]
  Q[query.sql] --> C
  C --> G["db/*.go"]
  G --> A[your program]
```

В отличие от ORM, во время работы ничего не строится: в программе лежат обычные вызовы pgx.

## Подготовка

Установить sqlc и завести модуль:

```bash
go install github.com/sqlc-dev/sqlc/cmd/sqlc@v1.32.0
go mod init demo
go get github.com/jackc/pgx/v5
```

PostgreSQL — тот же, что в [модуле 01](../01-database-sql/basics.ru.md), на порту 55432.

Три файла в корне модуля. `sqlc.yaml`:

```yaml
version: "2"
sql:
  - engine: "postgresql"
    schema: "schema.sql"
    queries: "query.sql"
    gen:
      go:
        package: "db"
        out: "db"
        sql_package: "pgx/v5"
        emit_interface: true
```

`schema.sql`:

```sql
CREATE TABLE products (
    id          bigserial PRIMARY KEY,
    name        text NOT NULL UNIQUE,
    price       int  NOT NULL,
    stock       int  NOT NULL DEFAULT 0,
    description text
);
```

`query.sql`:

```sql
-- name: CreateProduct :one
INSERT INTO products (name, price, stock)
VALUES ($1, $2, $3)
RETURNING *;

-- name: GetProduct :one
SELECT * FROM products WHERE id = $1;

-- name: ListProducts :many
SELECT name, price FROM products
WHERE price <= sqlc.arg(max_price)
  AND (sqlc.narg(search)::text IS NULL OR name ILIKE '%' || sqlc.narg(search) || '%')
ORDER BY name;

-- name: TakeStock :execrows
UPDATE products SET stock = stock - sqlc.arg(quantity)
WHERE id = sqlc.arg(id) AND stock >= sqlc.arg(quantity);
```

## Генерация

```bash
sqlc generate
ls db
grep "^func" db/query.sql.go
```

```text
db.go
models.go
querier.go
query.sql.go
func (q *Queries) CreateProduct(ctx context.Context, arg CreateProductParams) (Product, error) {
func (q *Queries) GetProduct(ctx context.Context, id int64) (Product, error) {
func (q *Queries) ListProducts(ctx context.Context, arg ListProductsParams) ([]ListProductsRow, error) {
func (q *Queries) TakeStock(ctx context.Context, arg TakeStockParams) (int64, error) {
```

- `:one` — метод возвращает одну строку, `:many` — срез, `:execrows` — число изменённых строк; есть ещё `:exec`.
- `emit_interface` добавил интерфейс `Querier` в `querier.go`: его удобно подменять в тестах.

Модель таблицы:

```bash
sed -n '/^import/,$p' db/models.go
```

```text
import (
	"github.com/jackc/pgx/v5/pgtype"
)

type Product struct {
	ID          int64
	Name        string
	Price       int32
	Stock       int32
	Description pgtype.Text
}
```

`description` допускает `NULL`, поэтому его тип `pgtype.Text` с полем `Valid`.

## Вызов

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"os"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgtype"
	"github.com/jackc/pgx/v5/pgxpool"

	"demo/db"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()

	schema, err := os.ReadFile("schema.sql")
	if err != nil {
		log.Fatal(err)
	}
	if _, err := pool.Exec(ctx, "DROP TABLE IF EXISTS products; "+string(schema)); err != nil {
		log.Fatal(err)
	}

	queries := db.New(pool)
	for _, p := range []db.CreateProductParams{
		{Name: "Sencha", Price: 450, Stock: 5},
		{Name: "Assam", Price: 300, Stock: 2},
		{Name: "Puer", Price: 900, Stock: 1},
	} {
		created, err := queries.CreateProduct(ctx, p)
		if err != nil {
			log.Fatal(err)
		}
		fmt.Println(created.ID, created.Name, created.Description.Valid)
	}

	all, err := queries.ListProducts(ctx, db.ListProductsParams{MaxPrice: 500})
	fmt.Println(all, err)
	found, err := queries.ListProducts(ctx, db.ListProductsParams{
		MaxPrice: 1000, Search: pgtype.Text{String: "en", Valid: true},
	})
	fmt.Println(found, err)

	_, err = queries.GetProduct(ctx, 99)
	fmt.Println("not found:", errors.Is(err, pgx.ErrNoRows))

	err = pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		q := queries.WithTx(tx)
		for _, id := range []int64{1, 2} {
			rows, err := q.TakeStock(ctx, db.TakeStockParams{ID: id, Quantity: 3})
			if err != nil {
				return err
			}
			if rows == 0 {
				return fmt.Errorf("product %d: not enough stock", id)
			}
		}
		return nil
	})
	fmt.Println(err)
	first, _ := queries.GetProduct(ctx, 1)
	fmt.Println("stock of 1:", first.Stock)
}
```

```text
1 Sencha false
2 Assam false
3 Puer false
[{Assam 300} {Sencha 450}] <nil>
[{Sencha 450}] <nil>
not found: true
product 2: not enough stock
stock of 1: 5
```

Разбор:

- Аргументы — поля структуры `...Params`: перепутать порядок нельзя.
- `sqlc.narg` — необязательный параметр: без значения условие поиска отключено.
- `GetProduct` возвращает `pgx.ErrNoRows`, как и сам pgx.
- `queries.WithTx(tx)` — те же методы внутри транзакции. Второго товара не хватило, и списание первого откатилось: остаток 5.

## Ошибка находится до запуска

Если в запросе названо несуществующее поле (`title` вместо `name`):

```sql
-- name: GetProduct :one
SELECT id, title FROM products WHERE id = $1;
```

```text
# package db
query.sql:2:12: column "title" does not exist
```

Генерация остановилась — программа с таким запросом не соберётся из обновлённого кода.

## Когда использовать

| Критерий | pgx вручную | sqlc | GORM |
|---|---|---|---|
| кто пишет SQL | вы | вы | библиотека |
| проверка запросов | при выполнении | при генерации | при выполнении |
| код отображения | вручную | генерируется | рефлексия |
| динамические запросы | свободно | ограниченно | удобно |

## Попробуйте сами

<details>
<summary>Добавьте в `schema.sql` столбец `origin text NOT NULL` и перегенерируйте. Что перестанет собираться?</summary>


Ничего не упадёт при генерации, но `INSERT` без `origin` будет ошибкой во время выполнения: sqlc не проверяет, что заполнены все `NOT NULL` столбцы. В модели `Product` появится поле `Origin`.


</details>

<details>
<summary>Что изменится, если заменить `sqlc.narg` на `sqlc.arg`?</summary>


Параметр станет обязательным типом `string`, и пустую строку придётся трактовать как «без фильтра» самому.


</details>

## Ошибки новичка

- ❌ Править файлы в `db/` → ✅ менять SQL и генерировать заново.
- ❌ Забыть перегенерировать после изменения схемы → ✅ `sqlc diff` в CI.
- ❌ `SELECT *` там, где нужны два поля → ✅ перечислить: получится точный тип.
- ❌ Вызывать `queries` внутри транзакции → ✅ `queries.WithTx(tx)`.

## Итоги

- SQL остаётся SQL, код отображения порождается.
- Вид результата задаёт аннотация.
- Ошибки в именах ловятся заранее.
- Транзакции — через `WithTx`.

**Дальше:** другой подход, где SQL не пишут вовсе: [модуль 06](../06-gorm/overview.ru.md).

## Связанные материалы

- [pgx](../02-pgx/overview.ru.md)
- [Транзакции](../04-transactions/overview.ru.md)
- [GORM](../06-gorm/overview.ru.md)
- [Генерация кода в Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md)

## Источники

- [sqlc: getting started with PostgreSQL](https://docs.sqlc.dev/en/stable/tutorials/getting-started-postgresql.html)
- [Query annotations](https://docs.sqlc.dev/en/stable/reference/query-annotations.html)
- [Macros](https://docs.sqlc.dev/en/stable/reference/macros.html)
