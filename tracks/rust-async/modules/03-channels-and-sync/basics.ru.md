---
title: "03 · Каналы и синхронизация: базовая теория"
lang: ru
track: rust-async
kind: module
doc: basics
slug: 03-channels-and-sync
part: 1
tags: [rust, tokio, channels, mutex, backpressure]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 03 · Каналы и синхронизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-runtime-and-tasks/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Заказы «Лавки чая» приходят с сайта и из приложения, а склад один. Если каждая задача будет менять остатки сама, нужна синхронизация; если складом владеет одна задача, остальные шлют ей сообщения. К концу модуля читатель умеет:

- передавать сообщения между задачами;
- ограничивать очередь;
- получать ответ на запрос;
- завершать обработчик.

## Модель: окно приёма заказов

**Канал** (channel) — очередь с двумя концами: отправитель кладёт, получатель забирает. **Задача-владелец** — единственная, кто трогает данные; этот приём называют актором (actor).

```mermaid
flowchart LR
  W[web task] -->|Command| Q[mpsc, capacity 8]
  A[app task] -->|Command| Q
  Q --> S[warehouse task owns stock]
  S -->|oneshot reply| W
```

## Подготовка

Проект из [модуля 02](../02-runtime-and-tasks/basics.ru.md) с `tokio` и `features = full`.

## Очередь от многих к одному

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

Разбор:

- `channel(2)` — в очереди не больше двух сообщений; при заполнении `send().await` ждёт.
- `tx.clone()` даёт каждой задаче своего отправителя.
- `recv` вернёт `None`, когда уничтожены **все** отправители. Поэтому исходный `tx` уничтожается явно.
- Порядок между задачами не определён, поэтому результат отсортирован. Сообщения одного отправителя приходят по порядку.

## Заполненная и закрытая очередь

```rust
use tokio::sync::mpsc;
use tokio::sync::mpsc::error::TrySendError;

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel(2);
    for order in 1..=3 {
        match tx.try_send(order) {
            Ok(()) => println!("{order}: queued"),
            Err(TrySendError::Full(order)) => println!("{order}: queue is full"),
            Err(TrySendError::Closed(order)) => println!("{order}: nobody listens"),
        }
    }
    println!("received: {:?}", rx.recv().await);
    println!("free slots: {}", tx.capacity());

    drop(rx);
    println!("after drop: {}", tx.send(4).await.is_err());
}
```

```text
1: queued
2: queued
3: queue is full
received: Some(1)
free slots: 1
after drop: true
```

**Обратное давление** (backpressure) — получатель не успевает, и отправители вынуждены ждать или получать отказ. Без предела очередь растёт, пока не кончится память. `try_send` отказывает сразу и возвращает сообщение обратно.

## Запрос и ответ

```rust
use std::collections::HashMap;
use tokio::sync::{mpsc, oneshot};

enum Command {
    Take {
        tea: String,
        reply: oneshot::Sender<bool>,
    },
}

async fn warehouse(mut commands: mpsc::Receiver<Command>) {
    let mut stock = HashMap::from([("sencha".to_string(), 1)]);
    while let Some(Command::Take { tea, reply }) = commands.recv().await {
        let taken = match stock.get_mut(&tea) {
            Some(left) if *left > 0 => {
                *left -= 1;
                true
            }
            _ => false,
        };
        let _ = reply.send(taken); // the customer may have left
    }
}

#[tokio::main]
async fn main() {
    let (tx, rx) = mpsc::channel(8);
    let worker = tokio::spawn(warehouse(rx));

    for customer in ["Ann", "Bob"] {
        let (reply, answer) = oneshot::channel();
        tx.send(Command::Take { tea: "sencha".into(), reply }).await.unwrap();
        println!("{customer}: {}", answer.await.unwrap());
    }

    drop(tx);
    worker.await.unwrap();
    println!("warehouse stopped");
}
```

```text
Ann: true
Bob: false
warehouse stopped
```

Разбор:

- Остатки лежат в обычной `HashMap` без замков: к ней обращается только `warehouse`.
- В команду вложен отправитель `oneshot` — адрес для одного ответа.
- Первый покупатель получил чай, второй нет: команды обрабатываются по одной, и гонки нет.
- Уничтожение `tx` завершает цикл, и задача останавливается сама.

## Когда использовать

| Критерий | Задача-владелец | `Mutex` |
|---|---|---|
| долгие операции с состоянием | естественно | замок держится долго |
| простое чтение и запись | много кода | коротко |
| порядок операций | очередь | не задан |
| обратное давление | есть | нет |

## Попробуйте сами

<details>
<summary>В первой программе удалите `drop(tx)`. Что произойдёт?</summary>


Программа зависнет: получатель ждёт новых сообщений, потому что один отправитель ещё жив в `main`.


</details>

<details>
<summary>В третьей программе задайте остаток 2. Что увидят покупатели?</summary>


Оба получат `true`.


</details>

## Ошибки новичка

- ❌ `unbounded_channel` по умолчанию → ✅ ограниченная ёмкость.
- ❌ Забытый отправитель → ✅ `drop` или перемещение в задачу.
- ❌ `unwrap` на `reply.send` → ✅ получатель мог уйти, это не ошибка склада.

## Итоги

- `mpsc` соединяет задачи, `oneshot` возвращает ответ.
- Ёмкость задаёт обратное давление.
- Закрытие канала служит сигналом завершения.
- Владелец состояния избавляет от замков.

**Дальше:** как ждать сразу из нескольких каналов и что случается с невыбранными: [модуль 04](../04-select-and-cancellation/overview.ru.md).

## Связанные материалы

- [Runtime и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Многопоточность (Rust)](../../../rust/modules/12-concurrency/overview.ru.md)
- [Горутины и каналы (Go)](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)

## Источники

- [Tokio: channels](https://tokio.rs/tokio/tutorial/channels)
- [mpsc](https://docs.rs/tokio/1/tokio/sync/mpsc/)
- [oneshot](https://docs.rs/tokio/1/tokio/sync/oneshot/)
