---
title: "13 · Базы данных"
lang: ru
track: golang
kind: module
doc: overview
slug: 13-databases
part: 2
levels: [1, 2, 3, 4]
tags: [golang, database, sql, transaction, connection-pool, sql-injection]
versions: "Go 1.27; database/sql; modernc.org/sqlite 1.64.0"
status: draft
updated: 2026-12-07
---

# 13 · Базы данных

🌐 **Русский** · [English](overview.en.md)

> `database/sql` — общий интерфейс к SQL-базам: драйвер подключается отдельно, а пул соединений уже внутри. Большинство проблем возникает из-за незакрытых `rows` и транзакций.

## Коротко

Запросы, `NULL`, инъекция, транзакции и исчерпание пула проверены запуском на Go 1.27 с драйвером `modernc.org/sqlite` 1.64.0 (SQLite на чистом Go, без cgo).

## Ключевые идеи

- `*sql.DB` — пул соединений, а не соединение.
- Значения передают параметрами, а не склейкой строк.
- `rows` закрывают, `rows.Err()` проверяют.
- `defer tx.Rollback()` сразу после начала транзакции.
- Внутри транзакции работают только через `tx`.

## Минимальный пример

`main.go`:

```go
package main

import (
	"database/sql"
	"fmt"

	_ "modernc.org/sqlite"
)

func count(db *sql.DB, query string, args ...any) (n int) {
	if err := db.QueryRow(query, args...).Scan(&n); err != nil {
		panic(err)
	}
	return n
}

func main() {
	db := open(users)
	defer db.Close()
	input := "x' OR '1'='1"

	fmt.Println(count(db, "SELECT COUNT(*) FROM users WHERE name = '"+input+"'")) // injected
	fmt.Println(count(db, "SELECT COUNT(*) FROM users WHERE name = ?", input))    // just a value
}

// open creates an in-memory database. One connection: every ":memory:"
// connection would otherwise get its own empty database.
func open(setup string) *sql.DB {
	db, err := sql.Open("sqlite", ":memory:")
	if err != nil {
		panic(err)
	}
	db.SetMaxOpenConns(1)
	if _, err := db.Exec(setup); err != nil {
		panic(err)
	}
	return db
}

const users = `
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT NOT NULL, city TEXT);
INSERT INTO users (name, city) VALUES ('Ann', 'Oslo'), ('Bob', NULL);`
```

```console
$ go run .
2
0
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Простые запросы, полный контроль | `database/sql` |
| PostgreSQL и его возможности | `pgx` |
| Типизированный код из SQL | `sqlc` |
| Объектное отображение | GORM, ent |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запросы, NULL, инъекции |
| [2. Продвинутая теория](advanced.ru.md) | транзакции, пул, контекст |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 13-databases level 5` |
| 6. Тесты | пока не создан — `/learn golang 13-databases level 6` |

## Связанные материалы

- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [12 · HTTP-сервисы](../../modules/12-http-services/overview.ru.md)
- [Транзакции в PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Шаблоны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md)
- [01 · database/sql (Go databases)](../../../go-databases/modules/01-database-sql/overview.ru.md)
- [10 · Слой доступа к данным (Go databases)](../../../go-databases/modules/10-design/overview.ru.md)
