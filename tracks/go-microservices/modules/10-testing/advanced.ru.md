---
title: "10 · Тестирование: продвинутая теория"
lang: ru
track: go-microservices
kind: module
doc: advanced
slug: 10-testing
part: 3
tags: [go, microservices, testing, contract-testing, testcontainers, integration-testing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Настоящая база

Подделка базы не знает об уникальных ключах, блокировках и типах. Её заменяет настоящая, адрес — в переменной:

`repo_test.go`:

```go
package orders

import (
	"context"
	"os"
	"testing"

	"github.com/jackc/pgx/v5/pgxpool"
)

func testDB(t *testing.T) *pgxpool.Pool {
	t.Helper()
	url := os.Getenv("TEST_DATABASE_URL")
	if url == "" {
		t.Skip("TEST_DATABASE_URL is not set")
	}
	db, err := pgxpool.New(t.Context(), url)
	if err != nil {
		t.Fatal(err)
	}
	t.Cleanup(db.Close)
	if _, err := db.Exec(t.Context(), `CREATE TABLE IF NOT EXISTS orders (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, request_id text UNIQUE)`); err != nil {
		t.Fatal(err)
	}
	return db
}

func save(ctx context.Context, db *pgxpool.Pool, requestID string) (created bool, err error) {
	tag, err := db.Exec(ctx, `INSERT INTO orders (request_id) VALUES ($1) ON CONFLICT DO NOTHING`, requestID)
	return tag.RowsAffected() == 1, err
}

func TestRepeatedRequestCreatesOneOrder(t *testing.T) {
	db := testDB(t)
	id := t.Name() // every test has rows of its own
	db.Exec(t.Context(), `DELETE FROM orders WHERE request_id = $1`, id)
	first, err1 := save(t.Context(), db, id)
	second, err2 := save(t.Context(), db, id)
	if !first || second || err1 != nil || err2 != nil {
		t.Fatal(first, second, err1, err2)
	}
}
```

```bash
go test -v .
TEST_DATABASE_URL=postgres://postgres:postgres@127.0.0.1:5432/shop go test -v .
```

```text
    repo_test.go:34: TEST_DATABASE_URL is not set
--- SKIP: TestRepeatedRequestCreatesOneOrder
--- PASS: TestRepeatedRequestCreatesOneOrder
```

- Нет адреса — тест **пропущен**, а не провален: у новичка `go test ./...` зелёный сразу.
- В CI пропуск опасен: забыли переменную, и проверок нет. Там отсутствие адреса делают ошибкой.
- У каждого теста свои строки: тесты можно запускать рядом.

Ещё варианты разделения: транзакция с откатом в конце (быстро, но не видно поведения `COMMIT`), своя схема на тест, своя база из шаблона.

## Контейнер из теста

Библиотека testcontainers сама поднимает базу в Docker и убирает её:

`db_test.go`:

```go
package orders

import (
	"testing"

	"github.com/jackc/pgx/v5/pgxpool"
	"github.com/testcontainers/testcontainers-go"
	"github.com/testcontainers/testcontainers-go/modules/postgres"
)

func startDB(t *testing.T) *pgxpool.Pool {
	t.Helper()
	testcontainers.SkipIfProviderIsNotHealthy(t)
	container, err := postgres.Run(t.Context(), "postgres:17-alpine", postgres.BasicWaitStrategies())
	testcontainers.CleanupContainer(t, container)
	if err != nil {
		t.Fatal(err)
	}
	url, err := container.ConnectionString(t.Context(), "sslmode=disable")
	if err != nil {
		t.Fatal(err)
	}
	db, err := pgxpool.New(t.Context(), url)
	if err != nil {
		t.Fatal(err)
	}
	t.Cleanup(db.Close)
	return db
}

func TestVersion(t *testing.T) {
	var version string
	if err := startDB(t).QueryRow(t.Context(), `SHOW server_version`).Scan(&version); err != nil {
		t.Fatal(err)
	}
	t.Log("PostgreSQL", version)
}
```

```bash
go test -v .
```

```text
    db_test.go:36: PostgreSQL 17.12
--- PASS: TestVersion
```

Контейнер запускается секунды, поэтому один на пакет — в `TestMain`, а не на каждый тест. Версия образа — та же, что в рабочей среде.

Уборкой после падения занимается вспомогательный контейнер Ryuk, ему нужен доступ к сокету Docker. Там, где это запрещено, его отключают (`TESTCONTAINERS_RYUK_DISABLED=true`) и полагаются на `CleanupContainer`.

## Время без ожидания

Тест с `synctest` — в [обзоре](overview.ru.md). Внутри «пузыря» часы стоят, пока хоть одна горутина работает, и прыгают вперёд, когда все ждут. Повтор 1, 2, 4, 8, 16 секунд и отказ на 60-й проверены за доли секунды.

Ограничение: ожидание сети часы не двигает. Соединения внутри пузыря делают через `net.Pipe`.

## Что поднимать для соседей

| Сосед | Чем заменить |
|---|---|
| HTTP | `httptest.NewServer` |
| gRPC | `bufconn` — соединение в памяти |
| NATS | сервер внутри теста: он сам написан на Go |
| Kafka | `kfake` из franz-go или контейнер |
| PostgreSQL | контейнер |

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| SQLite вместо PostgreSQL в тестах | другой SQL, другие блокировки | та же база |
| общие данные у тестов | падают через раз | свои у каждого |
| фиксированный порт | занят соседом | порт 0 |
| `t.Parallel` с общей таблицей | гонка | разделить данные |
| без `-race` | гонка в рабочей среде | `go test -race` в CI |

## Связанные материалы

- [Контракты](../03-contracts/overview.ru.md)
- [Поставка](../11-delivery/overview.ru.md)
- [Тесты с базой на Go](../../../go-databases/modules/08-testing/overview.ru.md)
- [Тестирование микросервисов](../../../microservices/modules/11-testing/overview.ru.md)

## Источники

- [testing/synctest](https://pkg.go.dev/testing/synctest)
- [Testcontainers for Go: PostgreSQL](https://golang.testcontainers.org/modules/postgres/)
- [bufconn](https://pkg.go.dev/google.golang.org/grpc/test/bufconn)
