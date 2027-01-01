---
title: "10 · Слой доступа к данным: базовая теория"
lang: ru
track: go-databases
kind: module
doc: basics
slug: 10-design
part: 3
tags: [go, repository-pattern, transactions, outbox, clean-architecture]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · Слой доступа к данным: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-transactions/basics.ru.md), [модуль 08](../08-testing/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Обработчик заказа вырос до двухсот строк: разбор JSON, SQL, скидка, снова SQL, письмо. Чтобы проверить скидку, нужна база. Чтобы изменить запрос, приходится читать правила. К концу модуля читатель умеет:

- отделить правила от хранения;
- провести одну транзакцию через несколько шагов;
- не выпускать ошибки драйвера наружу.

## Модель: повар и кладовщик

Повар говорит: «дай сахар», «запиши расход». Ему всё равно, на какой полке сахар. Кладовщик знает полки, но не знает рецептов. Договор между ними — короткий список просьб: это **интерфейс**. Составляет его повар: он знает, что ему нужно. Кладовщик за таким списком называется **хранилищем** (repository). Наряд «всё или ничего» — **транзакция**: если торт не вышел, расход вычёркивают.

```mermaid
flowchart LR
  H[HTTP handler] --> S[orders.Service: rules]
  S -->|orders.Store| P[orderspg: SQL]
  S -.->|orders.Store| M[memory: tests]
  P --> D[(PostgreSQL)]
```

Стрелки импорта: `orderspg` знает `orders`, а `orders` о PostgreSQL не знает.

## Правила

Файл `orders/orders.go`:

```go
// Package orders knows the rules of the stall and nothing about SQL.
package orders

import (
	"context"
	"errors"
	"fmt"
)

var (
	ErrNoTea   = errors.New("no such tea")
	ErrSoldOut = errors.New("not enough stock")
)

type Tea struct {
	ID    int64
	Name  string
	Price int
	Stock int
}

// Store lists only what this package needs.
type Store interface {
	Tea(ctx context.Context, id int64) (Tea, error)
	TakeStock(ctx context.Context, id int64, quantity int) error
	SaveOrder(ctx context.Context, teaID int64, quantity, total int) (int64, error)
}

// Transactor runs fn so that everything done through its Store is saved together or not at all.
type Transactor interface {
	InTx(ctx context.Context, fn func(Store) error) error
}

type Service struct{ tx Transactor }

func NewService(tx Transactor) *Service { return &Service{tx} }

func (s *Service) Place(ctx context.Context, teaID int64, quantity int) (order int64, err error) {
	if quantity < 1 {
		return 0, fmt.Errorf("quantity %d: must be positive", quantity)
	}
	err = s.tx.InTx(ctx, func(store Store) error {
		tea, err := store.Tea(ctx, teaID)
		if err != nil {
			return err
		}
		if err := store.TakeStock(ctx, teaID, quantity); err != nil {
			return err
		}
		total := tea.Price * quantity
		if quantity >= 10 {
			total = total * 90 / 100 // the rule lives here, not in SQL
		}
		order, err = store.SaveOrder(ctx, teaID, quantity, total)
		return err
	})
	return order, err
}
```

Разбор:

- В `Store` три метода: ровно то, что нужно `Place`. Другому пакету понадобятся другие — он объявит свой интерфейс.
- `InTx` получает функцию и даёт ей `Store`, который работает внутри транзакции. Вернула ошибку — отменится всё.
- Скидка записана на Go рядом с остальными правилами.

## Хранение

Файл `orderspg/pg.go`:

```go
// Package orderspg keeps orders in PostgreSQL.
package orderspg

import (
	"context"
	"errors"
	"fmt"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgconn"
	"github.com/jackc/pgx/v5/pgxpool"

	"demo/orders"
)

type querier interface {
	Exec(ctx context.Context, sql string, args ...any) (pgconn.CommandTag, error)
	QueryRow(ctx context.Context, sql string, args ...any) pgx.Row
}

type store struct{ db querier }

func (s store) Tea(ctx context.Context, id int64) (tea orders.Tea, err error) {
	err = s.db.QueryRow(ctx, "SELECT id, name, price, stock FROM tea WHERE id = $1", id).
		Scan(&tea.ID, &tea.Name, &tea.Price, &tea.Stock)
	if errors.Is(err, pgx.ErrNoRows) {
		return tea, orders.ErrNoTea // pgx does not leave this package
	}
	if err != nil {
		return tea, fmt.Errorf("read tea %d: %w", id, err)
	}
	return tea, nil
}

func (s store) TakeStock(ctx context.Context, id int64, quantity int) error {
	tag, err := s.db.Exec(ctx, "UPDATE tea SET stock = stock - $2 WHERE id = $1 AND stock >= $2", id, quantity)
	if err != nil {
		return fmt.Errorf("take stock of tea %d: %w", id, err)
	}
	if tag.RowsAffected() == 0 {
		return orders.ErrSoldOut
	}
	return nil
}

func (s store) SaveOrder(ctx context.Context, teaID int64, quantity, total int) (id int64, err error) {
	err = s.db.QueryRow(ctx, "INSERT INTO tea_order (tea_id, quantity, total) VALUES ($1, $2, $3) RETURNING id",
		teaID, quantity, total).Scan(&id)
	if err != nil {
		return 0, fmt.Errorf("save order: %w", err)
	}
	return id, nil
}

type DB struct{ pool *pgxpool.Pool }

func New(pool *pgxpool.Pool) *DB { return &DB{pool} }

func (d *DB) InTx(ctx context.Context, fn func(orders.Store) error) error {
	return pgx.BeginFunc(ctx, d.pool, func(tx pgx.Tx) error { return fn(store{tx}) })
}
```

Разбор:

- `querier` подходит и транзакции, и пулу: те же методы годятся для чтения без транзакции.
- `pgx.ErrNoRows` превращается в `orders.ErrNoTea`. Сменится драйвер — правила не заметят.
- Остальные ошибки оборачиваются с пояснением: в журнале видно, какой шаг упал.
- Проверка остатка — внутри `UPDATE`: два покупателя не возьмут последнюю пачку.

## Сборка

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5/pgxpool"

	"demo/orders"
	"demo/orderspg"
)

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS tea_order, tea;
		CREATE TABLE tea (id bigint PRIMARY KEY, name text NOT NULL, price int NOT NULL, stock int NOT NULL);
		CREATE TABLE tea_order (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
			tea_id bigint NOT NULL REFERENCES tea, quantity int NOT NULL, total int NOT NULL);
		INSERT INTO tea VALUES (7, 'Sencha', 450, 12)`)
	if err != nil {
		log.Fatal(err)
	}

	service := orders.NewService(orderspg.New(pool))
	for _, request := range []struct {
		tea      int64
		quantity int
	}{{7, 10}, {7, 5}, {8, 1}} {
		id, err := service.Place(ctx, request.tea, request.quantity)
		switch {
		case errors.Is(err, orders.ErrSoldOut), errors.Is(err, orders.ErrNoTea):
			fmt.Println("refused:", err)
		case err != nil:
			log.Fatal(err)
		default:
			var total int
			pool.QueryRow(ctx, "SELECT total FROM tea_order WHERE id = $1", id).Scan(&total)
			fmt.Println("order", id, "total", total)
		}
	}
}
```

