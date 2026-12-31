---
title: "Упражнения: 05 · Ошибки и проверка входа"
lang: ru
track: rust-web
kind: module
doc: exercises
slug: 05-errors-and-validation
part: 2
tags: [rust, axum, error-handling, validation, problem-details]
versions: "Rust 1.101, axum 0.8, garde 0.23"
status: draft
updated: 2026-12-31
---

# Упражнения: 05 · Ошибки и проверка входа

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Занятое имя

**Задача:** превратите нарушение уникальности из sqlx в ответ 409, а остальные ошибки базы — в 500.

<details>
<summary>Подсказка</summary>


У `DatabaseError` есть `is_unique_violation()`.


</details>

<details>
<summary>Решение</summary>


```rust
impl From<sqlx::Error> for AppError {
    fn from(error: sqlx::Error) -> Self {
        match &error {
            sqlx::Error::Database(db) if db.is_unique_violation() => AppError::NameTaken,
            sqlx::Error::RowNotFound => AppError::NoSuchTea,
            _ => AppError::Internal(error.into()),
        }
    }
}
```

`#[from]` для `sqlx::Error` тогда убирают: реализация `From` может быть одна.


</details>

## 2. Тип количества

**Задача:** сделайте тип `Quantity`, который нельзя создать со значением вне 1–100, в том числе из JSON.

<details>
<summary>Решение</summary>


```rust
#[derive(Debug, Clone, Copy, serde::Deserialize)]
#[serde(try_from = "u32")]
struct Quantity(u32);

impl TryFrom<u32> for Quantity {
    type Error = String;
    fn try_from(value: u32) -> Result<Self, String> {
        if (1..=100).contains(&value) {
            Ok(Quantity(value))
        } else {
            Err(format!("quantity must be 1..=100, got {value}"))
        }
    }
}
```

Поле приватно, поэтому за пределами модуля остаётся только `try_from`.


</details>

## 3. Номер запроса в ошибке

**Задача:** клиент жалуется на ошибку 500. Как найти её в журнале?

<details>
<summary>Решение</summary>


Вернуть в ответе идентификатор запроса (поле `instance` или заголовок `x-request-id`) и писать его в журнал вместе с ошибкой. Идентификатор создаёт [middleware](../03-middleware/overview.ru.md).


</details>
