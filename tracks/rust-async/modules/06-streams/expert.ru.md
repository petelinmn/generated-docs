---
title: "06 · Потоки значений: экспертная теория"
lang: ru
track: rust-async
kind: module
doc: expert
slug: 06-streams
part: 2
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# 06 · Потоки значений: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Устройство

`Stream` похож на `Future`, но `poll_next` возвращает `Poll<Option<T>>`:

```rust
use futures::{Stream, StreamExt};
use std::pin::Pin;
use std::task::{Context, Poll};

struct Countdown(u32);

impl Stream for Countdown {
    type Item = u32;

    fn poll_next(mut self: Pin<&mut Self>, _cx: &mut Context<'_>) -> Poll<Option<u32>> {
        if self.0 == 0 {
            return Poll::Ready(None);
        }
        self.0 -= 1;
        Poll::Ready(Some(self.0 + 1))
    }

    fn size_hint(&self) -> (usize, Option<usize>) {
        (self.0 as usize, Some(self.0 as usize))
    }
}

#[tokio::main]
async fn main() {
    println!("{:?}", Countdown(3).collect::<Vec<_>>().await);
}
```

```text
[3, 2, 1]
```

| Результат | Смысл |
|---|---|
| `Pending` | значения ещё нет, поток разбудит задачу |
| `Ready(Some(x))` | очередной элемент |
| `Ready(None)` | конец; дальше опрашивать не следует, если поток не `fuse` |

`size_hint` позволяет `collect` заранее выделить память.

## Закрепление

`next()` требует `Unpin`, а поток из `stream!` или `async`-блока ссылается сам на себя и таким не является:

```rust
use futures::{Stream, StreamExt};

fn teas() -> impl Stream<Item = u32> {
    async_stream::stream! {
        yield 1;
    }
}

#[tokio::main]
async fn main() {
    let mut teas = teas();
    println!("{:?}", teas.next().await);
}
```

```text
error[E0277]: `{async block@lib.rs:193:9}` cannot be unpinned
    --> src/main.rs:12:27
     |
  12 |     println!("{:?}", teas.next().await);
     |                           ^^^^ within `__Origin<'_, u32, {async block@lib.rs:193:9}>`, the trait `Unpin` is not implemented for `{async block@lib.rs:193:9}`
     |
     = note: consider using the `pin!` macro
             consider using `Box::pin` if you need to access the pinned value outside of the current scope
```

Лекарства: `tokio::pin!(teas)` на стеке или `Box::pin(teas)` в куче. `collect` и `for_each` забирают поток целиком, и закреплять его для них не нужно. Подробности — в [модуле 10](../10-pin-and-self-references/overview.ru.md).

## Справочник адаптеров

| Адаптер | Действие |
|---|---|
| `then` | асинхронное преобразование по одному |
| `buffered`, `buffer_unordered` | то же параллельно, с порядком и без |
| `for_each_concurrent(n, f)` | обработка без результата с пределом |
| `ready_chunks(n)` | всё, что уже готово, без ожидания |
| `merge`, `select` | два потока в один по готовности |
| `chain` | один за другим |
| `throttle`, `timeout` (tokio-stream) | пауза между элементами, предел ожидания элемента |
| `try_for_each`, `try_fold` | остановка на ошибке |

## Подвохи

- `for_each_concurrent(None, …)` не имеет предела.
- Если между вызовами `next()` долго работать, будущие внутри `buffered` не опрашиваются: их соединения могут истечь по таймауту. Обработку вносят в сам поток.
- `BroadcastStream` отдаёт `Err(Lagged)`, если читатель отстал. Ошибку нельзя принимать за конец.
- Уничтожение потока отменяет все начатые внутри `buffered` операции.
- `size_hint` — подсказка: на неё нельзя полагаться ради корректности.

## Вопросы с собеседований

<details>
<summary>Чем `Stream` отличается от `Iterator`?</summary>


Может вернуть `Pending`: следующее значение нужно ждать.


</details>

<details>
<summary>Чем `buffered` отличается от `buffer_unordered`?</summary>


Первый сохраняет порядок, второй отдаёт по готовности.


</details>

<details>
<summary>Выполняет ли `buffered` работу на нескольких ядрах?</summary>


Нет, всё в одной задаче.


</details>

<details>
<summary>Почему `next()` иногда требует `pin!`?</summary>


Поток может ссылаться на себя и потому не `Unpin`.


</details>

<details>
<summary>Как прекратить на первой ошибке?</summary>


`try_collect`, `try_for_each`.


</details>

<details>
<summary>Как поток создаёт обратное давление?</summary>


Значения запрашивает потребитель; без опроса источник стоит.


</details>

<details>
<summary>Как остановить бесконечный поток?</summary>


Уничтожить его или применить `take`, `take_until`.


</details>

<details>
<summary>Зачем `chunks_timeout`?</summary>


Собирать пачки, не задерживая последние элементы.


</details>

<details>
<summary>Входит ли `Stream` в стандартную библиотеку?</summary>


Стабильно — нет, его даёт крейт `futures`.


</details>

<details>
<summary>Чем опасен `for_each_concurrent(None, …)`?</summary>


Число одновременных операций не ограничено.


</details>

## Чек-лист code review

- У параллельной обработки есть предел.
- Ошибки элементов не теряются.
- Порядок гарантирован там, где важен.
- Долгая работа не стоит между вызовами `next()`.
- Нет `collect` на потоке без конца.

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Замыкания и итераторы (Rust)](../../../rust/modules/10-closures-and-iterators/overview.ru.md)
- [asyncio (Python)](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [Stream](https://docs.rs/futures/0.3/futures/stream/trait.Stream.html)
- [tokio_stream::StreamExt](https://docs.rs/tokio-stream/0.1/tokio_stream/trait.StreamExt.html)
- [BroadcastStream](https://docs.rs/tokio-stream/0.1/tokio_stream/wrappers/struct.BroadcastStream.html)