```text
order 1 total 4050
refused: not enough stock
refused: no such tea
```

Заказ на 10 пачек получил скидку. На вторые пять не хватило остатка, и заказ не создан. Вызывающий код различает отказы через `errors.Is`, не зная о кодах PostgreSQL.

## Проверка правил без базы

Файл `orders/orders_test.go`:

```go
package orders

import (
	"context"
	"errors"
	"testing"
)

type memory struct {
	teas   map[int64]Tea
	totals []int
}

func (m *memory) InTx(_ context.Context, fn func(Store) error) error { return fn(m) }

func (m *memory) Tea(_ context.Context, id int64) (Tea, error) {
	tea, found := m.teas[id]
	if !found {
		return Tea{}, ErrNoTea
	}
	return tea, nil
}

func (m *memory) TakeStock(_ context.Context, id int64, quantity int) error {
	tea := m.teas[id]
	if tea.Stock < quantity {
		return ErrSoldOut
	}
	tea.Stock -= quantity
	m.teas[id] = tea
	return nil
}

func (m *memory) SaveOrder(_ context.Context, _ int64, _, total int) (int64, error) {
	m.totals = append(m.totals, total)
	return int64(len(m.totals)), nil
}

func TestDiscountFromTenPacks(t *testing.T) {
	for quantity, want := range map[int]int{9: 4050, 10: 4050, 20: 8100} {
		db := &memory{teas: map[int64]Tea{7: {ID: 7, Price: 450, Stock: 100}}}
		if _, err := NewService(db).Place(t.Context(), 7, quantity); err != nil {
			t.Fatal(err)
		}
		if db.totals[0] != want {
			t.Errorf("%d packs cost %d, want %d", quantity, db.totals[0], want)
		}
	}
}

func TestSoldOut(t *testing.T) {
	db := &memory{teas: map[int64]Tea{7: {ID: 7, Price: 450, Stock: 1}}}
	if _, err := NewService(db).Place(t.Context(), 7, 2); !errors.Is(err, ErrSoldOut) {
		t.Errorf("err = %v", err)
	}
	if len(db.totals) != 0 {
		t.Error("the order was saved")
	}
}
```

