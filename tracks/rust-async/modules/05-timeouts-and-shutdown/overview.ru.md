---
title: "05 · Таймауты и остановка"
lang: ru
track: rust-async
kind: module
doc: overview
slug: 05-timeouts-and-shutdown
part: 2
levels: [1, 2, 3, 4]
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 05 · Таймауты и остановка

🌐 **Русский** · [English](overview.en.md)

> `timeout` ограничивает одно ожидание, а `CancellationToken` просит остановиться всю программу. Корректная остановка — это сигнал плюс ожидание задач.

## Коротко

Модуль разбирает предел времени для операции, общий срок для цепочки шагов и завершение сервиса без потери работы.

## Ключевые идеи

- `timeout` уничтожает будущее, когда время вышло.
- Срок (deadline) удобнее отдельных таймаутов для нескольких шагов.
- Токен — просьба: задача сама решает, где остановиться.
- `TaskTracker` ждёт, пока все задачи закончат.
- На остановку тоже нужен предел.

## Минимальный пример

```rust
use std::time::Duration;
use tokio::time::{sleep, timeout};

async fn payment(delay: u64) -> Result<u32, &'static str> {
    sleep(Duration::from_millis(delay)).await;
    if delay == 20 { Err("card declined") } else { Ok(450) }
}

#[tokio::main]
async fn main() {
    for delay in [10, 20, 500] {
        match timeout(Duration::from_millis(100), payment(delay)).await {
            Ok(Ok(amount)) => println!("paid {amount}"),
            Ok(Err(reason)) => println!("refused: {reason}"),
            Err(_) => println!("no answer in 100 ms"),
        }
    }
}
```

```text
paid 450
refused: card declined
no answer in 100 ms
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| одна сетевая операция | `timeout` |
| несколько шагов с общим сроком | `timeout_at` |
| остановка сервиса | `CancellationToken` и `TaskTracker` |
| немедленное прерывание | `abort` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `timeout`, `CancellationToken`, ожидание задач |
| [2. Продвинутая теория](advanced.ru.md) | общий срок, дочерние токены, предел на остановку |
| [3. Экспертная теория](expert.ru.md) | сигналы ОС, порядок остановки, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 05-timeouts-and-shutdown level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 05-timeouts-and-shutdown level 6` |

## Связанные материалы

- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [context и синхронизация (Go)](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.ru.md)
