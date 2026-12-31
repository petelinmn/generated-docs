---
title: "10 · Слой доступа к данным: продвинутая теория"
lang: ru
track: go-databases
kind: module
doc: advanced
slug: 10-design
part: 3
tags: [go, repository-pattern, transactions, outbox, clean-architecture]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · Слой доступа к данным: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Сообщение, которое не теряется

После заказа нужно известить склад. Отправить до `COMMIT` — заказ может отмениться, а склад уже собирает. После `COMMIT` — программа может упасть между двумя шагами. **Исходящий ящик** (transactional outbox) сохраняет сообщение в той же транзакции, а отправляет его отдельная задача:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

func place(ctx context.Context, pool *pgxpool.Pool, customer string, broken bool) error {
	return pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		var id int64
		if err := tx.QueryRow(ctx, "INSERT INTO purchase (customer) VALUES ($1) RETURNING id", customer).Scan(&id); err != nil {
			return err
		}
		_, err := tx.Exec(ctx, "INSERT INTO outbox (topic, body) VALUES ('order.placed', jsonb_build_object('id', $1::bigint, 'customer', $2::text))",
			id, customer)
		if err != nil {
			return err
		}
		if broken {
			return errors.New("payment refused") // neither the order nor the message remains
		}
		return nil
	})
}

// relay sends messages in order and marks them; several copies do not take the same row.
func relay(ctx context.Context, pool *pgxpool.Pool, send func(topic, body string) error) (sent int, err error) {
	err = pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		rows, _ := tx.Query(ctx, `
			SELECT id, topic, body::text FROM outbox WHERE sent_at IS NULL
			ORDER BY id LIMIT 100 FOR UPDATE SKIP LOCKED`)
		type message struct {
			ID          int64
			Topic, Body string
		}
		messages, err := pgx.CollectRows(rows, pgx.RowToStructByPos[message])
		if err != nil {
			return err
		}
		for _, m := range messages {
			if err := send(m.Topic, m.Body); err != nil {
				return err
			}
			if _, err := tx.Exec(ctx, "UPDATE outbox SET sent_at = now() WHERE id = $1", m.ID); err != nil {
				return err
			}
			sent++
		}
		return nil
	})
	return sent, err
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS purchase, outbox;
		CREATE TABLE purchase (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, customer text NOT NULL);
		CREATE TABLE outbox (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
			topic text NOT NULL, body jsonb NOT NULL, sent_at timestamptz)`)
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println(place(ctx, pool, "anna", false))
	fmt.Println(place(ctx, pool, "boris", true))
	show := func(topic, body string) error { fmt.Println("sent", topic, body); return nil }
	fmt.Println(relay(ctx, pool, show))
	fmt.Println(relay(ctx, pool, show))
}
```

```text
<nil>
payment refused
sent order.placed {"id": 1, "customer": "anna"}
1 <nil>
0 <nil>
```

- Заказ Бориса отменён, и его сообщения нет.
- `SKIP LOCKED` позволяет нескольким копиям брать разные строки.
- Если программа упадёт после отправки, но до отметки, сообщение уйдёт дважды: доставка «хотя бы один раз». Получатель отличает повтор по номеру.
- Транзакция открыта, пока идёт отправка: берите небольшие порции и ставьте срок.

## Чтение не через хранилище

Страница «заказы с именем покупателя и суммой» не похожа на объект `Order`. Не собирайте её из трёх хранилищ: напишите один запрос и отдельную структуру для чтения. Правила нужны там, где меняют данные.

## Фильтры

```go
query := "SELECT id, name, price FROM tea WHERE true"
args := pgx.NamedArgs{}
if f.MaxPrice > 0 {
	query += " AND price <= @max_price"
	args["max_price"] = f.MaxPrice
}
if f.Name != "" {
	query += " AND name ILIKE '%' || @name || '%'"
	args["name"] = f.Name
}
```

Значения — только параметрами. Имя столбца для сортировки параметром не передать: выбирайте его из разрешённого списка.

## Связанные материалы

- [Транзакции](../04-transactions/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Хранилища в Rust](../../../rust-databases/modules/07-repositories/overview.ru.md)
- [Проектирование программ](../../../software-design/overview.ru.md)

## Источники

- [Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
- [PostgreSQL: SKIP LOCKED](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
