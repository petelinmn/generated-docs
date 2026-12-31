---
title: "04 · select! и отмена: продвинутая теория"
lang: ru
track: rust-async
kind: module
doc: advanced
slug: 04-select-and-cancellation
part: 1
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 04 · select! и отмена: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Безопасность отмены

Операция **безопасна для отмены** (cancellation safe), если её можно бросить на `await` и начать заново без потери данных. Функция ниже берёт из канала два заказа подряд и этим свойством не обладает:

```rust
use std::time::Duration;
use tokio::sync::mpsc;
use tokio::time::{interval, sleep};

// Not cancellation safe: the received items live inside the future.
async fn read_pair(rx: &mut mpsc::Receiver<u32>) -> (u32, u32) {
    let first = rx.recv().await.unwrap();
    let second = rx.recv().await.unwrap();
    (first, second)
}

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel(8);
    tokio::spawn(async move {
        for id in 1..=4 {
            tx.send(id).await.unwrap();
            sleep(Duration::from_millis(40)).await;
        }
        sleep(Duration::from_secs(1)).await;
    });

    let mut tick = interval(Duration::from_millis(60));
    tick.tick().await;
    for _ in 0..3 {
        tokio::select! {
            pair = read_pair(&mut rx) => println!("pair {pair:?}"),
            _ = tick.tick() => println!("tick"),
        }
    }
}
```

```text
pair (1, 2)
tick
tick
```

Заказ 3 пропал: он уже извлечён из канала и лежал в локальной переменной `first`, когда сработал таймер. Компилятор такую ошибку не ловит.

Исправление — хранить накопленное **снаружи** ветви, а в ветви оставить одну безопасную операцию:

```rust
use std::time::Duration;
use tokio::sync::mpsc;
use tokio::time::{interval, sleep};

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel(8);
    tokio::spawn(async move {
        for id in 1..=4 {
            tx.send(id).await.unwrap();
            sleep(Duration::from_millis(40)).await;
        }
    });

    let mut tick = interval(Duration::from_millis(60));
    tick.tick().await;
    let mut pending = Vec::new(); // survives a cancelled branch
    loop {
        tokio::select! {
            next = rx.recv() => match next {
                Some(id) => {
                    pending.push(id);
                    if pending.len() == 2 {
                        println!("pair {pending:?}");
                        pending.clear();
                    }
                }
                None => break,
            },
            _ = tick.tick() => println!("tick"),
        }
    }
}
```

```text
pair [1, 2]
tick
tick
pair [3, 4]
tick
```

## Продолжить то же будущее

Если в цикле писать `brew()` прямо в ветви, заваривание начнётся заново на каждом шаге. Закреплённое будущее опрашивают по ссылке:

```rust
use std::time::Duration;
use tokio::time::{Instant, interval, sleep};

async fn brew() -> &'static str {
    sleep(Duration::from_millis(100)).await;
    "tea"
}

#[tokio::main]
async fn main() {
    let start = Instant::now();
    let mut tick = interval(Duration::from_millis(40));
    tick.tick().await;

    let brewing = brew();
    tokio::pin!(brewing);
    let mut ticks = 0;
    let drink = loop {
        tokio::select! {
            drink = &mut brewing => break drink, // the same future continues
            _ = tick.tick() => ticks += 1,
        }
    };
    println!("{drink} after {ticks} ticks, under 200 ms: {}", start.elapsed().as_millis() < 200);
}
```

```text
tea after 2 ticks, under 200 ms: true
```

`tokio::pin!` закрепляет значение на месте. Зачем это нужно, объясняет [модуль 10](../10-pin-and-self-references/overview.ru.md).

## Порядок опроса

По умолчанию `select!` начинает опрос со случайной ветви, чтобы ни одна не голодала. `biased` задаёт порядок сверху вниз:

```rust
use tokio::sync::mpsc;

async fn count(prefer_first: bool) -> (u32, u32) {
    let (tx_a, mut a) = mpsc::channel(1000);
    let (tx_b, mut b) = mpsc::channel(1000);
    for i in 0..1000 {
        tx_a.send(i).await.unwrap();
        tx_b.send(i).await.unwrap();
    }
    let (mut from_a, mut from_b) = (0, 0);
    for _ in 0..500 {
        if prefer_first {
            tokio::select! {
                biased;
                _ = a.recv() => from_a += 1,
                _ = b.recv() => from_b += 1,
            }
        } else {
            tokio::select! {
                _ = a.recv() => from_a += 1,
                _ = b.recv() => from_b += 1,
            }
        }
    }
    (from_a, from_b)
}

#[tokio::main]
async fn main() {
    println!("biased: {:?}", count(true).await);
    let (a, b) = count(false).await;
    println!("random: both were served {}", a > 150 && b > 150);
}
```

```text
biased: (500, 0)
random: both were served true
```

`biased` нужен, когда важен приоритет: сигнал остановки проверяют раньше очереди. Быстрый источник ставят последним, иначе он вытеснит остальные.

## Условия и `else`

- `recv = rx.recv(), if open => …` — ветвь участвует, только если условие истинно. Будущее при этом всё равно **создаётся**, но не опрашивается.
- `else => …` выполняется, когда отключены все ветви. Без `else` такая ситуация вызывает панику.

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [Горутины и каналы (Go)](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Cancellation safety](https://docs.rs/tokio/1/tokio/macro.select.html#cancellation-safety)
- [tokio::pin!](https://docs.rs/tokio/1/tokio/macro.pin.html)
