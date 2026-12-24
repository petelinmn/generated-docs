---
title: "13 · Базы данных: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 13-databases
part: 2
tags: [golang, database, sql, transaction, connection-pool, sql-injection]
versions: "Go 1.27; database/sql; modernc.org/sqlite 1.64.0"
status: draft
updated: 2026-12-24
---

# 13 · Базы данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Сервис из [модуля 12](../12-http-services/basics.ru.md) хранит данные в памяти и теряет их при перезапуске. Постоянные данные лежат в базе, а к реляционной базе Go обращается через пакет `database/sql` и драйвер. Модуль показывает запросы, обработку отсутствующих значений и защиту от внедрения SQL, а также транзакции. К концу модуля читатель умеет:

- подключаться через `database/sql` и выполнять `Exec`, `QueryRow`, `Query`;
- обрабатывать `sql.ErrNoRows` и значения `NULL`;
- передавать значения параметрами и не склеивать SQL строкой;
- выполнять несколько операций в транзакции с откатом.

## Модель: пульт с пулом проводов

`database/sql` — единый интерфейс к разным базам; конкретная база подключается **драйвером**, который регистрируется пустым импортом `_ "modernc.org/sqlite"`. `*sql.DB` — не одно соединение, а **пул соединений (connection pool)**: библиотека открывает и переиспользует соединения сама. Аналогия: телефонная станция с набором линий: звонящий берёт свободную линию и возвращает её после разговора. Запрос вида `QueryRow` возвращает одну строку, `Query` — набор строк (`rows`), который нужно закрыть, чтобы вернуть соединение. **Параметр запроса** (`?` или `$1`) передаётся отдельно от текста SQL, и база никогда не разбирает его как код. **Транзакция** — группа операций, которые применяются целиком (`Commit`) или отменяются (`Rollback`).

```mermaid
flowchart LR
  APP["handler / service"] --> DB["*sql.DB: pool"]
  DB --> C1["conn 1"]
  DB --> C2["conn 2"]
  C1 --> SQL[("SQLite / PostgreSQL")]
  C2 --> SQL
  APP -->|"BeginTx"| TX["*sql.Tx: one conn"]
  TX -->|"Commit / Rollback"| SQL
```

## Подключение и запросы

Драйвер регистрируется пустым импортом `_ "modernc.org/sqlite"`. Функция `open` в конце программы создаёт базу в памяти; в остальных примерах она такая же.

`main.go`:

```go
package main

import (
	"database/sql"
	"errors"
	"fmt"

	_ "modernc.org/sqlite"
)

type User struct {
	ID   int
	Name string
}

func main() {
	db := open(users)
	defer db.Close()

	res, err := db.Exec("INSERT INTO users (name) VALUES (?)", "Eve")
	if err != nil {
		panic(err)
	}
	id, _ := res.LastInsertId()
	fmt.Println("inserted id", id)

	var u User
	err = db.QueryRow("SELECT id, name FROM users WHERE id = ?", 1).Scan(&u.ID, &u.Name)
	fmt.Println(u, err)
	err = db.QueryRow("SELECT id, name FROM users WHERE id = ?", 99).Scan(&u.ID, &u.Name)
	fmt.Println("not found:", errors.Is(err, sql.ErrNoRows))

	rows, err := db.Query("SELECT id, name FROM users ORDER BY id")
	if err != nil {
		panic(err)
	}
	defer rows.Close() // returns the connection to the pool
	for rows.Next() {
		if err := rows.Scan(&u.ID, &u.Name); err != nil {
			panic(err)
		}
		fmt.Println(u.ID, u.Name)
	}
	if err := rows.Err(); err != nil { // Next also stops on errors
		panic(err)
	}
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
inserted id 3
{1 Ann} <nil>
not found: true
1 Ann
2 Bob
3 Eve
```

`sql.Open` не обязательно соединяется с базой: при старте сервиса вызывайте `PingContext`.

