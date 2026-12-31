---
title: "Упражнения: 11 · Диагностика и производительность"
lang: ru
track: rust-async
kind: module
doc: exercises
slug: 11-diagnostics
part: 3
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# Упражнения: 11 · Диагностика и производительность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Медленные функции в журнале

**Задача:** записывайте предупреждение, если асинхронное действие длилось дольше предела.

<details>
<summary>Решение</summary>


```rust
async fn watched<T>(name: &str, limit: Duration, work: impl Future<Output = T>) -> T {
    let start = Instant::now();
    let result = work.await;
    let spent = start.elapsed();
    if spent > limit {
        tracing::warn!(name, ?spent, "slow operation");
    }
    result
}
```


</details>

## 2. Найдите причину

**Задача:** обработчик вызывает `std::fs::read_to_string` для файла на сетевом диске. Обычно всё быстро, но раз в неделю сервис замирает. Объясните и исправьте.

<details>
<summary>Решение</summary>


Когда диск отвечает медленно, вызов держит поток исполнителя. Как только таких вызовов становится столько же, сколько потоков, замирает всё. Исправление: `tokio::fs::read_to_string` с `timeout` и кэш содержимого, если файл меняется редко.


</details>

## 3. Порядок замков

**Задача:** исправьте `transfer`, чтобы взаимной блокировки не было.

<details>
<summary>Подсказка</summary>


Договоритесь о порядке по адресу или номеру.


</details>

<details>
<summary>Решение</summary>


```rust
async fn transfer(accounts: &[Mutex<i32>], from: usize, to: usize) {
    if from == to {
        return;
    }
    let (first, second) = (from.min(to), from.max(to));
    let mut low = accounts[first].lock().await;
    let mut high = accounts[second].lock().await;
    let (source, target) = if from < to { (&mut low, &mut high) } else { (&mut high, &mut low) };
    **source -= 1;
    **target += 1;
}
```

Проверка на равенство обязательна: мьютекс Tokio не повторно входимый, и второй `lock` того же счёта завис бы.


</details>
