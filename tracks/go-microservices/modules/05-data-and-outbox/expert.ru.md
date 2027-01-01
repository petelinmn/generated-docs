---
title: "05 · Данные и outbox: экспертная теория"
lang: ru
track: go-microservices
kind: module
doc: expert
slug: 05-data-and-outbox
part: 2
tags: [go, microservices, outbox-pattern, idempotency, postgresql]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 05 · Данные и outbox: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Не опрашивать впустую

Отправитель спрашивает базу раз в секунду: задержка до секунды и тысячи пустых запросов. PostgreSQL умеет звать сам:

`main.go`:

```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
	defer cancel()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	listener, err := db.Acquire(ctx) // a connection of its own
	if err != nil {
		log.Fatal(err)
	}
	defer listener.Release()
	if _, err := listener.Exec(ctx, `LISTEN outbox`); err != nil {
		log.Fatal(err)
	}

	go func() {
		time.Sleep(100 * time.Millisecond)
		db.Exec(ctx, `SELECT pg_notify('outbox', '')`) // in the transaction that adds a row
	}()

	wait := func(limit time.Duration) string {
		waitCtx, cancel := context.WithTimeout(ctx, limit)
		defer cancel()
		if _, err := listener.Conn().WaitForNotification(waitCtx); err != nil {
			return "nobody called, checking by the clock"
		}
		return "called: there is a new row"
	}
	fmt.Println(wait(2 * time.Second))
	fmt.Println(wait(300 * time.Millisecond))
}
```

```text
called: there is a new row
nobody called, checking by the clock
```

`NOTIFY` не хранится: если слушателя не было, зов пропал. Поэтому опрос остаётся, но редкий — как во второй строке. `LISTEN` требует своего соединения и не работает через PgBouncer в режиме транзакций.

## CDC вместо отправителя

Debezium читает журнал базы (WAL) и сам отправляет строки outbox в Kafka. Своего отправителя писать не надо, задержка меньше, порядок — как в журнале. Взамен — Kafka Connect и слот репликации: остановился Debezium — журнал копится и заполняет диск. Оправдано, когда сервисов много.

Читать через CDC **обычные** таблицы соблазнительно, но тогда внутренняя схема становится контрактом. Outbox — граница: в нём только то, что обещано.

## Порядок по номеру обманчив

Номера `IDENTITY` выдаются до фиксации. Транзакция с номером 5 может завершиться раньше, чем с номером 4. Отправитель увидит 5, отправит, и только потом появится 4. Поэтому:

- нельзя помнить «отправлено до номера N» и брать больше: четвёртое потеряется; отмечают каждую строку;
- порядок внутри заказа держится, потому что его события пишут последовательно, под блокировкой строки заказа.

## Чистка

`main.go`:

```go
package main

import (
	"context"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5/pgxpool"
)

const cleanup = `
WITH old AS (
    SELECT id FROM outbox WHERE sent_at < now() - interval '7 days' ORDER BY id LIMIT $1 FOR UPDATE SKIP LOCKED
)
DELETE FROM outbox USING old WHERE outbox.id = old.id`

func main() {
	ctx := context.Background()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if _, err := db.Exec(ctx, `CREATE TABLE outbox (id bigint PRIMARY KEY, sent_at timestamptz);
		INSERT INTO outbox SELECT n, now() - interval '8 days' FROM generate_series(1, 2500) AS n;
		INSERT INTO outbox VALUES (9001, now()), (9002, NULL)`); err != nil {
		log.Fatal(err)
	}
	for {
		tag, err := db.Exec(ctx, cleanup, 1000)
		if err != nil {
			log.Fatal(err)
		}
		fmt.Println("deleted", tag.RowsAffected())
		if tag.RowsAffected() < 1000 {
			break
		}
	}
	var left int
	db.QueryRow(ctx, `SELECT count(*) FROM outbox`).Scan(&left)
	fmt.Println("left", left)
}
```

```text
deleted 1000
deleted 1000
deleted 500
left 2
```

