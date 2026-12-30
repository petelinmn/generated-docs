---
title: "01 · database/sql: базовая теория"
lang: ru
track: go-databases
kind: module
doc: basics
slug: 01-database-sql
part: 1
tags: [golang, database-sql, postgresql, sql, sql-injection]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 01 · database/sql: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL](../../../sql/overview.ru.md), [ошибки в Go](../../../golang/modules/05-errors/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Интернет-магазину «Лавка чая» нужно хранить товары в PostgreSQL. Стандартная библиотека даёт для этого пакет `database/sql`; знакомство было в [модуле 13 трека Go](../../../golang/modules/13-databases/basics.ru.md). К концу модуля читатель умеет:

- подключаться и выполнять запросы;
- читать одну и много строк;
- обрабатывать `NULL` и «не найдено»;
- не терять соединения.

## Модель: интерфейс, драйвер, пул

```mermaid
flowchart LR
  A["your code"] --> S["database/sql: *sql.DB (pool)"]
  S --> D["driver: pgx/stdlib"]
  D --> C1["connection"] --> P["PostgreSQL"]
  D --> C2["connection"] --> P
```

**Драйвер** знает протокол конкретной базы и регистрируется при импорте. **Пул** держит открытые соединения и выдаёт их на время запроса.

## Подготовка

Сервер PostgreSQL в Docker:

```bash
docker run --name learn-godb -e POSTGRES_PASSWORD=postgres -p 127.0.0.1:55432:5432 -d postgres:17-alpine
```

Модуль Go:

```bash
go mod init learn && go get github.com/jackc/pgx/v5@v5.14
```

Выводы получены на PostgreSQL 17 (переносимая сборка без Docker) и pgx 5.14.

## Первые запросы

```go
package main

import (
	"context"
	"database/sql"
	"errors"
	"fmt"
	"log"

	_ "github.com/jackc/pgx/v5/stdlib" // registers the "pgx" driver
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Product struct {
	ID    int
	Name  string
	Price int
}

func main() {
	ctx := context.Background()
	db, err := sql.Open("pgx", dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if err := db.PingContext(ctx); err != nil { // Open does not connect
		log.Fatal(err)
	}

	_, err = db.ExecContext(ctx, `DROP TABLE IF EXISTS products;
		CREATE TABLE products (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL, price int NOT NULL)`)
	if err != nil {
		log.Fatal(err)
	}
	for _, p := range []Product{{Name: "Sencha", Price: 450}, {Name: "Assam", Price: 320}} {
		var id int
		err := db.QueryRowContext(ctx,
			"INSERT INTO products (name, price) VALUES ($1, $2) RETURNING id", p.Name, p.Price).Scan(&id)
		if err != nil {
			log.Fatal(err)
		}
		fmt.Println("inserted", id)
	}

	rows, err := db.QueryContext(ctx, "SELECT id, name, price FROM products WHERE price > $1 ORDER BY id", 100)
	if err != nil {
		log.Fatal(err)
	}
	defer rows.Close()
	for rows.Next() {
		var p Product
		if err := rows.Scan(&p.ID, &p.Name, &p.Price); err != nil {
			log.Fatal(err)
		}
		fmt.Printf("%+v\n", p)
	}
	if err := rows.Err(); err != nil { // iteration may stop because of an error
		log.Fatal(err)
	}

	var name string
	err = db.QueryRowContext(ctx, "SELECT name FROM products WHERE id = $1", 99).Scan(&name)
	fmt.Println(errors.Is(err, sql.ErrNoRows), err)
}
```

```text
inserted 1
inserted 2
{ID:1 Name:Sencha Price:450}
{ID:2 Name:Assam Price:320}
true sql: no rows in result set
```

Разбор:

- Пустой импорт `_ ".../stdlib"` нужен только ради регистрации драйвера `pgx`.
- `ExecContext` — запрос без строк в ответе.
- `QueryRowContext(...).Scan` — одна строка; `RETURNING` отдаёт сгенерированный `id`.
- `QueryContext` — много строк: `Next`, `Scan`, затем `Err`.
- `Scan` получает указатели в порядке столбцов.
- «Ничего не найдено» — это ошибка `sql.ErrNoRows`, только у `QueryRow`.
- `$1`, `$2` — обозначения PostgreSQL; у других баз они другие.

## NULL

```go
package main

import (
	"database/sql"
	"fmt"

	_ "github.com/jackc/pgx/v5/stdlib"
)

func main() {
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()

	const query = "SELECT NULL::text, 7::int"
	var plain string
	var n int
	fmt.Println(db.QueryRow(query).Scan(&plain, &n))

	var a sql.NullString
	var b sql.Null[int]
	err := db.QueryRow(query).Scan(&a, &b)
	fmt.Println(err, a.Valid, b.Valid, b.V)

	var p *string
	err = db.QueryRow(query).Scan(&p, &n)
	fmt.Println(err, p == nil, n)
}
```

```text
sql: Scan error on column index 0, name "text": converting NULL to string is unsupported
<nil> false true 7
<nil> true 7
```

Обычный `string` не умеет хранить отсутствие значения. Выбор — `sql.NullString`, обобщённый `sql.Null[T]` или указатель.

## Незакрытые строки

Пока `Rows` не закрыты и не дочитаны, соединение занято. Пул из одного соединения показывает это сразу.

```go
package main

import (
	"context"
	"database/sql"
	"fmt"
	"time"

	_ "github.com/jackc/pgx/v5/stdlib"
)

func main() {
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()
	db.SetMaxOpenConns(1)

	rows, _ := db.Query("SELECT generate_series(1, 3)")
	rows.Next() // read one row and forget about the rest

	second := func() {
		ctx, cancel := context.WithTimeout(context.Background(), 500*time.Millisecond)
		defer cancel()
		var one int
		err := db.QueryRowContext(ctx, "SELECT 1").Scan(&one)
		fmt.Println("second query:", one, err)
	}
	second()
	fmt.Println("in use:", db.Stats().InUse)
	rows.Close()
	second()
}
```

```text
second query: 0 context deadline exceeded
in use: 1
second query: 1 <nil>
```

В реальном сервисе та же ошибка выглядит как «всё зависло под нагрузкой». Правило: `defer rows.Close()` сразу после проверки ошибки.

## Когда использовать

**Подходит:** простые сервисы, инструменты, код, который может работать с разными СУБД, библиотеки, принимающие `*sql.DB`.

**Не лучший выбор:** активное использование возможностей PostgreSQL (`COPY`, `LISTEN`, batch).

| Вариант | SQL пишете | Типы проверяются | Привязка к СУБД |
|---|---|---|---|
| `database/sql` | да | при выполнении | слабая |
| pgx | да | при выполнении | PostgreSQL |
| sqlc | да | при генерации | выбранная |
| GORM | не обязательно | при компиляции частично | слабая |

## Попробуйте сами

<details>
<summary>Что напечатает первый пример, если условие `price > 1000`?</summary>


Две строки `inserted`, без строк товаров и строку про `ErrNoRows`: пустой результат `Query` ошибкой не является.


</details>

<details>
<summary>Что будет, если убрать `_` импорт драйвера?</summary>


`sql.Open` вернёт ошибку `sql: unknown driver "pgx"`.


</details>

## Ошибки новичка

- ❌ `sql.Open` на каждый запрос → ✅ один `*sql.DB` на приложение.
- ❌ Значения в тексте SQL → ✅ параметры.
- ❌ Забытый `rows.Close()` → ✅ `defer`.
- ❌ Пропущенный `rows.Err()` → ✅ проверять после цикла.

## Итоги

- `*sql.DB` — пул.
- `Exec`, `QueryRow`, `Query` — три основных вызова.
- `NULL` и «нет строк» обрабатывают явно.
- Незакрытые строки удерживают соединение.

**Дальше:** `database/sql` берёт только общее для всех баз. Возможности PostgreSQL открывает родной интерфейс pgx — [модуль 02](../02-pgx/overview.ru.md).

## Связанные материалы

- [Базы данных в Go](../../../golang/modules/13-databases/overview.ru.md)
- [SQL в приложениях](../../../sql/modules/16-sql-in-applications/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [database/sql](https://pkg.go.dev/database/sql)
- [Accessing relational databases](https://go.dev/doc/database/)
- [pgx stdlib](https://pkg.go.dev/github.com/jackc/pgx/v5/stdlib)