```text
--- PASS: TestDiscountFromTenPacks (0.00s)
--- PASS: TestSoldOut (0.00s)
PASS
ok  	demo/orders	(cached)
```

Скидка проверена за микросекунды. Подделка не отменяет изменения при ошибке, поэтому откат проверяют на настоящей базе — [модуль 08](../08-testing/basics.ru.md).

## Когда использовать

| Критерий | SQL в обработчике | Хранилище и сервис | ORM-модели повсюду |
|---|---|---|---|
| кода | меньше всего | больше | мало |
| проверить правило | нужна база | подделка | нужна база |
| сменить запрос | искать по обработчикам | один пакет | искать по моделям |
| подходит для | маленьких программ | правил и транзакций | простых таблиц |

## Попробуйте сами

<details>
<summary>Верните ошибку из `Place` после `SaveOrder`.</summary>


Заказ исчезнет, остаток вернётся: транзакция охватывает всю операцию.


</details>

<details>
<summary>Вызовите внутри `InTx` метод хранилища, созданного с пулом, а не переданный `store`.</summary>


Запрос пойдёт по другому соединению, вне транзакции: он не увидит её изменений и не отменится. Поэтому функция получает `Store` параметром.


</details>

## Ошибки новичка

- ❌ Интерфейс на 30 методов рядом с реализацией → ✅ маленький, у потребителя.
- ❌ `Begin` и `Commit` в каждом методе хранилища → ✅ граница в операции.
- ❌ `pgx.Tx` в подписи сервиса → ✅ `Store` внутри `InTx`.
- ❌ Слои «на будущее» для трёх запросов → ✅ функции.

## Итоги

- Зависимость направлена от хранения к правилам.
- Транзакция принадлежит операции.
- Ошибки переводятся на границе пакета.

**Дальше:** один и тот же чай читают тысячу раз в минуту. Как не спрашивать базу каждый раз — [модуль 11](../11-redis-and-caching/overview.ru.md).

## Связанные материалы

- [Транзакции](../04-transactions/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Хранилища в Rust](../../../rust-databases/modules/07-repositories/overview.ru.md)
- [Проектирование программ](../../../software-design/overview.ru.md)

## Источники

- [Go Code Review Comments: Interfaces](https://go.dev/wiki/CodeReviewComments#interfaces)
- [pgx: BeginFunc](https://pkg.go.dev/github.com/jackc/pgx/v5#BeginFunc)
