---
title: "10 · Pin и самоссылки: базовая теория"
lang: ru
track: rust-async
kind: module
doc: basics
slug: 10-pin-and-self-references
part: 3
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# 10 · Pin и самоссылки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-futures-and-executor/basics.ru.md), [модуль 04](../04-select-and-cancellation/basics.ru.md), [времена жизни](../../../rust/modules/09-lifetimes/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В цикле `select!` понадобился `tokio::pin!`, у потоков — `Box::pin`, а в ошибках компилятора мелькал `Unpin`. До сих пор это были заклинания. К концу модуля читатель умеет:

- объяснять, почему будущее нельзя двигать;
- выбирать между `pin!` и `Box::pin`;
- читать сигнатуру `poll`.

## Модель: стрелка на карте

На листе нарисована карта с подписью «клад здесь, в клетке 40 от левого края **стола**». Пока лист лежит, подпись верна. Сдвиньте лист — стрелка укажет в пустоту. Подпись «в третьей клетке этого листа» такой беды не знает.

Ссылка в Rust — подпись первого рода: абсолютный адрес. Будущее, хранящее ссылку на собственное поле, — такой лист. **Закрепить** (pin) — приклеить лист к столу.

```mermaid
flowchart LR
  subgraph A["address 100"]
    C1["cup"]
    L1["last → 108"]
  end
  subgraph B["after a move: address 500"]
    C2["cup is at 508 now"]
    L2["last → 108 (old place!)"]
  end
  A -->|move| B
```

## Подготовка

Проект из [модуля 02](../02-runtime-and-tasks/basics.ru.md). `Pin` входит в стандартную библиотеку.

## Перемещение меняет адрес

```rust
struct Note {
    text: [u8; 4],
}

impl Note {
    fn address(&self) -> usize {
        self.text.as_ptr() as usize
    }
}

fn main() {
    let note = Note { text: *b"tea!" };
    let before = note.address();
    let moved = Box::new(note); // the bytes are copied to the heap
    println!("same address after a move: {}", before == moved.address());

    let on_heap = moved.address();
    let again = moved; // only the pointer moves
    println!("same address inside a Box: {}", on_heap == again.address());
    println!("{}", String::from_utf8_lossy(&again.text));
}
```

```text
same address after a move: false
same address inside a Box: true
tea!
```

Присваивание, передача в функцию и `Box::new` копируют байты в новое место. Обычным значениям всё равно: ссылаться на них во время перемещения запрещает [проверка заимствований](../../../rust/modules/09-lifetimes/basics.ru.md). Второй опыт показывает выход: у значения в куче адрес постоянный, двигается только указатель.

## Откуда самоссылка

```rust
async fn brew() -> &'static str {
    let cup = [1, 2, 3];
    let last = &cup[2];
    tokio::task::yield_now().await;
    if *last == 3 { "tea" } else { "broken cup" }
}
```

[Будущее — конечный автомат](../01-futures-and-executor/advanced.ru.md), который на время `await` хранит локальные переменные в себе. Здесь это `cup` и `last`, и вторая указывает на первую. Передвинь автомат — `last` укажет на старое место.

Но до первого опроса ничего не выполнялось и ссылок нет. Поэтому новое будущее перемещать **можно**: его возвращают из функций и кладут в `spawn`. Запрет начинается с первого `poll`.

## Как это выражено в типах

```rust
use std::future::Future;
use std::task::{Context, Waker};

async fn brew() -> &'static str {
    tokio::task::yield_now().await;
    "tea"
}

fn main() {
    let mut future = brew();
    let mut context = Context::from_waker(Waker::noop());
    let _ = future.poll(&mut context);
}
```

```text
error[E0599]: no method named `poll` found for opaque type `impl Future<Output = &'static str>` in the current scope
  --> src/main.rs:12:20
   |
12 |     let _ = future.poll(&mut context);
   |                    ^^^^ method not found in `impl Future<Output = &'static str>`
   |
   = help: method `poll` found on `Pin<&mut impl Future<Output = &'static str>>`, see documentation for `std::pin::Pin`
   = help: self type must be pinned to call `Future::poll`, see https://rust-lang.github.io/async-book/part-reference/pinning.html
help: consider pinning the expression
```

Метод `poll` есть только у `Pin<&mut Future>`. **`Pin`** — обёртка над указателем с обещанием: значение за ним не переместится до самого уничтожения.

```rust
use std::future::Future;
use std::pin::pin;
use std::task::{Context, Poll, Waker};

async fn brew() -> &'static str {
    let cup = [1, 2, 3];
    let last = &cup[2]; // a reference into the future itself
    tokio::task::yield_now().await;
    if *last == 3 { "tea" } else { "broken cup" }
}

