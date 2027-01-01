---
title: "05 · Данные и outbox: базовая теория"
lang: ru
track: go-microservices
kind: module
doc: basics
slug: 05-data-and-outbox
part: 2
tags: [go, microservices, outbox-pattern, idempotency, postgresql]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 05 · Данные и outbox: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [брокеры сообщений](../04-messaging/overview.ru.md), [pgx](../../../go-databases/modules/02-pgx/overview.ru.md), [транзакции в Go](../../../go-databases/modules/04-transactions/overview.ru.md) · **Время:** ~60 мин

## О чём этот модуль

Сервис заказов сохранил заказ и упал, не успев отправить событие: склад ничего не узнал, покупатель ждёт. Если поменять порядок — событие ушло, а заказ не сохранился: склад отложил чай для никого. К концу модуля читатель умеет:

- писать заказ и событие одной транзакцией;
- отправлять накопленные события;
- обрабатывать событие один раз, сколько бы раз оно ни пришло.

## Модель: исходящая почта в конторе

Секретарь вписывает сделку в книгу и тут же кладёт письмо в лоток «Исходящие» на том же столе. Это одно движение: либо сделано всё, либо ничего. Курьер приходит по своему расписанию, забирает письма и отмечает отправленные. Заболел курьер — письма лежат, но не пропадают.

```mermaid
flowchart LR
  subgraph DB1["база orders"]
    O["orders"]
    X["outbox"]
  end
  A["CreateOrder"] -->|одна транзакция| O
  A --> X
  X --> R["отправитель"] --> B[("брокер")]
  B --> H["склад"]
  subgraph DB2["база stock"]
    P["processed"]
    S["stock"]
  end
  H -->|одна транзакция| P
  H --> S
```

**Почему не транзакция на обе системы?** База и брокер не умеют фиксировать вместе, а протокол двухфазной фиксации останавливает обе, когда одна молчит.

## Подготовка

База запущена командой из [обзора](overview.ru.md). Пакеты:

```text
go mod init shop
go get github.com/jackc/pgx/v5 github.com/jackc/pgx/v5/pgxpool
```

В уроке обе стороны живут в одной базе, чтобы всё запустить одной программой. В жизни `processed` и `stock` — в базе склада.

`schema.sql`:

```sql
CREATE TABLE orders (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sku  text   NOT NULL,
    count int   NOT NULL CHECK (count > 0)
);
CREATE TABLE outbox (
    id      bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    subject text  NOT NULL,
    body    jsonb NOT NULL,
    sent_at timestamptz
);
CREATE INDEX outbox_waiting ON outbox (id) WHERE sent_at IS NULL;
CREATE TABLE processed (
    consumer text NOT NULL,
    event_id bigint NOT NULL,
    PRIMARY KEY (consumer, event_id)
);
CREATE TABLE stock (sku text PRIMARY KEY, left_count int NOT NULL);
```

## Заказ и письмо вместе

`orders.go`:

```go
package main

import (
	"context"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

type OrderCreated struct {
	ID    int64  `json:"id"`
	SKU   string `json:"sku"`
	Count int    `json:"count"`
}

func CreateOrder(ctx context.Context, db *pgxpool.Pool, sku string, count int) (int64, error) {
	event := OrderCreated{SKU: sku, Count: count}
	err := pgx.BeginFunc(ctx, db, func(tx pgx.Tx) error {
		err := tx.QueryRow(ctx, `INSERT INTO orders (sku, count) VALUES ($1, $2) RETURNING id`, sku, count).Scan(&event.ID)
		if err != nil {
			return err
		}
		_, err = tx.Exec(ctx, `INSERT INTO outbox (subject, body) VALUES ('orders.created', $1)`, event)
		return err
	})
	return event.ID, err
}
```

`pgx.BeginFunc` фиксирует транзакцию, если функция вернула `nil`, и откатывает при ошибке. Появился заказ — есть и письмо.

## Отправитель

`relay.go`:

```go
package main

import (
	"context"
	"fmt"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

type Message struct {
	ID      int64
	Subject string
	Body    []byte
}

type Publish func(ctx context.Context, m Message) error

// RelayOnce sends one portion of waiting messages and reports how many were sent.
func RelayOnce(ctx context.Context, db *pgxpool.Pool, publish Publish, limit int) (int, error) {
	sent := 0
	err := pgx.BeginFunc(ctx, db, func(tx pgx.Tx) error {
		rows, err := tx.Query(ctx, `SELECT id, subject, body FROM outbox WHERE sent_at IS NULL
			ORDER BY id LIMIT $1 FOR UPDATE SKIP LOCKED`, limit)
		if err != nil {
			return err
		}
		messages, err := pgx.CollectRows(rows, pgx.RowToStructByPos[Message])
		if err != nil {
			return err
		}
		for _, m := range messages {
			if err := publish(ctx, m); err != nil {
				return fmt.Errorf("message %d: %w", m.ID, err)
			}
			if _, err := tx.Exec(ctx, `UPDATE outbox SET sent_at = now() WHERE id = $1`, m.ID); err != nil {
				return err
			}
		}
		sent = len(messages)
		return nil
	})
	return sent, err
}
```

