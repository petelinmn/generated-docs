---
title: "13 · Async и Tokio"
lang: ru
track: rust
kind: module
doc: overview
slug: 13-async-and-tokio
part: 2
levels: [1, 2, 3, 4]
tags: [rust, async-await, tokio, cancellation]
versions: "Rust 1.100; edition 2024; tokio 1.54"
status: draft
updated: 2026-12-07
---

# 13 · Async и Tokio

🌐 **Русский** · [English](overview.en.md)

> `async fn` возвращает значение-future, которое ничего не делает, пока его не опрашивают. Опрашивает среда выполнения (runtime), и в Rust она не встроена в язык: чаще всего это Tokio.

## Коротко

Задачи, `join!`, `select!`, отмена, блокирующий код и ручной опрос future проверены запуском на Rust 1.100.1 и tokio 1.54.1.

## Ключевые идеи

- Future ленив: без `.await` или `spawn` работа не начинается.
- `join!` выполняет одновременно в одной задаче, `spawn` создаёт отдельную.
- Отмена — это уничтожение future в точке `.await`.
- Блокирующий вызов в async-коде останавливает другие задачи потока.
- Значения, живущие через `.await`, входят в future.

## Минимальный пример

```toml
[dependencies]
tokio = { version = "1", features = ["full"] }
```

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::time::{Instant, sleep};

async fn step(name: &str, ms: u64) -> &str {
    println!("{name} starts");
    sleep(Duration::from_millis(ms)).await;
    println!("{name} ends");
    name
}

#[tokio::main(flavor = "current_thread")]
async fn main() {
    let start = Instant::now();
    step("a", 100).await;
    step("b", 100).await;
    println!(
        "one after another: {}",
        start.elapsed() >= Duration::from_millis(200)
    );

    let start = Instant::now();
    let pair = tokio::join!(step("slow", 100), step("fast", 50));
    println!("{pair:?}");
    println!("together: {}", start.elapsed() < Duration::from_millis(150));
}
```

```console
$ cargo run -q
a starts
a ends
b starts
b ends
one after another: true
slow starts
fast starts
fast ends
slow ends
("slow", "fast")
together: true
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Много одновременного ожидания (сеть) | async |
| Вычисления на всех ядрах | потоки, `rayon` |
| Редкий блокирующий вызов из async | `spawn_blocking` |
| Простая утилита без параллельного ввода-вывода | обычный синхронный код |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | async/.await, задачи, join |
| [2. Продвинутая теория](advanced.ru.md) | отмена, select, блокирующий код, устройство Future |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 13-async-and-tokio level 5` |
| 6. Тесты | пока не создан — `/learn rust 13-async-and-tokio level 6` |

## Связанные материалы

- [12 · Многопоточность](../../modules/12-concurrency/overview.ru.md)
- [10 · Замыкания и итераторы](../../modules/10-closures-and-iterators/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)
- [Синхронизация и context в Go](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Веб-сервисы на Rust](../15-web-services/overview.ru.md)
- Аналог в C#: [справочник асинхронности .NET](../../../csharp/modules/10a-async-catalog/overview.ru.md)
- [01 · Future и исполнитель (Rust async)](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)
