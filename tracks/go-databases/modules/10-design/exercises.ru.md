---
title: "Упражнения: 10 · Слой доступа к данным"
lang: ru
track: go-databases
kind: module
doc: exercises
slug: 10-design
part: 3
tags: [go, repository-pattern, transactions, outbox, clean-architecture]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 10 · Слой доступа к данным

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Два редактора

**Задача:** Анна и Борис открыли карточку чая. Анна сохранила цену, затем Борис — название. Не дайте Борису молча стереть цену Анны.

<details>
<summary>Подсказка</summary>


Столбец `version` и условие в `UPDATE`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5/pgxpool"
)

var ErrChanged = errors.New("somebody has changed the tea, read it again")

type Card struct {
	ID, Version int
	Name        string
	Price       int
}

func read(ctx context.Context, pool *pgxpool.Pool, id int) (c Card, err error) {
	err = pool.QueryRow(ctx, "SELECT id, version, name, price FROM card WHERE id = $1", id).
		Scan(&c.ID, &c.Version, &c.Name, &c.Price)
	return c, err
}

func save(ctx context.Context, pool *pgxpool.Pool, c Card) error {
	tag, err := pool.Exec(ctx,
		"UPDATE card SET name = $3, price = $4, version = version + 1 WHERE id = $1 AND version = $2",
		c.ID, c.Version, c.Name, c.Price)
	if err != nil {
		return err
	}
	if tag.RowsAffected() == 0 {
		return ErrChanged
	}
	return nil
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `DROP TABLE IF EXISTS card;
		CREATE TABLE card (id int PRIMARY KEY, version int NOT NULL DEFAULT 1, name text NOT NULL, price int NOT NULL);
		INSERT INTO card (id, name, price) VALUES (7, 'Sencha', 450)`)
	if err != nil {
		log.Fatal(err)
	}
	anna, _ := read(ctx, pool, 7)
	boris, _ := read(ctx, pool, 7)
	anna.Price = 480
	boris.Name = "Sencha Fukamushi"
	fmt.Println("anna:", save(ctx, pool, anna))
	fmt.Println("boris:", save(ctx, pool, boris))
	fmt.Println(read(ctx, pool, 7))
}
```

```text
anna: <nil>
boris: somebody has changed the tea, read it again
{7 2 Sencha 480} <nil>
```

В HTTP то же выражают заголовками `ETag` и `If-Match`, а отказ — кодом 412.


</details>

## 2. Второй потребитель

**Задача:** пакету `reports` нужно читать чаи. Использовать ли `orders.Store`?

<details>
<summary>Решение</summary>


Нет: отчёту не нужны `TakeStock` и `SaveOrder`. Он объявляет свой интерфейс или просто функцию `Teas(ctx) ([]Tea, error)`. `orderspg` или отдельный пакет чтения реализует его; Go проверит соответствие сам.


</details>

## 3. Оплата

**Задача:** добавьте оплату банковской картой, не держа транзакцию во время вызова банка. Что будет, если программа упадёт после ответа банка?

<details>
<summary>Решение</summary>


Первая транзакция: заказ `pending` и номер оплаты. Вызов банка с этим номером как ключом идемпотентности. Вторая транзакция: `paid` или `failed` с возвратом остатка. После падения фоновая задача находит `pending` старше минуты и спрашивает банк о статусе по тому же ключу: деньги не спишутся дважды.


</details>