Удаление порциями не держит блокировки долго. При больших объёмах таблицу делят по дням (partitioning) и отбрасывают старый день целиком. Таблицу `processed` чистят так же, но не раньше, чем пройдёт срок, в который повтор ещё возможен: срок хранения в брокере плюс запас.

## Двойная запись в Redis и поиск

Кэш и поисковый индекс — тоже вторая система. «Записал в базу, затем в индекс» однажды разойдётся. Тот же outbox: событие → обработчик обновляет индекс. Полезна и сверка раз в сутки: она находит расхождения, которых быть не должно.

## Справочник гарантий

| Звено | Потеря | Повтор | Чем закрыто |
|---|---|---|---|
| запрос → база | ответ потерян | клиент повторит | ключ идемпотентности |
| база → брокер | нет | да | outbox |
| брокер → обработчик | нет | да | подтверждение после работы |
| обработчик → база | нет | нет | inbox в той же транзакции |
| обработчик → чужой API | нет | да | ключ у чужого API |

## Подвохи

- **Письмо и e-mail:** отправку почты не откатить. Повтор отправит второе письмо — либо смиряются, либо ключ у почтового сервиса.
- **`ON CONFLICT DO NOTHING`** при занятом ключе ждёт чужую транзакцию: долгая работа внутри задержит повторы.
- **`SKIP LOCKED` и откат:** строка снова видна всем; ядовитое сообщение остановит порцию. Считайте попытки и откладывайте.
- **Публикация внутри транзакции отправителя** держит соединение, пока брокер думает: нужен срок.
- **Часы:** `created_at` не заменит порядок.

## Вопросы с собеседований

<details>
<summary>Какую задачу решает outbox?</summary>


Двойную запись: изменение базы и событие фиксируются вместе.


</details>

<details>
<summary>Почему outbox даёт повторы?</summary>


Отправитель может упасть после публикации, но до отметки.


</details>

<details>
<summary>Что такое inbox?</summary>


Таблица обработанных номеров, которую пишут в одной транзакции с результатом.


</details>

<details>
<summary>Почему не двухфазная фиксация?</summary>


Участники блокируются, пока молчит один; брокеры её обычно не поддерживают.


</details>

<details>
<summary>Чем CDC лучше опроса и чем хуже?</summary>


Меньше задержка и нагрузка; добавляется система и слот репликации.


</details>

<details>
<summary>Как сохранить порядок при нескольких отправителях?</summary>


Делить по ключу или иметь одного работающего.


</details>

<details>
<summary>Кто создаёт ключ идемпотентности?</summary>


Клиент, один раз на намерение.


</details>

<details>
<summary>Почему нельзя запомнить «последний отправленный номер»?</summary>


Меньший номер может зафиксироваться позже большего.


</details>

<details>
<summary>Можно ли читать чужую базу «только для отчёта»?</summary>


Нет: схема станет контрактом. События или отдельный API.


</details>

<details>
<summary>Когда чистить `processed`?</summary>


Когда повтор уже невозможен: срок хранения сообщений плюс запас.


</details>

## Чек-лист code review

- В транзакции нет сетевых вызовов, кроме outbox-отправителя со сроком.
- Событие содержит постоянный номер.
- Обработчик узнаёт повтор в той же транзакции.
- Порции малы, индекс частичный.
- Есть чистка и оповещение по возрасту неотправленного.
- Сервис не читает чужих таблиц.

## Связанные материалы

- [Брокеры сообщений](../04-messaging/overview.ru.md)
- [Саги](../06-sagas/overview.ru.md)
- [Управление данными в микросервисах](../../../microservices/modules/04-data-management/overview.ru.md)
- [Транзакции в Go](../../../go-databases/modules/04-transactions/overview.ru.md)

## Источники

- [PostgreSQL: NOTIFY](https://www.postgresql.org/docs/17/sql-notify.html)
- [Debezium: outbox event router](https://debezium.io/documentation/reference/stable/transformations/outbox-event-router.html)
- [PostgreSQL: table partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
