---
title: "Упражнения: 11 · Надёжность"
lang: ru
track: rust-databases
kind: module
doc: exercises
slug: 11-reliability
part: 3
tags: [rust, sqlx, resilience, timeout, retry, idempotency, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 11 · Надёжность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Другая сумма

**Задача:** пусть `pay` возвращает ошибку, если ключ уже использован с другой суммой.

<details>
<summary>Решение</summary>


```rust
let (id, saved): (i64, i32) =
    sqlx::query_as("SELECT id, amount FROM payments WHERE key = $1").bind(key).fetch_one(pool).await?;
if saved != amount {
    return Err(PayError::KeyReused);
}
Ok((id, false))
```


</details>

## 2. Повторы в очереди

**Задача:** задача может завершиться ошибкой. Добавьте число попыток и растущую паузу, а после пяти неудач — отложите её для разбора.

<details>
<summary>Подсказка</summary>


Столбцы `attempts` и `run_at` уже подсказывают решение.


</details>

<details>
<summary>Решение</summary>


```sql
UPDATE jobs
SET attempts = attempts + 1,
    run_at = now() + (interval '10 seconds' * 2 ^ attempts),
    failed = attempts + 1 >= 5
WHERE id = $1;
```

Выборка берёт строки с `NOT failed AND run_at <= now()`. Неудачные задачи видны администратору.


</details>

## 3. Рассчитайте пределы

**Задача:** веб-запрос обязан ответить за 1 с и делает два запроса к базе. Предложите `acquire_timeout`, `statement_timeout` и таймаут Tokio.

<details>
<summary>Решение</summary>


Например: `acquire_timeout` 200 мс, `statement_timeout` 300 мс, общий таймаут запроса 950 мс: 200 + 300 + 300 = 800 мс и запас. Соединение берут одно на оба запроса.


</details>
