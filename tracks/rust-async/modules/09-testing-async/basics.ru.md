---
title: "09 · Тестирование асинхронного кода: базовая теория"
lang: ru
track: rust-async
kind: module
doc: basics
slug: 09-testing-async
part: 2
tags: [rust, tokio, testing, test-clock, mocking]
versions: "Rust 1.101, Tokio 1.55, tokio-test 0.4"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование асинхронного кода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 08](../08-async-traits-and-closures/basics.ru.md), [тесты в Rust](../../../rust/modules/07-testing/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Кухня «Лавки чая» — задача, которая читает заказы из канала, а запрос цены повторяется с паузой до минуты. Обычный `#[test]` не умеет ждать, а ждать минуту на каждый прогон никто не станет. К концу модуля читатель умеет:

- писать асинхронные тесты;
- проверять задачи и каналы;
- управлять временем.

## Модель: лаборатория со своими часами

Опыт длиной в час можно поставить быстро, если в лаборатории свои часы и их разрешено переводить. Tokio считает время по собственным часам. В тесте их **останавливают**, и как только всем задачам остаётся только ждать, стрелки прыгают к ближайшему будильнику.

```mermaid
flowchart LR
  T[test: await] --> I{all tasks wait?}
  I -->|no| R[run the ready task] --> I
  I -->|yes| J[move the clock to the nearest timer] --> R
```

## Подготовка

`cargo add --dev tokio --features full,test-util`. Функция `test-util` открывает управление временем; `full` её не включает. Примеры запускают командой `cargo test`.

## Проверка задачи

```rust
use std::time::Duration;
use tokio::sync::mpsc;

async fn kitchen(mut orders: mpsc::Receiver<u32>, done: mpsc::Sender<String>) {
    while let Some(id) = orders.recv().await {
        tokio::time::sleep(Duration::from_millis(10)).await;
        if done.send(format!("order {id} is ready")).await.is_err() {
            break;
        }
    }
}

fn main() {}

#[cfg(test)]
mod tests {
    use super::*;

    #[tokio::test]
    async fn cooks_in_order_and_stops() {
        let (orders_tx, orders_rx) = mpsc::channel(4);
        let (done_tx, mut done_rx) = mpsc::channel(4);
        let task = tokio::spawn(kitchen(orders_rx, done_tx));

        orders_tx.send(1).await.unwrap();
        orders_tx.send(2).await.unwrap();
        assert_eq!(done_rx.recv().await.as_deref(), Some("order 1 is ready"));
        assert_eq!(done_rx.recv().await.as_deref(), Some("order 2 is ready"));

        drop(orders_tx);
        assert_eq!(done_rx.recv().await, None);
        task.await.unwrap(); // a panic inside the task fails the test here
    }
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.03s
```

Разбор:

- `#[tokio::test]` создаёт отдельный исполнитель на один поток. Тесты не мешают друг другу.
- Тест общается с задачей так же, как остальной код: через каналы. Ожидание `recv` заменяет «поспать и проверить».
- Закрытие канала проверяет и остановку.
- `task.await.unwrap()` обязателен: [паника в задаче](../02-runtime-and-tasks/basics.ru.md) сама по себе тест не уронит.

## Время под управлением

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

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

Разбор:

- Три попытки с паузами 1, 10 и 60 секунд заняли 71 секунду часов Tokio и меньше секунды настоящих.
- Поэтому длительность можно сравнивать **точно**, без «примерно».
- `std::time::Instant` остановленных часов не замечает. Код, который меряет время, должен брать `tokio::time::Instant`.
- `pending()` — будущее, которое не закончится никогда: идеальный молчащий поставщик.

## Когда использовать

| Способ | Скорость | Надёжность | Что проверяет |
|---|---|---|---|
| остановленное время | мгновенно | полная | таймеры Tokio |
| настоящий `sleep` в тесте | медленно | падает на загруженной машине | почти ничего |
| настоящий сервер в контейнере | секунды | хорошая | совместимость с системой |

В C# ту же роль играет `FakeTimeProvider`, в Go — пакет `testing/synctest`.

## Попробуйте сами

<details>
<summary>Уберите `start_paused = true`. Сколько продлится первый тест?</summary>


71 секунду, и точное сравнение не пройдёт: настоящие часы добавят миллисекунды.


</details>

<details>
<summary>Добавьте `panic!()` в начало `kitchen` и уберите последнюю строку теста. Упадёт ли он?</summary>


Да, но из-за `recv`, вернувшего `None`. Сообщения о панике в проверке не будет.


</details>

## Ошибки новичка

- ❌ `sleep(100ms)`, чтобы задача успела → ✅ ждать её сообщения или `JoinHandle`.
- ❌ Забытый `await` у проверяемой функции → ✅ предупреждение `unused_must_use` читать.
- ❌ Постоянный номер порта → ✅ порт `0`.

## Итоги

- Атрибут даёт тесту исполнитель.
- Тест синхронизируется с задачей каналом, а не паузой.
- Остановленные часы делают таймеры мгновенными и точными.
- Задачу обязательно дожидаются.

**Дальше:** почему будущее нельзя перемещать и что такое `Pin`: [модуль 10](../10-pin-and-self-references/overview.ru.md).

## Связанные материалы

- [Async в трейтах и замыканиях](../08-async-traits-and-closures/overview.ru.md)
- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [Тестирование (Rust)](../../../rust/modules/07-testing/overview.ru.md)

## Источники

- [Tokio: unit testing](https://tokio.rs/tokio/topics/testing)
- [tokio::time::pause](https://docs.rs/tokio/1/tokio/time/fn.pause.html)
