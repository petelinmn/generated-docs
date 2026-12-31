---
title: "Упражнения: 04 · select! и отмена"
lang: ru
track: rust-async
kind: module
doc: exercises
slug: 04-select-and-cancellation
part: 1
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Упражнения: 04 · select! и отмена

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Самый быстрый из трёх

**Задача:** запросите цену у трёх поставщиков, верните первый **успешный** ответ, а ошибки пропускайте.

<details>
<summary>Подсказка</summary>


Ветвь с образцом `Ok(price) = …` отключается, если образец не подошёл.


</details>

<details>
<summary>Решение</summary>


```rust
let price = tokio::select! {
    Ok(price) = ask("a") => Some(price),
    Ok(price) = ask("b") => Some(price),
    Ok(price) = ask("c") => Some(price),
    else => None,
};
```

`else` сработает, когда ошиблись все трое.


</details>

## 2. Таймер простоя

**Задача:** завершайте обработчик, если заказов не было 30 секунд.

<details>
<summary>Решение</summary>


```rust
loop {
    tokio::select! {
        order = orders.recv() => match order {
            Some(id) => handle(id).await,
            None => break,
        },
        _ = sleep(Duration::from_secs(30)) => break,
    }
}
```

`sleep` создаётся на каждом шаге заново, поэтому отсчёт начинается с последнего заказа.


</details>

## 3. Найдите потерю

**Задача:** в ветви `select!` стоит `file.write_all(&buffer)`, рядом — сигнал остановки. Что может испортиться и как исправить?

<details>
<summary>Решение</summary>


При остановке запись оборвётся посередине, и в файле останется часть данных. Запись выносят в отдельную задачу, которой данные передают через канал, а при остановке ждут её завершения.


</details>