## NULL

`main.go`:

```go
package main

import (
	"database/sql"
	"fmt"

	_ "modernc.org/sqlite"
)

func main() {
	db := open(users)
	defer db.Close()
	const q = "SELECT city FROM users WHERE name = 'Bob'"

	var plain string
	fmt.Println(db.QueryRow(q).Scan(&plain))

	var null sql.Null[string]
	var ptr *string
	db.QueryRow(q).Scan(&null)
	db.QueryRow(q).Scan(&ptr)
	fmt.Println(null.Valid, ptr == nil)

	var city string
	db.QueryRow("SELECT COALESCE(city, 'unknown') FROM users WHERE name = 'Bob'").Scan(&city)
	fmt.Println(city)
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
sql: Scan error on column index 0, name "city": converting NULL to string is unsupported
false true
unknown
```

## SQL-инъекции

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

Параметрами передаются только значения. Имена таблиц и столбцов так не передать: берите их из списка разрешённых. Синтаксис параметра зависит от базы: `?` в SQLite и MySQL, `$1` в PostgreSQL, `@name` в SQL Server.

> ⚠️ Проверить: 

## Сценарий: перевод денег в транзакции

Две операции — списание и зачисление — должны выполниться вместе или не выполниться вовсе. Для этого служит транзакция. Программа (SQLite в памяти, драйвер `modernc.org/sqlite`) делает успешный перевод и перевод, на который не хватает средств.

```go
package main

import (
	"context"
	"database/sql"
	"errors"
	"fmt"

	_ "modernc.org/sqlite"
)

var errInsufficient = errors.New("insufficient funds")

// transfer moves cents between accounts atomically.
func transfer(ctx context.Context, db *sql.DB, from, to string, cents int) (err error) {
	tx, err := db.BeginTx(ctx, nil)
	if err != nil {
		return err
	}
	defer func() { // roll back on any failure; harmless after Commit
		if err != nil {
			tx.Rollback()
		}
	}()

	if _, err = tx.ExecContext(ctx, "UPDATE accounts SET cents = cents - ? WHERE name = ?", cents, from); err != nil {
		return err
	}
	var left int
	if err = tx.QueryRowContext(ctx, "SELECT cents FROM accounts WHERE name = ?", from).Scan(&left); err != nil {
		return err
	}
	if left < 0 {
		return errInsufficient
	}
	if _, err = tx.ExecContext(ctx, "UPDATE accounts SET cents = cents + ? WHERE name = ?", cents, to); err != nil {
		return err
	}
	return tx.Commit()
}

func balances(db *sql.DB) string {
	rows, err := db.Query("SELECT name, cents FROM accounts ORDER BY name")
	if err != nil {
		panic(err)
	}
	defer rows.Close()
	out := ""
	for rows.Next() {
		var name string
		var cents int
		rows.Scan(&name, &cents)
		out += fmt.Sprintf("%s=%d ", name, cents)
	}
	return out
}

func main() {
	db, err := sql.Open("sqlite", ":memory:")
	if err != nil {
		panic(err)
	}
	defer db.Close()
	db.SetMaxOpenConns(1)
	db.Exec(`CREATE TABLE accounts (name TEXT PRIMARY KEY, cents INTEGER NOT NULL);
	         INSERT INTO accounts VALUES ('ann', 100), ('bob', 50);`)

	ctx := context.Background()
	fmt.Println(transfer(ctx, db, "ann", "bob", 30), balances(db))
	err = transfer(ctx, db, "ann", "bob", 500)
	fmt.Println(err, errors.Is(err, errInsufficient), balances(db))
}
```

```text
<nil> ann=70 bob=80 
insufficient funds true ann=70 bob=80
```

### Разбор

