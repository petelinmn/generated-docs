---
title: "05 · Данные и outbox: продвинутая теория"
lang: ru
track: go-microservices
kind: module
doc: advanced
slug: 05-data-and-outbox
part: 2
tags: [go, microservices, outbox-pattern, idempotency, postgresql]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 05 · Данные и outbox: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Несколько отправителей

У сервиса три копии, и в каждой работает отправитель. Мешают ли они друг другу?

`main.go`:

```go
package main

import (
	"context"
	"fmt"
	"log"
	"sync"
	"time"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx := context.Background()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if _, err := db.Exec(ctx, `CREATE TABLE outbox (id bigint PRIMARY KEY, sent_by text);
		INSERT INTO outbox SELECT n FROM generate_series(1, 6) AS n`); err != nil {
		log.Fatal(err)
	}

	relay := func(name string) {
		err := pgx.BeginFunc(ctx, db, func(tx pgx.Tx) error {
			rows, err := tx.Query(ctx, `SELECT id FROM outbox WHERE sent_by IS NULL ORDER BY id LIMIT 3 FOR UPDATE SKIP LOCKED`)
			if err != nil {
				return err
			}
			ids, err := pgx.CollectRows(rows, pgx.RowTo[int64])
			if err != nil {
				return err
			}
			time.Sleep(200 * time.Millisecond) // sending
			_, err = tx.Exec(ctx, `UPDATE outbox SET sent_by = $1 WHERE id = ANY($2)`, name, ids)
			return err
		})
		if err != nil {
			log.Print(err)
		}
	}
	var wg sync.WaitGroup
	wg.Go(func() { relay("first") })
	wg.Go(func() { time.Sleep(50 * time.Millisecond); relay("second") })
	wg.Wait()

	rows, _ := db.Query(ctx, `SELECT sent_by || ': ' || string_agg(id::text, ' ' ORDER BY id) FROM outbox GROUP BY sent_by ORDER BY 1`)
	lines, err := pgx.CollectRows(rows, pgx.RowTo[string])
	fmt.Println(lines, err)
}
```

```text
[first: 1 2 3 second: 4 5 6] <nil>
```

Первый взял 1–3 и держит их; второй не стал ждать и взял 4–6. Но **порядок** между копиями пропал: 4 может уйти раньше 1. Если порядок важен, есть два пути:

- один работающий отправитель — блокировка `pg_try_advisory_lock`;
- деление по ключу: копия берёт строки, где `hash(order_id) % N` её.

## Ключ идемпотентности для запросов

Повторяется не только событие, но и HTTP-запрос: покупатель нажал «Оплатить» дважды. Разберём `Pay` из [обзора](overview.ru.md):

- Клиент создаёт ключ **один раз** на намерение и шлёт тот же при повторе.
- Вставка ключа и платёж — в одной транзакции. Два одновременных запроса: второй подождёт на вставке и увидит готовый ответ.
- Тот же ключ с другой суммой — ошибка клиента, а не повтор.
- Ответ сохраняется целиком: повтор получает то же, что первый.

Если работа — это вызов банка, в транзакцию его не поместить. Тогда ключ передают и банку.

## Данные соседа

Сервису заказов нужны названия товаров, а они в каталоге.

| Способ | Свежесть | Если каталог лежит |
|---|---|---|
| спросить при каждом заказе | полная | заказы стоят |
| хранить копию и обновлять по событиям | отстаёт на секунды | работают |
| записать в сам заказ | цена на момент покупки | работают |

Название и цену заказ хранит сам: завтра они изменятся, а чек — нет.

## Запрос по данным нескольких сервисов

«Заказы покупателя с названиями и статусом доставки» одним `JOIN` не получить. Для экрана собирают ответы в шлюзе. Для отчёта держат отдельное хранилище, которое наполняется событиями, — [CQRS](../../../microservices/modules/04-data-management/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| общая база на всех | ни одну таблицу не изменить | своя у каждого |
| большая порция в отправителе | долгая транзакция, блокировки | 50–200 строк |
| нет индекса по неотправленным | перебор всей таблицы | частичный индекс |
| ключ создаёт сервер | повтор не узнать | ключ создаёт клиент |
| ключи хранятся вечно | таблица растёт | срок, обычно сутки или больше |

## Связанные материалы

- [Брокеры сообщений](../04-messaging/overview.ru.md)
- [Саги](../06-sagas/overview.ru.md)
- [Управление данными в микросервисах](../../../microservices/modules/04-data-management/overview.ru.md)
- [Транзакции в Go](../../../go-databases/modules/04-transactions/overview.ru.md)

## Источники

- [PostgreSQL: advisory locks](https://www.postgresql.org/docs/17/explicit-locking.html#ADVISORY-LOCKS)
- [Idempotent consumer](https://microservices.io/patterns/communication-style/idempotent-consumer.html)
- [Stripe: idempotent requests](https://docs.stripe.com/api/idempotent_requests)
