---
title: "04 · select! и отмена"
lang: ru
track: rust-async
kind: module
doc: overview
slug: 04-select-and-cancellation
part: 1
levels: [1, 2, 3, 4]
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 04 · select! и отмена

🌐 **Русский** · [English](overview.en.md)

> `select!` ждёт несколько будущих и берёт первое готовое. Остальные уничтожаются — это и есть отмена в Rust.

## Коротко

Модуль разбирает выбор первого события, цикл обработчика, судьбу невыбранных веток и потерю данных при отмене.

## Ключевые идеи

- Ветви `select!` выполняются в одной задаче.
- Невыбранное будущее уничтожается на ближайшем `await`.
- `Drop` освобождает ресурсы и при отмене.
- Операция безопасна для отмены, если её можно бросить без потери данных.
- Чтобы продолжить одно и то же будущее, его закрепляют и передают по ссылке.

## Минимальный пример

```rust
use std::time::Duration;
use tokio::time::sleep;

struct Table(&'static str);

impl Drop for Table {
    fn drop(&mut self) {
        println!("{} is free again", self.0);
    }
}

async fn serve() {
    let _table = Table("table 7");
    println!("tea is being made");
    sleep(Duration::from_secs(5)).await;
    println!("tea is served");
}

#[tokio::main]
async fn main() {
    tokio::select! {
        _ = serve() => println!("guest is happy"),
        _ = sleep(Duration::from_millis(30)) => println!("guest left"),
    }
    println!("next guest");
}
```

```text
tea is being made
table 7 is free again
guest left
next guest
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| первое из событий | `select!` |
| все результаты | `join!` |
| независимая работа | `tokio::spawn` |
| только предел времени | `timeout` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ожидание первого события, брошенные будущие, цикл с `select!` |
| [2. Продвинутая теория](advanced.ru.md) | безопасность отмены, `biased`, условия ветвей |
| [3. Экспертная теория](expert.ru.md) | таблица безопасных операций, отмена и `Drop`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 04-select-and-cancellation level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 04-select-and-cancellation level 6` |

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [Горутины и каналы (Go)](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.ru.md)
- [08 · Async и Embassy (Rust embedded)](../../../rust-embedded/modules/08-embassy/overview.ru.md)
