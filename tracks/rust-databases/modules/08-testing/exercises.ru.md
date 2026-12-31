---
title: "Упражнения: 08 · Тестирование кода с базой"
lang: ru
track: rust-databases
kind: module
doc: exercises
slug: 08-testing
part: 2
tags: [rust, sqlx, testing, integration-tests, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 08 · Тестирование кода с базой

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Проверьте ограничение

**Задача:** докажите, что база не примет отрицательный остаток.

<details>
<summary>Решение</summary>


```rust
#[sqlx::test(fixtures("products"))]
async fn stock_cannot_be_negative(pool: PgPool) {
    let error = sqlx::query("UPDATE products SET stock = -1").execute(&pool).await.unwrap_err();
    assert!(error.as_database_error().unwrap().is_check_violation());
}
```


</details>

## 2. Тест с гарантированной гонкой

**Задача:** проверка с двадцатью покупателями вероятностная. Сделайте порядок определённым.

<details>
<summary>Подсказка</summary>


Две транзакции в одном тесте, шаги которых вы чередуете сами.


</details>

<details>
<summary>Решение</summary>


```rust
let mut first = pool.begin().await?;
let mut second = pool.begin().await?;
let a = read_stock(&mut first).await?;
let b = read_stock(&mut second).await?; // both saw the same value
write_stock(&mut first, a - 1).await?;
first.commit().await?;
write_stock(&mut second, b - 1).await?;
second.commit().await?;
assert_eq!(read_stock(&mut *pool.acquire().await?).await?, a - 1); // one sale is lost
```


</details>

## 3. Медленный набор

**Задача:** 800 тестов идут 9 минут, из них 600 проверяют скидки через базу. Что предложить?

<details>
<summary>Решение</summary>


Вынести расчёт скидок в чистые функции и проверять без базы: это секунды. Оставить несколько тестов, что сценарий передаёт в расчёт верные данные. Для остальных 200 — база-шаблон и `tmpfs`.


</details>