- Берёт неотправленные по порядку, публикует, отмечает.
- `FOR UPDATE SKIP LOCKED`: вторая копия сервиса возьмёт другие строки.
- Публикация не удалась — транзакция откатилась, строка останется в очереди.

## Получатель

`inbox.go`:

```go
package main

import (
	"context"
	"encoding/json"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

// HandleCreated takes the goods from the warehouse once, however many times the message comes.
func HandleCreated(ctx context.Context, db *pgxpool.Pool, m Message) (repeated bool, err error) {
	var event OrderCreated
	if err := json.Unmarshal(m.Body, &event); err != nil {
		return false, err
	}
	err = pgx.BeginFunc(ctx, db, func(tx pgx.Tx) error {
		tag, err := tx.Exec(ctx, `INSERT INTO processed (consumer, event_id) VALUES ('stock', $1)
			ON CONFLICT DO NOTHING`, m.ID)
		if err != nil {
			return err
		}
		if tag.RowsAffected() == 0 {
			repeated = true
			return nil
		}
		_, err = tx.Exec(ctx, `UPDATE stock SET left_count = left_count - $1 WHERE sku = $2`, event.Count, event.SKU)
		return err
	})
	return repeated, err
}
```

Номер события и уменьшение остатка — одна транзакция. Повтор наткнётся на занятый ключ и ничего не сделает. Эта таблица — **inbox**.

## Всё вместе

`main.go`:

```go
package main

import (
	"context"
	_ "embed"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5/pgxpool"
)

//go:embed schema.sql
var schema string

func main() {
	ctx := context.Background()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if _, err := db.Exec(ctx, schema+`INSERT INTO stock VALUES ('sencha', 10);`); err != nil {
		log.Fatal(err)
	}

	fmt.Println(CreateOrder(ctx, db, "sencha", 2))
	_, err = CreateOrder(ctx, db, "sencha", 0)
	fmt.Println("refused:", err != nil)

	attempt := 0
	publish := func(ctx context.Context, m Message) error { // stands for the broker
		attempt++
		if attempt == 1 {
			return errors.New("the broker is unavailable")
		}
		repeated, err := HandleCreated(ctx, db, m)
		fmt.Printf("delivered %s %s, repeated: %t\n", m.Subject, m.Body, repeated)
		if attempt == 2 {
			return errors.New("the answer of the broker was lost")
		}
		return err
	}
	for range 4 {
		sent, err := RelayOnce(ctx, db, publish, 10)
		fmt.Println("sent", sent, "error:", err)
	}
	var left int
	db.QueryRow(ctx, `SELECT left_count FROM stock`).Scan(&left)
	fmt.Println("left:", left)
}
```

```text
1 <nil>
refused: true
sent 0 error: message 1: the broker is unavailable
delivered orders.created {"id": 1, "sku": "sencha", "count": 2}, repeated: false
sent 0 error: message 1: the answer of the broker was lost
delivered orders.created {"id": 1, "sku": "sencha", "count": 2}, repeated: true
sent 1 error: <nil>
sent 0 error: <nil>
left: 8
```

Разбор по строкам:

1. Заказ создан; заказ на 0 пачек отклонён целиком, письма от него нет.
2. Брокер недоступен — ничего не потеряно.
3. Сообщение доставлено, но ответ брокера пропал. Отправитель считает, что не вышло.
4. Он отправляет снова; получатель видит повтор: `repeated: true`.
5. Остаток 8, а не 6: чай списан один раз.

## Когда использовать

| Способ | Потеря | Повтор | Сложность |
|---|---|---|---|
| сохранить, затем опубликовать | возможна | нет | малая |
| опубликовать, затем сохранить | событие о несуществующем | — | малая |
| **outbox** | нет | да | таблица и отправитель |
| чтение журнала базы (CDC) | нет | да | отдельная система |

**Не подходит:** если события и база — одно и то же хранилище или если потеря безобидна.

## Попробуйте сами

<details>
<summary>Вынесите `INSERT INTO outbox` за пределы транзакции и бросьте ошибку между ними.</summary>


Заказ останется без письма — ровно та беда, с которой начался модуль.


</details>

<details>
<summary>Удалите строку с `processed`.</summary>


Остаток станет 6: повтор спишет чай второй раз.


</details>

## Ошибки новичка

- ❌ `Publish` внутри транзакции → ✅ только запись в outbox.
- ❌ Читать таблицу соседа → ✅ его API или события.
- ❌ Узнавать повтор в памяти → ✅ в той же транзакции базы.
- ❌ Номер события придумывать при каждой отправке → ✅ один раз при записи.

## Итоги

- Одна транзакция на данные и письмо.
- Отправитель даёт «хотя бы один раз».
- Inbox превращает это в один результат.

**Дальше:** заказ проходит через три сервиса, и третий отказал — [модуль 06](../06-sagas/overview.ru.md).

## Связанные материалы

- [Брокеры сообщений](../04-messaging/overview.ru.md)
- [Саги](../06-sagas/overview.ru.md)
- [Управление данными в микросервисах](../../../microservices/modules/04-data-management/overview.ru.md)
- [Транзакции в Go](../../../go-databases/modules/04-transactions/overview.ru.md)

## Источники

- [Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
- [PostgreSQL: SELECT … SKIP LOCKED](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [pgx](https://pkg.go.dev/github.com/jackc/pgx/v5)
