---
title: "Упражнения: 03 · Каналы и синхронизация"
lang: ru
track: rust-async
kind: module
doc: exercises
slug: 03-channels-and-sync
part: 1
tags: [rust, tokio, channels, mutex, backpressure]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Упражнения: 03 · Каналы и синхронизация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Команда «остаток»

**Задача:** добавьте актору команду, возвращающую остаток.

<details>
<summary>Решение</summary>


```rust
Command::Count { tea, reply } => {
    let _ = reply.send(stock.get(&tea).copied().unwrap_or(0));
}
```

Цикл `while let` с одним шаблоном заменить на `while let Some(command)` и `match`.


</details>

## 2. Несколько обработчиков

**Задача:** разберите очередь `mpsc` тремя обработчиками.

<details>
<summary>Подсказка</summary>


Получатель один.


</details>

<details>
<summary>Решение</summary>


Один диспетчер читает `mpsc` и запускает работу в `JoinSet` с семафором на три разрешения. Другой вариант — `Arc<tokio::sync::Mutex<Receiver<_>>>`, где замок берётся только на время `recv`.


</details>

## 3. Настройки на лету

**Задача:** раздайте задачам текущую наценку.

<details>
<summary>Решение</summary>


```rust
let (tx, rx) = tokio::sync::watch::channel(10);
// in a task: let markup = *rx.borrow();
tx.send(15)?;
```

Значение копируется сразу, ссылка через `await` не держится.


</details>
