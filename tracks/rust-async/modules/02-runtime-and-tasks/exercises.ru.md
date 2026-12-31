---
title: "Упражнения: 02 · Runtime и задачи"
lang: ru
track: rust-async
kind: module
doc: exercises
slug: 02-runtime-and-tasks
part: 1
tags: [rust, tokio, runtime, tasks, spawn-blocking]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Упражнения: 02 · Runtime и задачи

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Сумма остатков

**Задача:** опросите три склада одновременно и сложите ответы.

<details>
<summary>Решение</summary>


```rust
let (a, b, c) = tokio::join!(stock(1), stock(2), stock(3));
let total = a + b + c;
```


</details>

## 2. Результаты в порядке запуска

**Задача:** через `JoinSet` получите результаты в порядке идентификаторов.

<details>
<summary>Подсказка</summary>


Возвращайте из задачи пару.


</details>

<details>
<summary>Решение</summary>


```rust
let mut set = JoinSet::new();
for id in ids {
    set.spawn(async move { (id, check(id).await) });
}
let mut results = set.join_all().await;
results.sort_by_key(|(id, _)| *id);
```


</details>

## 3. Тяжёлый расчёт

**Задача:** посчитайте отчёт, не останавливая сервер.

<details>
<summary>Решение</summary>


```rust
let report = tokio::task::spawn_blocking(move || build_report(orders)).await?;
```

Число одновременных расчётов ограничьте семафором.


</details>
