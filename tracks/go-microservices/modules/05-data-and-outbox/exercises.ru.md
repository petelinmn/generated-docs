---
title: "Упражнения: 05 · Данные и outbox"
lang: ru
track: go-microservices
kind: module
doc: exercises
slug: 05-data-and-outbox
part: 2
tags: [go, microservices, outbox-pattern, idempotency, postgresql]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 05 · Данные и outbox

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Чистка outbox

**Задача:** удалите отправленное раньше недели назад, не блокируя таблицу надолго и не трогая неотправленное.

<details>
<summary>Подсказка</summary>


`DELETE … USING` с порцией из `WITH`.


</details>

<details>
<summary>Решение</summary>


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

Строка с `sent_at IS NULL` не подходит под условие: сравнение с `NULL` не истинно.


</details>

## 2. Найти гонку

**Задача:** что здесь неверно?

```go
var seen bool
db.QueryRow(ctx, `SELECT EXISTS (SELECT 1 FROM processed WHERE event_id = $1)`, id).Scan(&seen)
if seen {
	return nil
}
if err := decreaseStock(ctx, db, event); err != nil {
	return err
}
_, err := db.Exec(ctx, `INSERT INTO processed (consumer, event_id) VALUES ('stock', $1)`, id)
return err
```

<details>
<summary>Подсказка</summary>


Что, если два экземпляра получили сообщение одновременно? Что, если упасть между запросами?


</details>

<details>
<summary>Решение</summary>

1. Две копии одновременно видят `seen = false` и обе списывают.
2. Падение после списания, но до записи: повтор спишет снова.
3. Ошибка `QueryRow` проигнорирована.

Исправление — как в [базовой теории](basics.ru.md): сначала `INSERT … ON CONFLICT DO NOTHING`, затем списание, всё в одной транзакции.

</details>

## 3. Оплата в чужом банке

**Задача:** обработчик события «заказ создан» вызывает банк и пишет результат. Как не списать деньги дважды?

<details>
<summary>Подсказка</summary>


Вызов банка не поместится в транзакцию.


</details>

<details>
<summary>Решение</summary>

1. Записать намерение: строка `payments(order_id, state='started')`, фиксация.
2. Вызвать банк с ключом `order-1001`: повтор с тем же ключом банк не проведёт.
3. Записать результат и событие в outbox одной транзакцией; подтвердить сообщение.

Упали между 2 и 3 — повтор вызовет банк с тем же ключом и получит прежний ответ. Если банк ключей не поддерживает, перед повтором спрашивают состояние платежа; если и этого нет, нужен ручной разбор «зависших» `started`.

</details>
