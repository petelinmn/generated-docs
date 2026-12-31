---
title: "Упражнения: 08 · Async в трейтах и замыканиях"
lang: ru
track: rust-async
kind: module
doc: exercises
slug: 08-async-traits-and-closures
part: 2
tags: [rust, async-traits, async-closures, trait-objects, send]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Упражнения: 08 · Async в трейтах и замыканиях

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Поставщик с кэшем

**Задача:** напишите `Cached<S>`, который сам является `Supplier` и запоминает цены.

<details>
<summary>Решение</summary>


```rust
struct Cached<S> {
    inner: S,
    prices: tokio::sync::Mutex<HashMap<String, Option<u32>>>,
}

impl<S: Supplier> Supplier for Cached<S> {
    async fn price(&self, tea: &str) -> Option<u32> {
        let mut prices = self.prices.lock().await;
        if let Some(price) = prices.get(tea) {
            return *price;
        }
        let price = self.inner.price(tea).await;
        prices.insert(tea.to_string(), price);
        price
    }
}
```

Мьютекс Tokio удерживается во время запроса: второй покупатель подождёт, а не спросит то же самое.


</details>

## 2. Замер времени

**Задача:** напишите функцию `timed`, которая выполняет асинхронное действие и возвращает результат и длительность.

<details>
<summary>Подсказка</summary>


Действие вызывается один раз.


</details>

<details>
<summary>Решение</summary>


```rust
async fn timed<T>(action: impl AsyncFnOnce() -> T) -> (T, Duration) {
    let start = Instant::now();
    let result = action().await;
    (result, start.elapsed())
}

let (price, spent) = timed(async || supplier.price("sencha").await).await;
```


</details>

## 3. Дерево категорий

**Задача:** асинхронно посчитайте товары в категории и всех вложенных.

<details>
<summary>Решение</summary>


```rust
async fn count(category: u32) -> u32 {
    let mut total = products_in(category).await;
    for child in children_of(category).await {
        total += Box::pin(count(child)).await;
    }
    total
}
```


</details>
