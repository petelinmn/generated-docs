---
title: "Exercises: 05 · Errors and input validation"
lang: en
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

# Exercises: 05 · Errors and input validation

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A taken name

**Task:** turn a uniqueness violation from sqlx into a 409, and other database errors into a 500.

<details>
<summary>Hint</summary>


`DatabaseError` has `is_unique_violation()`.


</details>

<details>
<summary>Solution</summary>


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

`#[from]` for `sqlx::Error` is then removed: there can be only one `From` implementation.


</details>

## 2. A quantity type

**Task:** make a `Quantity` type that cannot be created with a value outside 1–100, from JSON included.

<details>
<summary>Solution</summary>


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

The field is private, so outside the module only `try_from` remains.


</details>

## 3. A request number in the error

**Task:** a client complains about a 500. How to find it in the log?

<details>
<summary>Solution</summary>


Return a request identifier in the answer (the `instance` field or an `x-request-id` header) and log it with the error. The identifier is created by [middleware](../03-middleware/overview.en.md).


</details>
