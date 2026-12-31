---
title: "09 · Тестирование асинхронного кода"
lang: ru
track: rust-async
kind: module
doc: overview
slug: 09-testing-async
part: 2
levels: [1, 2, 3, 4]
tags: [rust, tokio, testing, test-clock, mocking]
versions: "Rust 1.101, Tokio 1.55, tokio-test 0.4"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование асинхронного кода

🌐 **Русский** · [English](overview.en.md)

> `#[tokio::test]` запускает исполнитель для теста, а остановленные часы превращают минуты ожидания в мгновения.

## Коротко

Модуль разбирает проверку задач, каналов, таймеров, сетевого кода и зависимостей без настоящей сети и настоящего времени.

## Ключевые идеи

- Асинхронному тесту нужен исполнитель: его создаёт атрибут.
- `start_paused = true` останавливает часы Tokio; они прыгают к ближайшему таймеру.
- Паника в задаче видна только через `JoinHandle`.
- Код, обобщённый по трейту, проверяют с поддельной реализацией.
- `sleep` в тесте «чтобы успело» — источник случайных падений.

## Минимальный пример

```rust
use std::time::Duration;
use tokio::time::{Instant, sleep, timeout};

async fn with_retry(mut ask: impl AsyncFnMut() -> Option<u32>) -> Option<u32> {
    for pause in [1, 10, 60] {
        if let Some(price) = ask().await {
            return Some(price);
        }
        sleep(Duration::from_secs(pause)).await;
    }
    None
}

fn main() {}

#[cfg(test)]
mod tests {
    use super::*;

    #[tokio::test(start_paused = true)]
    async fn gives_up_after_three_attempts() {
        let real = std::time::Instant::now();
        let start = Instant::now();
        let mut calls = 0;

        let price = with_retry(async || {
            calls += 1;
            None
        })
        .await;

        assert_eq!(price, None);
        assert_eq!(calls, 3);
        assert_eq!(start.elapsed(), Duration::from_secs(71)); // virtual time
        assert!(real.elapsed() < Duration::from_secs(1)); // real time
    }

    #[tokio::test(start_paused = true)]
    async fn a_silent_supplier_times_out() {
        let answer = timeout(Duration::from_secs(30), std::future::pending::<u32>()).await;
        assert!(answer.is_err());
    }
}
```

## Когда использовать и когда нет

| Проверяем | Средство |
|---|---|
| логику с таймерами | остановленное время |
| протокол | `tokio_test::io` или `duplex` |
| внешнюю систему | поддельная реализация трейта |
| гонки в своих примитивах | `loom` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `#[tokio::test]`, проверка задач и каналов, остановленное время |
| [2. Продвинутая теория](advanced.ru.md) | поддельные зависимости, `tokio_test::io`, проверка отмены |
| [3. Экспертная теория](expert.ru.md) | пошаговый опрос, гонки, loom, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 09-testing-async level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 09-testing-async level 6` |

## Связанные материалы

- [Async в трейтах и замыканиях](../08-async-traits-and-closures/overview.ru.md)
- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [Тестирование (Rust)](../../../rust/modules/07-testing/overview.ru.md)
