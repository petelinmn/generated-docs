---
title: "05 · Данные и outbox"
lang: ru
track: go-microservices
kind: module
doc: overview
slug: 05-data-and-outbox
part: 2
levels: [1, 2, 3, 4]
tags: [go, microservices, outbox-pattern, idempotency, postgresql]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 05 · Данные и outbox

🌐 **Русский** · [English](overview.en.md)

> Сохранить заказ и сообщить о нём — два дела в двух системах. Outbox превращает их в одно: письмо кладут в ту же базу, что и заказ.

## Коротко

Модуль о том, как сервису владеть своими данными, надёжно сообщать об изменениях и не сделать одно и то же дважды.

## Ключевые идеи

- У каждого сервиса своя база; чужую он не читает.
- Заказ и событие пишутся одной транзакцией.
- Отдельная работа — отправитель — переносит события в брокер.
- Получатель запоминает номера обработанных событий.
- Вместе это даёт «результат ровно один раз», хотя сообщения повторяются.

## Минимальный пример

Понадобится база: `docker run --name learn-pg -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=shop -p 127.0.0.1:5432:5432 -d postgres:17-alpine`.

`main.go`:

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

var ErrDifferentRequest = errors.New("the key was used for another request")

// Pay returns the saved answer if this key was already seen.
func Pay(ctx context.Context, db *pgxpool.Pool, key string, amount int) (answer string, err error) {
	err = pgx.BeginFunc(ctx, db, func(tx pgx.Tx) error {
		tag, err := tx.Exec(ctx, `INSERT INTO requests (key, amount) VALUES ($1, $2) ON CONFLICT DO NOTHING`, key, amount)
		if err != nil {
			return err
		}
		if tag.RowsAffected() == 0 {
			var before int
			var saved string
			if err := tx.QueryRow(ctx, `SELECT amount, answer FROM requests WHERE key = $1`, key).Scan(&before, &saved); err != nil {
				return err
			}
			if before != amount {
				return ErrDifferentRequest
			}
			answer = saved
			return nil
		}
		answer = fmt.Sprintf("payment of %d accepted", amount)
		_, err = tx.Exec(ctx, `UPDATE requests SET answer = $2 WHERE key = $1`, key, answer)
		return err
	})
	return answer, err
}

func main() {
	ctx := context.Background()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if _, err := db.Exec(ctx, `CREATE TABLE requests (key text PRIMARY KEY, amount int NOT NULL, answer text NOT NULL DEFAULT '')`); err != nil {
		log.Fatal(err)
	}
	fmt.Println(Pay(ctx, db, "a1", 900))
	fmt.Println(Pay(ctx, db, "a1", 900)) // the client did not get the answer and repeats
	answer, err := Pay(ctx, db, "a1", 500)
	fmt.Printf("%q %v\n", answer, err)
	var count int
	db.QueryRow(ctx, `SELECT count(*) FROM requests`).Scan(&count)
	fmt.Println("payments:", count)
}
```

```text
payment of 900 accepted <nil>
payment of 900 accepted <nil>
"" the key was used for another request
payments: 1
```

Платёж с тем же ключом возвращает прежний ответ и не проводится повторно.

## Когда применять и когда нет

| Ситуация | Что выбрать |
|---|---|
| событие терять нельзя | outbox |
| событие можно потерять (просмотр страницы) | публикация напрямую |
| сосед вызывается сразу и ответ нужен | [gRPC](../02-grpc/overview.ru.md) и ключ идемпотентности |
| несколько сервисов должны сделать или не сделать | сага |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | двойная запись, outbox, обработка один раз |
| [2. Продвинутая теория](advanced.ru.md) | несколько отправителей, ключ идемпотентности |
| [3. Экспертная теория](expert.ru.md) | CDC, порядок, уведомления, чистка, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-microservices 05-data-and-outbox level 5` |
| 6. Тесты | пока не создан — `/learn go-microservices 05-data-and-outbox level 6` |

## Связанные материалы

- [Брокеры сообщений](../04-messaging/overview.ru.md)
- [Саги](../06-sagas/overview.ru.md)
- [Управление данными в микросервисах](../../../microservices/modules/04-data-management/overview.ru.md)
- [Транзакции в Go](../../../go-databases/modules/04-transactions/overview.ru.md)
