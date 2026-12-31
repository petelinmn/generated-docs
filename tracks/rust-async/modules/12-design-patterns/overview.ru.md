---
title: "12 · Проектирование асинхронных программ"
lang: ru
track: rust-async
kind: module
doc: overview
slug: 12-design-patterns
part: 3
levels: [1, 2, 3, 4]
tags: [rust, tokio, actor-model, backpressure, architecture]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Проектирование асинхронных программ

🌐 **Русский** · [English](overview.en.md)

> Надёжная асинхронная программа отвечает на три вопроса: кто владеет состоянием, сколько работы разрешено одновременно и кто дожидается каждой задачи.

## Коротко

Модуль собирает приёмы трека в устройство программы: акторы, пределы, надзор и синхронное ядро.

## Ключевые идеи

- Актор прячет канал за дескриптором с обычными методами.
- У каждой очереди и группы задач есть предел.
- Перегруженной системе лучше отказать сразу, чем копить ожидающих.
- Правила предметной области остаются синхронными.
- У каждой задачи есть владелец, который узнаёт о её конце.

## Минимальный пример

```rust
// The core: no async, no Tokio, tested with plain #[test].
fn total(prices: &[u32], discount_percent: u32) -> u32 {
    let sum: u32 = prices.iter().sum();
    sum - sum * discount_percent / 100
}

// The shell: waits for data, calls the core, sends the result.
async fn checkout(ids: &[u32]) -> u32 {
    let prices = load_prices(ids).await;
    total(&prices, 10)
}

async fn load_prices(ids: &[u32]) -> Vec<u32> {
    tokio::task::yield_now().await;
    ids.iter().map(|id| id * 100).collect()
}

fn main() {
    // A synchronous program can own a runtime and call the async part.
    let runtime = tokio::runtime::Builder::new_current_thread().enable_all().build().unwrap();
    println!("{}", runtime.block_on(checkout(&[1, 2, 3])));
}
```

```text
540
```

## Когда использовать и когда нет

| Ситуация | Приём |
|---|---|
| состояние меняют многие, есть ожидание внутри | актор |
| короткое изменение без ожидания | `Mutex` |
| ограниченный ресурс | `Semaphore` |
| одинаковые запросы одновременно | объединение через `OnceCell` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | актор с дескриптором, пределы, граница синхронного кода |
| [2. Продвинутая теория](advanced.ru.md) | надзор за задачами, конвейер, объединение запросов |
| [3. Экспертная теория](expert.ru.md) | выбор модели, структурная параллельность, code review, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 12-design-patterns level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 12-design-patterns level 6` |

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Проектирование и идиомы (Rust)](../../../rust/modules/20-design-and-idioms/overview.ru.md)
- [Rust: веб-сервисы](../../../rust-web/overview.ru.md)