#[tokio::main]
async fn main() {
    let mut future = pin!(brew()); // on the stack
    let mut context = Context::from_waker(Waker::noop());
    let mut polls = 0;
    let drink = loop {
        polls += 1;
        if let Poll::Ready(drink) = future.as_mut().poll(&mut context) {
            break drink;
        }
    };
    println!("{drink} after {polls} polls");

    let boxed = Box::pin(brew()); // on the heap: can be stored and returned
    let mut queue = vec![boxed, Box::pin(brew())];
    println!("{} {}", queue.pop().unwrap().await, queue.pop().unwrap().await);
}
```

```text
tea after 2 polls
tea tea
```

Разбор:

- `pin!` кладёт будущее на стек и отдаёт закреплённую ссылку. Само будущее теперь недоступно, и передвинуть его нечем.
- `as_mut()` одалживает `Pin` на один вызов, чтобы не отдать его насовсем.
- `Box::pin` закрепляет в куче. Такой указатель хранят в векторе и возвращают: двигается `Box`, а не будущее.

Попытка вынуть значение не собирается:

```rust
use std::pin::pin;

async fn brew() -> u8 {
    1
}

#[tokio::main]
async fn main() {
    let future = pin!(brew());
    let plain = *future;
    plain.await;
}
```

```text
error[E0507]: cannot move out of dereference of `Pin<&mut impl Future<Output = u8>>`
  --> src/main.rs:10:17
   |
10 |     let plain = *future;
   |                 ^^^^^^^ move occurs because value has type `impl Future<Output = u8>`, which does not implement the `Copy` trait
   |
help: consider removing the dereference here
   |
10 -     let plain = *future;
10 +     let plain = future;
   |
```

## Типы, которым всё равно

```rust
use std::marker::PhantomPinned;

fn needs_unpin<T: Unpin>(_: &T) -> &'static str {
    "Unpin"
}

fn main() {
    println!("number: {}", needs_unpin(&5));
    println!("Vec: {}", needs_unpin(&vec![1]));
    println!("Box of a future: {}", needs_unpin(&Box::pin(async { 1 })));
    let _never_unpin = PhantomPinned;
}
```

```text
number: Unpin
Vec: Unpin
Box of a future: Unpin
```

**`Unpin`** означает «меня можно двигать даже закреплённым». Он есть почти у всего, и `Pin` над такими типами ничего не запрещает. Нет его у `async`-блоков и функций. `Pin<Box<…>>` снова `Unpin`: это просто указатель.

## Когда использовать

| Критерий | `.await` | `pin!` | `Box::pin` |
|---|---|---|---|
| кто закрепляет | компилятор | вы, на стеке | вы, в куче |
| выделение памяти | нет | нет | есть |
| вернуть из функции, хранить | — | нет | да |
| разные типы вместе | нет | нет | да, `Pin<Box<dyn Future>>` |

В C# и JavaScript вопроса нет: состояние асинхронной функции лежит в куче, а сборщик мусора сам правит ссылки. Rust платит сложностью за отсутствие обязательного выделения памяти.

## Попробуйте сами

<details>
<summary>Удалите из `brew` ссылку `last`. Станет ли `pin!` не нужен?</summary>


Нет: компилятор не различает такие случаи и не даёт `Unpin` ни одному `async`-блоку.


</details>

<details>
<summary>Замените `pin!(brew())` на `Box::pin(brew())`. Что ещё придётся менять?</summary>


Ничего: `as_mut()` есть и у `Pin<Box<T>>`.


</details>

## Ошибки новичка

- ❌ `Box::pin` на каждый `await` → ✅ компилятор закрепляет сам.
- ❌ «`Pin` закрепляет память» → ✅ он лишь запрещает двигать значение безопасным кодом.
- ❌ `unsafe` ради `get_unchecked_mut` → ✅ `pin-project-lite`.

## Итоги

- Будущее может ссылаться само на себя.
- После первого опроса его нельзя перемещать.
- `Pin` превращает это правило в тип.
- `Unpin` снимает ограничение для обычных типов.

**Дальше:** как найти зависшую задачу и узкое место: [модуль 11](../11-diagnostics/overview.ru.md).

## Связанные материалы

- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [unsafe и FFI (Rust)](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [Времена жизни (Rust)](../../../rust/modules/09-lifetimes/overview.ru.md)

## Источники

- [std::pin](https://doc.rust-lang.org/std/pin/index.html)
- [Async book: pinning](https://rust-lang.github.io/async-book/04_pinning/01_chapter.html)
