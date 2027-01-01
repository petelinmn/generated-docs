---
title: "08 · Тестирование: базовая теория"
lang: ru
track: go-databases
kind: module
doc: basics
slug: 08-testing
part: 2
tags: [go, postgresql, testing, integration-testing, testcontainers]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-transactions/basics.ru.md), [модуль 07](../07-migrations/basics.ru.md), [тесты в Go](../../../go-web/modules/09-testing/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В запросе перепутали столбцы. Тест с подделкой базы прошёл: подделка возвращает то, что ей сказали. Ошибку нашёл покупатель. К концу модуля читатель умеет:

- запускать тесты на настоящей базе;
- изолировать их друг от друга;
- проверять ограничения и ошибки.

## Модель: черновик и ксерокс

Нужно, чтобы каждый ученик писал на чистом листе. Есть два способа. **Черновик**: писать карандашом и всё стереть — это транзакция, которую отменяют в конце теста. **Ксерокс**: заранее заполнить образец и снимать копии — это база по **шаблону** (template). Черновик почти бесплатен, но виден только своему соединению. Копия дороже, зато это отдельная настоящая база.

```mermaid
flowchart TD
  M[TestMain: migrations into a template] --> A[test in a transaction]
  M --> B[test with its own copy]
  A --> R[rollback]
  B --> D[drop database]
```

## Подготовка

PostgreSQL на порту 55432, как в [модуле 01](../01-database-sql/basics.ru.md). Адрес тестам передаёт переменная окружения:

```bash
export TEST_DATABASE_URL="postgres://postgres:postgres@127.0.0.1:55432/postgres"
```

## Что проверяем

Файл `store.go`:

```go
package shopdb

import (
	"context"
	"errors"
	"fmt"

	"github.com/jackc/pgerrcode"
	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgconn"
)

var (
	ErrNameTaken = errors.New("name is taken")
	ErrSoldOut   = errors.New("not enough stock")
)

// DB is what a pool, a connection and a transaction have in common.
type DB interface {
	Exec(ctx context.Context, sql string, args ...any) (pgconn.CommandTag, error)
	Query(ctx context.Context, sql string, args ...any) (pgx.Rows, error)
	QueryRow(ctx context.Context, sql string, args ...any) pgx.Row
}

const Schema = `CREATE TABLE teas (
	id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	name  text NOT NULL UNIQUE,
	stock int  NOT NULL CHECK (stock >= 0)
)`

func Add(ctx context.Context, db DB, name string, stock int) (id int64, err error) {
	err = db.QueryRow(ctx, "INSERT INTO teas (name, stock) VALUES ($1, $2) RETURNING id", name, stock).Scan(&id)
	var failed *pgconn.PgError
	if errors.As(err, &failed) && failed.Code == pgerrcode.UniqueViolation {
		return 0, ErrNameTaken
	}
	return id, err
}

func Take(ctx context.Context, db DB, id int64, quantity int) error {
	tag, err := db.Exec(ctx, "UPDATE teas SET stock = stock - $2 WHERE id = $1 AND stock >= $2", id, quantity)
	if err != nil {
		return fmt.Errorf("take %d of tea %d: %w", quantity, id, err)
	}
	if tag.RowsAffected() == 0 {
		return ErrSoldOut
	}
	return nil
}
```

Функции принимают интерфейс `DB`: ему подходят и пул, и транзакция. Поэтому тест может передать свою.

## Помощники

Файл `main_test.go`:

```go
package shopdb

import (
	"context"
	"fmt"
	"os"
	"strings"
	"testing"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

const template = "shop_template"

var admin string // the address of the server

func TestMain(m *testing.M) {
	admin = os.Getenv("TEST_DATABASE_URL")
	if admin == "" {
		fmt.Println("TEST_DATABASE_URL is not set: database tests are skipped")
		os.Exit(0)
	}
	ctx := context.Background()
	run(ctx, admin, "DROP DATABASE IF EXISTS "+template)
	run(ctx, admin, "CREATE DATABASE "+template)
	run(ctx, address(template), Schema) // in a real project: all migrations
	os.Exit(m.Run())
}

func address(database string) string {
	return admin[:strings.LastIndex(admin, "/")+1] + database
}

func run(ctx context.Context, dsn, sql string) {
	conn, err := pgx.Connect(ctx, dsn)
	if err != nil {
		panic(err)
	}
	defer conn.Close(ctx)
	if _, err := conn.Exec(ctx, sql); err != nil {
		panic(err)
	}
}

// inTx gives a transaction that is always rolled back.
func inTx(t *testing.T) pgx.Tx {
	t.Helper()
	conn, err := pgx.Connect(t.Context(), address(template))
	if err != nil {
		t.Fatal(err)
	}
	tx, err := conn.Begin(t.Context())
	if err != nil {
		t.Fatal(err)
	}
	t.Cleanup(func() { conn.Close(context.Background()) }) // the server rolls the transaction back
	return tx
}

// ownDatabase copies the template: slower than a transaction, but the test may commit.
func ownDatabase(t *testing.T) *pgxpool.Pool {
	t.Helper()
	name := strings.ToLower("shop_" + strings.ReplaceAll(t.Name(), "/", "_"))
	ctx := context.Background()
	run(ctx, admin, fmt.Sprintf("DROP DATABASE IF EXISTS %s WITH (FORCE)", name))
	run(ctx, admin, fmt.Sprintf("CREATE DATABASE %s TEMPLATE %s", name, template))
	pool, err := pgxpool.New(ctx, address(name))
	if err != nil {
		t.Fatal(err)
	}
	t.Cleanup(func() {
		pool.Close()
		run(ctx, admin, "DROP DATABASE "+name)
	})
	return pool
}
```

Разбор:

- `TestMain` выполняется один раз на пакет: создаёт базу-шаблон со схемой.
- `inTx` открывает транзакцию и не завершает её. Соединение закрывается, и сервер отменяет всё сам.
- Без переменной тесты пропускаются с сообщением. В CI проверьте, что переменная задана: иначе «зелёный» прогон ничего не проверил.

## Тесты

Файл `store_test.go`:

```go
package shopdb

import (
	"errors"
	"testing"
)

func TestNameIsUnique(t *testing.T) {
	tx := inTx(t)
	if _, err := Add(t.Context(), tx, "Sencha", 5); err != nil {
		t.Fatal(err)
	}
	if _, err := Add(t.Context(), tx, "Sencha", 1); !errors.Is(err, ErrNameTaken) {
		t.Errorf("err = %v, want ErrNameTaken", err)
	}
}

func TestTake(t *testing.T) {
	tests := map[string]struct {
		quantity int
		want     error
		left     int
	}{
		"part":     {2, nil, 3},
		"all":      {5, nil, 0},
		"too much": {6, ErrSoldOut, 5},
	}
	for name, test := range tests {
		t.Run(name, func(t *testing.T) {
			tx := inTx(t)
			id, err := Add(t.Context(), tx, "Sencha", 5) // the same name in every case: nothing is left behind
			if err != nil {
				t.Fatal(err)
			}
			if err := Take(t.Context(), tx, id, test.quantity); !errors.Is(err, test.want) {
				t.Errorf("err = %v, want %v", err, test.want)
			}
			var left int
			if err := tx.QueryRow(t.Context(), "SELECT stock FROM teas WHERE id = $1", id).Scan(&left); err != nil {
				t.Fatal(err)
			}
			if left != test.left {
				t.Errorf("left = %d, want %d", left, test.left)
			}
		})
	}
}
```

```text
--- PASS: TestNameIsUnique (0.02s)
--- PASS: TestTake (0.02s)
    --- PASS: TestTake/part (0.02s)
    --- PASS: TestTake/all (0.02s)
    --- PASS: TestTake/too_much (0.02s)
PASS
ok  	demo/shopdb	(cached)
```

Разбор:

- `TestNameIsUnique` проверяет сразу и ограничение `UNIQUE` в схеме, и перевод кода ошибки в `ErrNameTaken`.
- Во всех случаях `TestTake` чай называется одинаково. Это работает, потому что каждый случай начинается с пустой таблицы.
- Проверяется не только ошибка, но и остаток: при отказе он не изменился.

После ошибки PostgreSQL отменяет транзакцию целиком: следующий запрос в ней вернёт `25P02`. Поэтому проверка ошибки — последний шаг теста.

## Когда использовать

| Критерий | Транзакция | Копия по шаблону | `TRUNCATE` | Подделка |
|---|---|---|---|---|
| цена | миллисекунда | десятки миллисекунд | зависит от таблиц | нет |
| параллельные тесты | да | да | нет | да |
| несколько соединений | нет | да | да | — |
| проверяет SQL | да | да | да | нет |

## Попробуйте сами

<details>
<summary>Уберите `AND stock >= $2` из `Take`.</summary>


Случай `too much` упадёт: `CHECK` вернёт ошибку `23514`, а не `ErrSoldOut`. Ограничение в схеме — последняя защита, но покупателю нужно понятное сообщение.


</details>

<details>
<summary>Замените `inTx` в `TestTake` на общий пул.</summary>


Второй случай получит `ErrNameTaken`: данные первого остались.


</details>

## Ошибки новичка

- ❌ SQLite вместо PostgreSQL «для скорости» → ✅ та же база, что в работе.
- ❌ Свой `CREATE TABLE` для тестов, отличный от миграций → ✅ те же миграции.
- ❌ Порядок строк без `ORDER BY` → ✅ сортировка в запросе или в тесте.
- ❌ Тесты на общей базе разработчика → ✅ отдельная.

## Итоги

- SQL проверяет только та же СУБД.
- Транзакция с откатом подходит большинству тестов.
- Шаблон нужен, когда соединений несколько.

**Дальше:** верный запрос может быть медленным. Как загружать тысячи строк и находить лишние запросы — [модуль 09](../09-bulk-and-performance/overview.ru.md).

## Связанные материалы

- [Миграции](../07-migrations/overview.ru.md)
- [Тестирование веб-приложений](../../../go-web/modules/09-testing/overview.ru.md)
- [Тестирование баз в Rust](../../../rust-databases/modules/08-testing/overview.ru.md)

## Источники

- [PostgreSQL: template databases](https://www.postgresql.org/docs/17/manage-ag-templatedbs.html)
- [testing: TestMain](https://pkg.go.dev/testing#hdr-Main)
