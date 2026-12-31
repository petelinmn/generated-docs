---
title: "Упражнения: 10 · Надёжность"
lang: ru
track: rust-web
kind: module
doc: exercises
slug: 10-reliability
part: 3
tags: [rust, axum, tower, rate-limiting, load-shedding, idempotency, resilience]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# Упражнения: 10 · Надёжность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Готовность с базой

**Задача:** пусть `/ready` проверяет базу, но не дольше 500 мс.

<details>
<summary>Решение</summary>


```rust
async fn ready(State(pool): State<PgPool>) -> StatusCode {
    let check = sqlx::query("select 1").execute(&pool);
    match tokio::time::timeout(Duration::from_millis(500), check).await {
        Ok(Ok(_)) => StatusCode::OK,
        _ => StatusCode::SERVICE_UNAVAILABLE,
    }
}
```

Осторожно: если база общая для всех экземпляров, при её сбое неготовыми станут все сразу.


</details>

## 2. Уборка вёдер

**Задача:** удаляйте записи клиентов, которых не было 10 минут.

<details>
<summary>Подсказка</summary>


Полное ведро ничем не отличается от нового.


</details>

<details>
<summary>Решение</summary>


```rust
fn forget_idle(&self) {
    let limit = Duration::from_secs(600);
    self.buckets.lock().unwrap().retain(|_, bucket| bucket.filled.elapsed() < limit);
}
```

Вызывайте из фоновой задачи раз в минуту. Это верно, если за 10 минут ведро наполняется целиком.


</details>

## 3. Двойной заказ

**Задача:** покупатель нажал «Оформить» дважды и получил два заказа. Перечислите меры на клиенте и сервере.

<details>
<summary>Решение</summary>


Клиент: отключить кнопку и создать ключ при открытии формы. Сервер: обязательный `Idempotency-Key`, уникальный индекс в базе, сохранённый ответ. Меры клиента улучшают удобство, гарантию даёт только сервер.


</details>
