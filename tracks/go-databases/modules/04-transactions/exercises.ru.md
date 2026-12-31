---
title: "Упражнения: 04 · Транзакции"
lang: ru
track: go-databases
kind: module
doc: exercises
slug: 04-transactions
part: 1
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 04 · Транзакции

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Перевод баллов

**Задача:** переведите баллы между покупателями так, чтобы баланс не стал отрицательным и не было взаимных блокировок.

<details>
<summary>Подсказка</summary>


Обновляйте строки в порядке возрастания идентификатора.


</details>

<details>
<summary>Решение</summary>


```go
return pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
	_, err := tx.Exec(ctx,
		"SELECT 1 FROM account WHERE id = ANY($1) ORDER BY id FOR UPDATE", []int{from, to})
	if err != nil {
		return err
	}
	tag, err := tx.Exec(ctx,
		"UPDATE account SET points = points - $2 WHERE id = $1 AND points >= $2", from, amount)
	if err != nil {
		return err
	}
	if tag.RowsAffected() == 0 {
		return ErrNotEnough
	}
	_, err = tx.Exec(ctx, "UPDATE account SET points = points + $2 WHERE id = $1", to, amount)
	return err
})
```


</details>

## 2. Идемпотентный заказ

**Задача:** повторный запрос клиента не должен создать второй заказ.

<details>
<summary>Решение</summary>


Добавьте столбец `request_id text UNIQUE` и вставляйте с `ON CONFLICT (request_id) DO NOTHING`. Если `RowsAffected` равно 0, заказ уже есть: не списывайте остаток и верните прежний результат.


</details>

## 3. Повтор с паузой

**Задача:** добавьте в `inTx` паузу между попытками с учётом отмены контекста.

<details>
<summary>Решение</summary>


```go
select {
case <-ctx.Done():
	return ctx.Err()
case <-time.After(time.Duration(rand.IntN(10<<min(attempt, 6))) * time.Millisecond):
}
```


</details>
