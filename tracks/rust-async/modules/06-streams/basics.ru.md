---
title: "06 · Потоки значений: базовая теория"
lang: ru
track: rust-async
kind: module
doc: basics
slug: 06-streams
part: 2
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# 06 · Потоки значений: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-timeouts-and-shutdown/basics.ru.md), [итераторы](../../../rust/modules/10-closures-and-iterators/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Каталог поставщика «Лавки чая» отдаётся страницами, а заказы приходят весь день. Результат — не одно значение, а много, и каждое нужно подождать. `Future` даёт одно значение, итератор не умеет ждать. К концу модуля читатель умеет:

- читать поток значений;
- преобразовывать его адаптерами;
- создавать свой поток из канала или страниц.

## Модель: лента суши

Блюда едут по ленте с паузами. Гость берёт следующее, когда оно подъедет, и может уйти в любой момент. **Поток** (stream) — такая лента. Он отличается от [итератора](../../../rust/modules/10-closures-and-iterators/basics.ru.md) одним: между элементами задача уступает поток выполнения другим.

| | одно значение | много значений |
|---|---|---|
| сразу | `T` | `Iterator` |
| с ожиданием | `Future` | `Stream` |

```mermaid
flowchart LR
  P[pages / channel / timer] --> S[Stream]
  S --> F[filter] --> M[map] --> C[collect / while let]
  C -.->|next: give me one more| S
```

Стрелка назад важна: значения запрашивает потребитель. Поэтому медленный потребитель сам притормаживает источник.

## Подготовка

Проект из [модуля 02](../02-runtime-and-tasks/basics.ru.md) и крейты: `cargo add futures tokio-stream async-stream`. Трейт `Stream` пока не входит в стандартную библиотеку, его определяет `futures`.

## Чтение потока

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

Разбор:

- `for` с потоком не работает, его заменяет `while let Some(x) = stream.next().await`.
- `StreamExt` добавляет `next`, `map`, `filter`, `fold` и остальные методы.
- `filter` ждёт от замыкания будущее, а не `bool`. `future::ready` оборачивает готовый ответ.

## Поток из канала

```rust
use futures::StreamExt;
use std::time::Duration;
use tokio::sync::mpsc;
use tokio_stream::wrappers::ReceiverStream;

fn orders() -> impl futures::Stream<Item = u32> {
    let (tx, rx) = mpsc::channel(4);
    tokio::spawn(async move {
        for id in 1.. {
            if tx.send(id).await.is_err() {
                println!("reader is gone, stopped at {id}");
                break;
            }
            tokio::time::sleep(Duration::from_millis(5)).await;
        }
    });
    ReceiverStream::new(rx)
}

#[tokio::main]
async fn main() {
    let first: Vec<u32> = orders().take(3).collect().await;
    println!("{first:?}");
    tokio::time::sleep(Duration::from_millis(50)).await;
}
```

```text
[1, 2, 3]
reader is gone, stopped at 4
```

Разбор:

- `ReceiverStream` превращает [приёмник канала](../03-channels-and-sync/basics.ru.md) в поток.
- `take(3)` закончился, поток уничтожен вместе с приёмником, и отправитель узнал об этом по ошибке `send`. Бесконечный источник остановился сам.

## Поток из страниц

Макрос `stream!` позволяет писать источник обычным циклом, а значения отдавать словом `yield`:

```rust
use futures::{Stream, StreamExt};

async fn load_page(page: u32) -> Vec<String> {
    println!("loading page {page}");
    if page > 3 {
        return Vec::new();
    }
    (1..=2).map(|n| format!("tea-{page}{n}")).collect()
}

fn catalog() -> impl Stream<Item = String> {
    async_stream::stream! {
        for page in 1.. {
            let teas = load_page(page).await;
            if teas.is_empty() {
                break;
            }
            for tea in teas {
                yield tea;
            }
        }
    }
}

#[tokio::main]
async fn main() {
    let teas: Vec<String> = catalog().take(3).collect().await;
    println!("{teas:?}");
}
```

```text
loading page 1
loading page 2
["tea-11", "tea-12", "tea-21"]
```

Загружены только две страницы, хотя их три: нужно было три названия, и дальше поток никто не опрашивал. Потребителю не видно, что внутри есть страницы.

## Когда использовать

| Критерий | `Stream` | цикл с `recv` | `Vec` из `async fn` |
|---|---|---|---|
| первый результат | сразу | сразу | когда готово всё |
| память | один элемент | очередь | всё |
| адаптеры | да | нет | у итератора |
| простота | средняя | высокая | высокая |

Аналоги: [`IAsyncEnumerable` в C#](../../../csharp/modules/10-async-await/overview.ru.md) и [асинхронные генераторы в Python](../../../python/modules/14-asyncio/overview.ru.md).

## Попробуйте сами

<details>
<summary>Уберите `.take(3)` в примере с каналом. Что произойдёт?</summary>


Программа не закончится: поток бесконечен, а `collect` ждёт конца.


</details>

<details>
<summary>Создайте `catalog()` и не читайте его. Появится ли строка `loading page 1`?</summary>


Нет: поток ленив, как и будущее.


</details>

## Ошибки новичка

- ❌ `collect` на бесконечном потоке → ✅ `take` или цикл.
- ❌ `next()` без `await` → ✅ это будущее, его надо подождать.
- ❌ `StreamExt` сразу из `futures` и `tokio_stream` → ✅ один из них: методы называются одинаково, и вызов неоднозначен.

## Итоги

- `Stream` — много значений с ожиданием между ними.
- Читают его циклом `while let` или адаптерами.
- Темп задаёт потребитель.
- `stream!` и `ReceiverStream` создают поток без ручной реализации.

**Дальше:** откуда берутся байты: сокеты и чтение по частям: [модуль 07](../07-networking-and-io/overview.ru.md).

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Замыкания и итераторы (Rust)](../../../rust/modules/10-closures-and-iterators/overview.ru.md)
- [asyncio (Python)](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [Tokio: streams](https://tokio.rs/tokio/tutorial/streams)
- [futures::StreamExt](https://docs.rs/futures/0.3/futures/stream/trait.StreamExt.html)
- [async-stream](https://docs.rs/async-stream/0.3/async_stream/)
