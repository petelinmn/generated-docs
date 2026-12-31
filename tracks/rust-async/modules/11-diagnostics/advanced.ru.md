---
title: "11 · Диагностика и производительность: продвинутая теория"
lang: ru
track: rust-async
kind: module
doc: advanced
slug: 11-diagnostics
part: 3
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# 11 · Диагностика и производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Взаимная блокировка

```rust
use std::sync::Arc;
use std::time::Duration;
use tokio::sync::Mutex;
use tokio::time::{sleep, timeout};

async fn transfer(name: &str, from: &Mutex<i32>, to: &Mutex<i32>) {
    let mut from = from.lock().await;
    sleep(Duration::from_millis(20)).await;
    match timeout(Duration::from_millis(200), to.lock()).await {
        Ok(mut to) => {
            *from -= 1;
            *to += 1;
            println!("{name}: moved");
        }
        Err(_) => println!("{name}: holds one lock, cannot get the other"),
    }
}

#[tokio::main]
async fn main() {
    let shop = Arc::new(Mutex::new(5));
    let warehouse = Arc::new(Mutex::new(5));
    tokio::join!(
        transfer("shop to warehouse", &shop, &warehouse),
        transfer("warehouse to shop", &warehouse, &shop),
    );
}
```

```text
shop to warehouse: holds one lock, cannot get the other
warehouse to shop: moved
```

Каждая задача держит то, что нужно другой. Без `timeout` обе ждали бы вечно, не занимая процессор и ничего не записав. Лекарства по порядку предпочтения:

1. брать замки в одном порядке, например по возрастанию номера счёта;
2. держать всё под одним замком;
3. отдать состояние [задаче-владельцу](../03-channels-and-sync/basics.ru.md);
4. предел ожидания — как страховка, а не решение.

Та же ловушка есть у пула соединений: задача держит одно и просит второе.

## Метрики исполнителя

```rust
use std::time::Duration;
use tokio::runtime::Handle;

#[tokio::main(worker_threads = 2)]
async fn main() {
    let metrics = Handle::current().metrics();
    println!("workers {}", metrics.num_workers());

    let tasks: Vec<_> = (0..100)
        .map(|_| tokio::spawn(tokio::time::sleep(Duration::from_millis(50))))
        .collect();
    println!("alive {}", metrics.num_alive_tasks());
    for task in tasks {
        task.await.unwrap();
    }
    tokio::time::sleep(Duration::from_millis(10)).await;
    println!("alive {}, waiting in the global queue {}", metrics.num_alive_tasks(), metrics.global_queue_depth());
}
```

```text
workers 2
alive 100
alive 0, waiting in the global queue 0
```

Число живых задач — самый полезный показатель: если оно растёт, где-то нет ограничения или задачи не завершаются. Глубина общей очереди говорит, что потоков не хватает. Остальные метрики (доля занятости потоков, распределение времени опроса) открываются флагом `--cfg tokio_unstable`.

## tokio-console

Отдельная программа показывает задачи живой таблицей: сколько раз опрошена, сколько была занята и сколько ждала. Нужны крейт `console-subscriber`, строка `console_subscriber::init()` и сборка с `RUSTFLAGS="--cfg tokio_unstable"`. Имена задач задают так:

```rust
let task = tokio::task::Builder::new()
    .name("price-refresh")
    .spawn(refresh_prices())?;
```

Она предупреждает о задачах, которые не уступают поток, потеряли свой `Waker` или будят сами себя.

> ⚠️ Проверить: `tokio-console` описана по документации, в этом модуле не запускалась.

## Связанные материалы

- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Производительность и память (Rust)](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [RuntimeMetrics](https://docs.rs/tokio/1/tokio/runtime/struct.RuntimeMetrics.html)
- [tokio-console](https://github.com/tokio-rs/console)
- [Shared state](https://tokio.rs/tokio/tutorial/shared-state)
