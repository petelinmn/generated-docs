---
title: "03 · Каналы и синхронизация"
lang: ru
track: rust-async
kind: module
doc: overview
slug: 03-channels-and-sync
part: 1
levels: [1, 2, 3, 4]
tags: [rust, tokio, channels, mutex, backpressure]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 03 · Каналы и синхронизация

🌐 **Русский** · [English](overview.en.md)

> Задачи обмениваются данными через каналы или общее состояние под замком. Ограниченный канал заодно притормаживает слишком быстрых отправителей.

## Коротко

Модуль разбирает четыре вида каналов Tokio, задачу-владельца состояния и выбор мьютекса.

## Ключевые идеи

- `mpsc` — очередь от многих отправителей одному получателю.
- Ограниченная ёмкость даёт обратное давление.
- `oneshot` передаёт один ответ.
- `broadcast` доставляет каждому подписчику, `watch` хранит последнее значение.
- Канал закрывается, когда уничтожена одна из сторон.

## Минимальный пример

```rust
use tokio::sync::mpsc;

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel::<String>(2);

    for shop in ["web", "app"] {
        let tx = tx.clone();
        tokio::spawn(async move {
            for number in 1..=2 {
                tx.send(format!("{shop}-{number}")).await.unwrap();
            }
        });
    }
    drop(tx); // otherwise recv never returns None

    let mut orders = Vec::new();
    while let Some(order) = rx.recv().await {
        orders.push(order);
    }
    orders.sort();
    println!("{orders:?}");
}
```

```text
["app-1", "app-2", "web-1", "web-2"]
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| очередь работ | `mpsc` |
| ответ на запрос | `oneshot` |
| событие всем подписчикам | `broadcast` |
| текущее состояние или настройка | `watch` |
| счётчик, общий кэш | `Mutex` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `mpsc`, `oneshot`, обратное давление, задача-владелец |
| [2. Продвинутая теория](advanced.ru.md) | `broadcast`, `watch`, выбор мьютекса |
| [3. Экспертная теория](expert.ru.md) | свойства каналов, взаимные блокировки, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 03-channels-and-sync level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 03-channels-and-sync level 6` |

## Связанные материалы

- [Runtime и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Многопоточность (Rust)](../../../rust/modules/12-concurrency/overview.ru.md)
- [Горутины и каналы (Go)](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
