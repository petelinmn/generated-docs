---
title: "06 · Потоки значений"
lang: ru
track: rust-async
kind: module
doc: overview
slug: 06-streams
part: 2
levels: [1, 2, 3, 4]
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# 06 · Потоки значений

🌐 **Русский** · [English](overview.en.md)

> `Stream` — асинхронный итератор: каждое следующее значение нужно подождать. Адаптеры фильтруют, собирают пачками и ограничивают число одновременных операций.

## Коротко

Модуль разбирает чтение потока, создание своего, параллельную обработку с пределом и ошибки.

## Ключевые идеи

- `next().await` возвращает `Some` или `None` в конце.
- Поток ленив: пока его не читают, ничего не происходит.
- `buffered(n)` держит не больше `n` операций и сохраняет порядок.
- `try_collect` останавливается на первой ошибке.
- Приёмник канала превращается в поток обёрткой.

## Минимальный пример

```rust
use futures::StreamExt;
use futures::stream;

#[tokio::main]
async fn main() {
    let mut orders = stream::iter(["sencha", "assam", "oolong"]);
    while let Some(tea) = orders.next().await {
        println!("order: {tea}");
    }

    let total: u32 = stream::iter([450, 390, 520])
        .filter(|price| futures::future::ready(*price < 500))
        .map(|price| price * 2)
        .fold(0, |sum, price| async move { sum + price })
        .await;
    println!("total {total}");
}
```

```text
order: sencha
order: assam
order: oolong
total 1680
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| значения приходят со временем | `Stream` |
| всё уже в памяти | обычный итератор |
| сотни запросов с пределом | `buffer_unordered` |
| просто читать канал | `recv` в цикле |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Stream`, `while let`, адаптеры |
| [2. Продвинутая теория](advanced.ru.md) | ограничение параллельности, ошибки в потоке, время |
| [3. Экспертная теория](expert.ru.md) | `poll_next`, свой поток, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 06-streams level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 06-streams level 6` |

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Замыкания и итераторы (Rust)](../../../rust/modules/10-closures-and-iterators/overview.ru.md)
- [asyncio (Python)](../../../python/modules/14-asyncio/overview.ru.md)
