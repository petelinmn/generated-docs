---
title: "01 · database/sql"
lang: ru
track: go-databases
kind: module
doc: overview
slug: 01-database-sql
part: 1
levels: [1, 2, 3, 4]
tags: [golang, database-sql, postgresql, sql, sql-injection]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 01 · database/sql

🌐 **Русский** · [English](overview.en.md)

> `database/sql` — общий интерфейс Go к реляционным базам. Конкретную базу подключает драйвер, а `*sql.DB` — это не соединение, а пул соединений.

## Коротко

Модуль разбирает подключение, выполнение запросов, чтение строк и `NULL`, параметры, ошибки базы и главную ловушку — незакрытые строки.

## Ключевые идеи

- `sql.Open` не подключается: проверяет `PingContext`.
- `*sql.DB` создают один раз на приложение.
- Значения передают параметрами, а не склейкой строк.
- `Rows` закрывают и проверяют `rows.Err()`.
- `NULL` требует отдельного типа или указателя.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Переносимый код, любая СУБД | `database/sql` |
| Только PostgreSQL, нужны его возможности | [pgx](../02-pgx/overview.ru.md) |
| Много однотипных запросов | sqlc ([модуль 05](../05-sqlc/overview.ru.md)) |
| Модели и связи без SQL | GORM ([модуль 06](../06-gorm/overview.ru.md)) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | драйверы, запросы, `Scan`, `NULL`, закрытие строк |
| [2. Продвинутая теория](advanced.ru.md) | параметры, ошибки базы, подготовленные запросы, выделенное соединение |
| [3. Экспертная теория](expert.ru.md) | устройство `*sql.DB`, преобразования типов, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-databases 01-database-sql level 5` |
| 6. Тесты | пока не создан — `/learn go-databases 01-database-sql level 6` |

## Связанные материалы

- [Базы данных в Go](../../../golang/modules/13-databases/overview.ru.md)
- [SQL в приложениях](../../../sql/modules/16-sql-in-applications/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
