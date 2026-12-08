---
title: "13 · Async и Tokio: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 13-async-and-tokio
part: 2
tags: [rust, async-await, tokio, cancellation]
versions: "Rust 1.100; edition 2024; tokio 1.54"
status: draft
updated: 2026-12-08
---

# 13 · Async и Tokio: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Трейт Future

`Future` имеет один метод `poll`, возвращающий `Ready(value)` или `Pending`. Вернув `Pending`, future обязан позаботиться, чтобы `Waker` разбудили, когда есть смысл опросить снова. Вот исполнитель вручную, без Tokio:

```rust
use std::pin::Pin;
use std::task::{Context, Poll, Waker};

struct Countdown(u32);

impl Future for Countdown {
    type Output = &'static str;

    fn poll(mut self: Pin<&mut Self>, cx: &mut Context<'_>) -> Poll<Self::Output> {
        if self.0 == 0 {
            return Poll::Ready("done");
        }
        self.0 -= 1;
        cx.waker().wake_by_ref(); // asks to be polled again
        Poll::Pending
    }
}

async fn twice() -> String {
    let a = Countdown(1).await;
    let b = Countdown(2).await;
    format!("{a} {b}")
}

fn main() {
    let mut future = std::pin::pin!(twice());
    let mut cx = Context::from_waker(Waker::noop());
    for attempt in 1.. {
        match future.as_mut().poll(&mut cx) {
            Poll::Pending => println!("poll {attempt}: pending"),
            Poll::Ready(value) => {
                println!("poll {attempt}: {value}");
                break;
            }
        }
    }
}
```

```text
poll 1: pending
poll 2: pending
poll 3: pending
poll 4: done done
```

## Конечный автомат и размер

Компилятор превращает `async fn` в перечисление состояний, по одному на каждую точку `.await`.

```rust
async fn nothing() {}

async fn small() -> u8 {
    nothing().await;
    1
}

async fn big() -> u8 {
    let buffer = [1u8; 1024];
    nothing().await;
    buffer[0] // alive across the await, so it is stored in the future
}

fn main() {
    println!("small: {}", size_of_val(&small()) < 16);
    println!("big:   {}", size_of_val(&big()) >= 1024);
}
```

```text
small: true
big:   true
```

Такой автомат может ссылаться сам на себя, поэтому `poll` принимает `Pin<&mut Self>`: после первого опроса его нельзя перемещать. Рекурсивной `async fn` нужна косвенность, например `Box::pin`.

## Send у future

`tokio::spawn` требует `Send + 'static`. Future является `Send`, только если `Send` всё, что живёт через `.await`.

`src/main.rs`:

```rust
use std::rc::Rc;

#[tokio::main]
async fn main() {
    tokio::spawn(async {
        let value = Rc::new(1);
        tokio::task::yield_now().await; // `value` lives across this point
        println!("{value}");
    });
}
```

```console
$ cargo build -q
error: future cannot be sent between threads safely
    |
  5 | /     tokio::spawn(async {
  6 | |         let value = Rc::new(1);
  7 | |         tokio::task::yield_now().await; // `value` lives across this point
  8 | |         println!("{value}");
  9 | |     });
    | |______^ future created by async block is not `Send`
    |
    = help: within `{async block@src\main.rs:5:18: 5:23}`, the trait `Send` is not implemented for `Rc<i32>`
note: future is not `Send` as this value is used across an await
    |
  6 |         let value = Rc::new(1);
    |             ----- has type `Rc<i32>` which is not `Send`
  7 |         tokio::task::yield_now().await; // `value` lives across this point
    |                                  ^^^^^ await occurs here, with `value` maybe used later
note: required by a bound in `tokio::spawn`
    |
174 |     pub fn spawn<F>(future: F) -> JoinHandle<F::Output>
175 |     where
176 |         F: Future + Send + 'static,
    |                     ^^^^ required by this bound in `spawn`

error: could not compile `learn` (bin "learn") due to 1 previous error
```

Уберите значение из области видимости до `.await` или замените `Rc` на `Arc`.

## async в трейтах и замыканиях

`src/main.rs`:

```rust
trait Store {
    async fn load(&self, id: u32) -> String;
}

struct Memory;

impl Store for Memory {
    async fn load(&self, id: u32) -> String {
        format!("item {id}")
    }
}

async fn show(store: &impl Store) {
    println!("{}", store.load(5).await);
}

#[tokio::main]
async fn main() {
    show(&Memory).await;

    let double = async |x: u32| x * 2; // an async closure
    println!("{}", double(21).await);
}
```

