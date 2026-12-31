---
title: "Упражнения: 11 · Наблюдаемость"
lang: ru
track: rust-web
kind: module
doc: exercises
slug: 11-observability
part: 3
tags: [rust, axum, tracing, prometheus, opentelemetry, observability]
versions: "Rust 1.101, axum 0.8, tracing 0.1, metrics 0.25, OpenTelemetry 0.33"
status: draft
updated: 2026-12-31
---

# Упражнения: 11 · Наблюдаемость

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Событие предметной области

**Задача:** считайте оформленные заказы и их сумму.

<details>
<summary>Решение</summary>


```rust
counter!("orders_created_total").increment(1);
counter!("orders_revenue_kopecks_total").increment(u64::from(total));
info!(order = id, total, "order created");
```

Номер заказа — в журнал, а не в метку.


</details>

## 2. Паника в журнале

**Задача:** сделайте так, чтобы паника попадала в журнал с местом.

<details>
<summary>Подсказка</summary>


`std::panic::set_hook`.


</details>

<details>
<summary>Решение</summary>


```rust
std::panic::set_hook(Box::new(|info| {
    let place = info.location().map(|l| format!("{}:{}", l.file(), l.line()));
    tracing::error!(place, message = info.payload_as_str(), "panic");
}));
```

Запись попадёт в текущий спан и получит номер запроса.


</details>

## 3. Прочитайте метрики

**Задача:** за минуту `http_requests_total{status="500"}` вырос с 100 до 160, а все запросы — с 9000 до 12000. Какова доля ошибок и пора ли будить дежурного при цели 99,9%?

<details>
<summary>Решение</summary>


60 / 3000 = 2%. Допустимо 0,1%, расход запаса в 20 раз быстрее нормы: да, если это длится дольше нескольких минут.


</details>
