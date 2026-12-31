---
title: "06 · Потоки значений: продвинутая теория"
lang: ru
track: rust-async
kind: module
doc: advanced
slug: 06-streams
part: 2
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# 06 · Потоки значений: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Ограниченная параллельность

Нужно узнать цены тысячи товаров. По одному — долго, все сразу — поставщик заблокирует. `map` создаёт поток **будущих**, а `buffered` выполняет их группой не больше заданной:

```rust
use futures::StreamExt;
use futures::stream;
use std::sync::atomic::{AtomicU32, Ordering};
use std::time::Duration;

static NOW: AtomicU32 = AtomicU32::new(0);
static PEAK: AtomicU32 = AtomicU32::new(0);

async fn price(id: u64) -> u64 {
    PEAK.fetch_max(NOW.fetch_add(1, Ordering::SeqCst) + 1, Ordering::SeqCst);
    tokio::time::sleep(Duration::from_millis(60 - id * 10)).await;
    NOW.fetch_sub(1, Ordering::SeqCst);
    id * 100
}

#[tokio::main]
async fn main() {
    let ordered: Vec<u64> = stream::iter(1..=5).map(price).buffered(3).collect().await;
    println!("buffered {ordered:?}, peak {}", PEAK.swap(0, Ordering::SeqCst));

    let mut any: Vec<u64> = stream::iter(1..=5).map(price).buffer_unordered(3).collect().await;
    print!("buffer_unordered first {}, ", any[0]);
    any.sort();
    println!("sorted {any:?}, peak {}", PEAK.load(Ordering::SeqCst));
}
```

```text
buffered [100, 200, 300, 400, 500], peak 3
buffer_unordered first 300, sorted [100, 200, 300, 400, 500], peak 3
```

Разбор:

- Одновременно работало три запроса.
- `buffered` отдаёт результаты в исходном порядке: готовые ждут отставшего.
- `buffer_unordered` отдаёт по готовности. Первым пришёл третий: он был самым быстрым в первой тройке.
- Всё это — одна задача: будущие чередуются, но не выполняются на разных ядрах. Для вычислений оборачивайте каждое в `tokio::spawn`.

## Ошибки в потоке

```rust
use futures::stream;
use futures::{StreamExt, TryStreamExt};

fn lines() -> impl futures::Stream<Item = Result<u32, String>> {
    stream::iter(["450", "39O", "520"]).map(|line| line.parse().map_err(|_| format!("bad price {line}")))
}

#[tokio::main]
async fn main() {
    let all: Result<Vec<u32>, String> = lines().try_collect().await;
    println!("{all:?}");

    let good: Vec<u32> = lines()
        .filter_map(|line| async move { line.inspect_err(|e| println!("skipped: {e}")).ok() })
        .collect()
        .await;
    println!("{good:?}");
}
```

```text
Err("bad price 39O")
skipped: bad price 39O
[450, 520]
```

`try_collect` прекращает работу на первой ошибке, и третья цена не прочитана. `filter_map` пропускает плохие строки. Выбор зависит от смысла: импорт прайса обычно отвергают целиком, а журнал посещений — нет.

## Пачки со временем ожидания

База быстрее принимает строки пачками, но последняя строка не должна ждать вечно:

```rust
use std::time::Duration;
use tokio::sync::mpsc;
use tokio_stream::StreamExt;
use tokio_stream::wrappers::ReceiverStream;

#[tokio::main]
async fn main() {
    let (tx, rx) = mpsc::channel(16);
    tokio::spawn(async move {
        for id in 1..=5 {
            tx.send(id).await.unwrap();
        }
        tokio::time::sleep(Duration::from_millis(200)).await;
        tx.send(6).await.unwrap();
    });

    let batches = ReceiverStream::new(rx).chunks_timeout(3, Duration::from_millis(50));
    tokio::pin!(batches);
    while let Some(batch) = batches.next().await {
        println!("save {batch:?}");
    }
}
```

```text
save [1, 2, 3]
save [4, 5]
save [6]
```

`chunks_timeout` из `tokio-stream` отдаёт пачку, когда набралось три элемента или прошло 50 мс. Пустых пачек не бывает.

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Замыкания и итераторы (Rust)](../../../rust/modules/10-closures-and-iterators/overview.ru.md)
- [asyncio (Python)](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [buffered](https://docs.rs/futures/0.3/futures/stream/trait.StreamExt.html#method.buffered)
- [TryStreamExt](https://docs.rs/futures/0.3/futures/stream/trait.TryStreamExt.html)
- [chunks_timeout](https://docs.rs/tokio-stream/0.1/tokio_stream/trait.StreamExt.html#method.chunks_timeout)
