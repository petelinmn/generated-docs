---
title: "12 · Проектирование асинхронных программ: продвинутая теория"
lang: ru
track: rust-async
kind: module
doc: advanced
slug: 12-design-patterns
part: 3
tags: [rust, tokio, actor-model, backpressure, architecture]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Проектирование асинхронных программ: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Надзор

Фоновая задача обновляет цены. Если она запаникует, программа продолжит работать со старыми ценами, и никто не заметит. **Супервизор** (supervisor) дожидается её конца и запускает снова:

```rust
use std::sync::atomic::{AtomicU32, Ordering};
use std::time::Duration;
use tokio_util::sync::CancellationToken;

static RUNS: AtomicU32 = AtomicU32::new(0);

async fn refresh_prices() {
    let run = RUNS.fetch_add(1, Ordering::SeqCst) + 1;
    if run < 3 {
        panic!("bad answer from the supplier");
    }
    println!("run {run}: prices are fresh");
    std::future::pending::<()>().await;
}

async fn supervise(stop: CancellationToken) {
    let mut pause = Duration::from_millis(10);
    loop {
        let mut task = tokio::spawn(refresh_prices());
        tokio::select! {
            _ = stop.cancelled() => {
                task.abort();
                return;
            }
            result = &mut task => {
                let panicked = result.is_err_and(|error| error.is_panic());
                println!("task ended, panic: {panicked}, restart in {pause:?}");
            }
        }
        tokio::time::sleep(pause).await;
        pause = (pause * 2).min(Duration::from_secs(60));
    }
}

#[tokio::main]
async fn main() {
    std::panic::set_hook(Box::new(|_| {})); // keep the demo output short
    let stop = CancellationToken::new();
    let supervisor = tokio::spawn(supervise(stop.clone()));
    tokio::time::sleep(Duration::from_millis(300)).await;
    stop.cancel();
    supervisor.await.unwrap();
}
```

```text
task ended, panic: true, restart in 10ms
task ended, panic: true, restart in 20ms
run 3: prices are fresh
```

- Пауза удваивается, чтобы постоянная ошибка не превратилась в бесконечный поток перезапусков.
- Остановка по токену отличается от сбоя: перезапуска нет.
- Перезапуск годится для задач без состояния. Если испорчено общее состояние, честнее завершить процесс: оркестратор поднимет новый.

## Объединение одинаковых запросов

Цена устарела, и сто покупателей одновременно идут к поставщику. Достаточно одного похода:

```rust
use std::collections::HashMap;
use std::sync::atomic::{AtomicU32, Ordering};
use std::sync::{Arc, Mutex};
use std::time::Duration;
use tokio::sync::OnceCell;
use tokio::task::JoinSet;

static CALLS: AtomicU32 = AtomicU32::new(0);

async fn ask_supplier(tea: &str) -> u32 {
    CALLS.fetch_add(1, Ordering::SeqCst);
    tokio::time::sleep(Duration::from_millis(50)).await;
    tea.len() as u32 * 75
}

#[derive(Default)]
struct Prices {
    cells: Mutex<HashMap<String, Arc<OnceCell<u32>>>>,
}

impl Prices {
    async fn get(&self, tea: &str) -> u32 {
        // the lock is held only while the cell is looked up
        let cell = self.cells.lock().unwrap().entry(tea.to_string()).or_default().clone();
        *cell.get_or_init(|| ask_supplier(tea)).await
    }
}

#[tokio::main]
async fn main() {
    let prices = Arc::new(Prices::default());
    let mut customers = JoinSet::new();
    for _ in 0..100 {
        let prices = prices.clone();
        customers.spawn(async move { prices.get("sencha").await });
    }
    let answers = customers.join_all().await;
    println!("{} answers of {}, supplier calls {}", answers.len(), answers[0], CALLS.load(Ordering::SeqCst));
}
```

```text
100 answers of 450, supplier calls 1
```

`OnceCell::get_or_init` запускает инициализацию один раз, остальные ждут результата. Если инициализирующее будущее отменено, работу подхватит следующий ожидающий. Обычный мьютекс держится мгновение: он защищает карту, а не запрос. Срок годности и удаление добавляет крейт `moka`.

## Конвейер

Стадии, соединённые ограниченными каналами, работают одновременно, а самая медленная задаёт темп: заполненная очередь притормаживает предыдущую. Параллельность подбирают для медленной стадии отдельно, например [`buffered`](../06-streams/advanced.ru.md).

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Проектирование и идиомы (Rust)](../../../rust/modules/20-design-and-idioms/overview.ru.md)
- [Rust: веб-сервисы](../../../rust-web/overview.ru.md)

## Источники

- [OnceCell](https://docs.rs/tokio/1/tokio/sync/struct.OnceCell.html)
- [JoinError](https://docs.rs/tokio/1/tokio/task/struct.JoinError.html)
- [moka](https://docs.rs/moka/latest/moka/future/struct.Cache.html)