- `BeginTx` открывает транзакцию, все `tx.ExecContext` и `tx.QueryRowContext` работают в ней; изменения видны остальным только после `Commit`.
- Первый перевод на 30 копеек прошёл: `ann=70 bob=80`.
- Второй перевод на 500: после списания остаток отрицательный, функция возвращает `errInsufficient`, отложенная функция вызывает `Rollback`, и балансы остались прежними (`ann=70 bob=80`), хотя `UPDATE` уже выполнялся.
- Шаблон «именованный результат `err` + `defer` с откатом» гарантирует откат при любом раннем `return`; `Rollback` после успешного `Commit` безвреден.
- Все вызовы принимают `ctx`: отмена контекста прерывает запрос ([модуль 10](../10-synchronization-and-context/basics.ru.md)).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| прочитать одну строку | `QueryRow` + `Scan`, проверка `sql.ErrNoRows` | `Query` без закрытия |
| подставить пользовательское значение | параметр `?` / `$1` | склейка строки с вводом |
| несколько зависимых изменений | транзакция с откатом | отдельные `Exec` |
| поле может быть `NULL` | `sql.Null[T]`, указатель или `COALESCE` | `Scan` в обычный `string` |
| сложные запросы, миграции, много сущностей | генерация кода (`sqlc`) или ORM | ручной `Scan` в каждом месте |

Сравнение с аналогами: `database/sql` ближе к ADO.NET, чем к [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md): запросы пишутся вручную, ORM нет. По сравнению с [DB-API в Python](../../../python/modules/20-databases/overview.ru.md) параметры и транзакции аналогичны. Теория транзакций — в [PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md), шаблоны доступа — в [software design](../../../software-design/modules/09-data-access-patterns/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что вернёт `db.Query("SELECT * FROM ?", "users")`?
2. Вернёт ли `sql.Open("sqlite", "file:/no/such/dir/x.db")` ошибку?
3. Что окажется в таблице, если во втором переводе из сценария убрать вызов `Rollback`?

<details>
<summary>Ответы</summary>

1. Ошибку синтаксиса (`near "?": syntax error`): параметрами передаются только значения, а имена таблиц и столбцов — нет; их берут из белого списка.
2. Нет: `sql.Open` лишь подготавливает пул и не подключается; ошибка появится при первом запросе или при `Ping`.
3. Программа зависнет: транзакция не закрыта, а единственное соединение пула занято ею, поэтому следующий запрос (`balances`) ждёт его вечно, и среда выполнения сообщает `all goroutines are asleep - deadlock!` (проверено запуском). Поэтому откат обязателен при любом раннем выходе.

</details>

## Итоги

- `database/sql` — общий интерфейс; драйвер подключается пустым импортом, `*sql.DB` — пул соединений.
- `QueryRow(...).Scan` читает одну строку (`sql.ErrNoRows` — строки нет), `Query` возвращает `rows`: закрывать и проверять `rows.Err()`.
- `NULL` читают в `sql.Null[T]`, в указатель или обрабатывают в запросе через `COALESCE`; `Scan` в обычный тип падает с ошибкой.
- Значения передают параметрами; имена таблиц и столбцов параметрами быть не могут; синтаксис плейсхолдеров зависит от базы.
- Транзакция: `BeginTx`, операции через `tx`, `Commit`; откат (`Rollback`) — через `defer` при любой ошибке.

**Дальше:** как вести журнал и настраивать сервис — `log/slog`, флаги и переменные окружения — в [модуле 14](../14-logging-and-configuration/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [12 · HTTP-сервисы](../../modules/12-http-services/overview.ru.md)
- [Транзакции в PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Шаблоны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md)

## Источники

- [database/sql](https://pkg.go.dev/database/sql)
- [Accessing a relational database](https://go.dev/doc/tutorial/database-access)
- [Managing connections](https://go.dev/doc/database/manage-connections)
- [Executing transactions](https://go.dev/doc/database/execute-transactions)
- [Avoiding SQL injection](https://go.dev/doc/database/sql-injection)
- [modernc.org/sqlite](https://pkg.go.dev/modernc.org/sqlite)