```console
$ cargo run -q
item 5
42
```

`async fn` в трейтах стабильна с Rust 1.75, async-замыкания — с 1.85. Ограничение: такой трейт нельзя использовать как `dyn Trait`, а требование `Send` для возвращаемого future в сигнатуре `async fn` выразить нельзя.

> ⚠️ Проверить: 

## Справочник по Tokio

| Средство | Назначение |
|---|---|
| `spawn`, `spawn_blocking` | задача; блокирующая работа на отдельном пуле |
| `join!`, `try_join!` | дождаться всех; `try_join!` выходит при первой ошибке |
| `select!` | дождаться первого |
| `JoinSet` | набор задач; при уничтожении отменяет их |
| `time::{sleep, timeout, interval}` | время |
| `sync::{mpsc, oneshot, broadcast, watch}` | каналы |
| `sync::{Mutex, RwLock, Semaphore, Notify}` | синхронизация |
| `task::yield_now` | уступить исполнителю |

`#[tokio::main]` по умолчанию создаёт многопоточный runtime; `flavor = "current_thread"` выполняет всё на одном потоке.

## Подвохи

- Забытый `.await`: компилятор лишь предупреждает, а работа не выполняется.
- `.await` в цикле выполняет операции по одной.
- Охранник `std::sync::Mutex` через `.await` может заблокировать runtime.
- `abort` действует в следующей точке ожидания; задачу без `.await` и `spawn_blocking`, уже начавшую работу, он не остановит.
- Возврат из `main` уничтожает runtime вместе с незавершёнными задачами.
- Неограниченный `spawn` на каждый запрос не даёт обратного давления: ограничивайте семафором или каналом.
- Future из `std` и из разных runtime совместимы по трейту, но таймеры и сокеты Tokio требуют runtime Tokio.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что делает вызов `async fn` без `.await`?</summary>

Только создаёт future.

→ [основы](basics.ru.md#future-ленив)

</details>

<details><summary>2. Чем `join!` отличается от двух `.await` подряд?</summary>

Выполняет одновременно.

→ [основы](basics.ru.md#последовательно-и-одновременно)

</details>

<details><summary>3. Чем `spawn` отличается от `join!`?</summary>

Создаёт отдельную задачу.

→ [основы](basics.ru.md#задачи)

</details>

<details><summary>4. Как происходит отмена?</summary>

Future уничтожают.

→ [продвинутая](advanced.ru.md#отмена-через-уничтожение)

</details>

<details><summary>5. Что такое cancel safety?</summary>

Отмена не теряет данных.

→ [продвинутая](advanced.ru.md#select)

</details>

<details><summary>6. Что делает уничтожение `JoinHandle`?</summary>

Отсоединяет задачу.

→ [продвинутая](advanced.ru.md#abort-и-отсоединение)

</details>

<details><summary>7. Почему `thread::sleep` вреден?</summary>

Занимает поток исполнителя.

→ [продвинутая](advanced.ru.md#блокирующий-код)

</details>

<details><summary>8. Что возвращает `poll`?</summary>

`Ready` или `Pending`.

→ [эксперт](expert.ru.md#трейт-future)

</details>

<details><summary>9. Зачем `Pin`?</summary>

Автомат может ссылаться на себя.

→ [эксперт](expert.ru.md#конечный-автомат-и-размер)

</details>

<details><summary>10. Когда future не `Send`?</summary>

Через `.await` живёт не-`Send` значение.

→ [эксперт](expert.ru.md#send-у-future)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [12 · Многопоточность](../../modules/12-concurrency/overview.ru.md)
- [10 · Замыкания и итераторы](../../modules/10-closures-and-iterators/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)
- [Синхронизация и context в Go](../../../golang/modules/10-synchronization-and-context/overview.ru.md)

## Источники

- [The Book: async and await](https://doc.rust-lang.org/book/ch17-00-async-await.html)
- [Async Book](https://rust-lang.github.io/async-book/)
- [std::future::Future](https://doc.rust-lang.org/std/future/trait.Future.html)
- [Tokio tutorial](https://tokio.rs/tokio/tutorial)
- [tokio::select!](https://docs.rs/tokio/latest/tokio/macro.select.html)
- [Tokio: graceful shutdown](https://tokio.rs/tokio/topics/shutdown)
