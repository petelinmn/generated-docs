---
title: "01 · Future и исполнитель: базовая теория"
lang: ru
track: rust-async
kind: module
doc: basics
slug: 01-futures-and-executor
part: 1
tags: [rust, async-await, future, waker, executor]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# 01 · Future и исполнитель: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [async в треке Rust](../../../rust/modules/13-async-and-tokio/basics.ru.md), [трейты](../../../rust/modules/08-traits-and-generics/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Сервис «Лавки чая» принимает заказы и ждёт ответы склада и службы доставки. Ожидать можно тысячи заказов сразу, не заводя поток на каждый. Чтобы понимать, почему код «не выполняется», «зависает» или не компилируется, нужно знать, что происходит под `async`/`.await`. К концу модуля читатель умеет:

- объяснить, когда выполняется тело `async fn`;
- реализовать `Future` вручную;
- написать простейший исполнитель.

## Модель: заказ с номером

Кассир не стоит у чайника. Он берёт заказ, а когда чай готов, его окликают. В Rust три роли:

- **Будущее** (future) — незавершённое вычисление: само помнит, где остановилось.
- **Исполнитель** (executor) — вызывает `poll` и решает, когда это делать.
- **Waker** — «окликнуть»: сообщает исполнителю, что стоит опросить снова.

```mermaid
sequenceDiagram
  participant E as executor
  participant F as future
  participant X as event source
  E->>F: poll
  F->>X: keep the waker
  F-->>E: Pending
  X->>E: wake
  E->>F: poll
  F-->>E: Ready(value)
```

## Будущее ленивое

Сохраните программу в `src/main.rs` и выполните `cargo run`. Внешние крейты не нужны.

```rust
use std::future::Future;
use std::pin::pin;
use std::task::{Context, Poll, Waker};

async fn brew(tea: &str) -> String {
    println!("brewing {tea}");
    format!("cup of {tea}")
}

fn main() {
    let future = brew("sencha");
    println!("future created");

    let mut future = pin!(future);
    let mut cx = Context::from_waker(Waker::noop());
    match future.as_mut().poll(&mut cx) {
        Poll::Ready(cup) => println!("ready: {cup}"),
        Poll::Pending => println!("pending"),
    }
}
```

```text
future created
brewing sencha
ready: cup of sencha
```

Разбор:

- После вызова `brew` не напечатано `brewing sencha`: тело ещё не начиналось.
- Оно выполнилось внутри `poll`. Здесь ждать нечего, поэтому сразу `Ready`.
- `pin!` закрепляет будущее на месте: `poll` требует `Pin<&mut Self>`. Почему — в [модуле 10](../10-pin-and-self-references/overview.ru.md).
- `Waker::noop()` — «окликатель», который ничего не делает.

Отличие от C# и JavaScript: там вызов асинхронной функции сразу начинает работу.

## Свой Future и свой исполнитель

Теперь результат появляется не сразу: «доставка» сообщает о себе из другого потока.

```rust
use std::future::Future;
use std::pin::{Pin, pin};
use std::sync::Arc;
use std::task::{Context, Poll, Wake, Waker};
use std::thread::{self, Thread};
use std::time::Duration;

/// Ready on the second poll; a helper thread plays the role of the outside event.
struct Delivery {
    started: bool,
}

impl Future for Delivery {
    type Output = &'static str;

    fn poll(mut self: Pin<&mut Self>, cx: &mut Context<'_>) -> Poll<Self::Output> {
        if self.started {
            println!("poll: delivered");
            return Poll::Ready("sencha");
        }
        self.started = true;
        println!("poll: not yet");
        let waker = cx.waker().clone();
        thread::spawn(move || {
            thread::sleep(Duration::from_millis(50));
            println!("event: calling wake");
            waker.wake();
        });
        Poll::Pending
    }
}

struct Unpark(Thread);

impl Wake for Unpark {
    fn wake(self: Arc<Self>) {
        self.0.unpark();
    }
}

fn block_on<F: Future>(future: F) -> F::Output {
    let mut future = pin!(future);
    let waker = Waker::from(Arc::new(Unpark(thread::current())));
    let mut cx = Context::from_waker(&waker);
    loop {
        match future.as_mut().poll(&mut cx) {
            Poll::Ready(value) => return value,
            Poll::Pending => thread::park(),
        }
    }
}

fn main() {
    let tea = block_on(async {
        println!("order placed");
        let tea = Delivery { started: false }.await;
        println!("got {tea}");
        tea
    });
    println!("result: {tea}");
}
```

```text
order placed
poll: not yet
event: calling wake
poll: delivered
got sencha
result: sencha
```

Разбор по строкам вывода:

1. `order placed` — первый `poll` внешнего блока начал его выполнять.
2. `poll: not yet` — `.await` опросил `Delivery`; тот сохранил `Waker` и вернул `Pending`.
3. `block_on` усыпил поток `park()`: процессор не занят.
4. `event: calling wake` — событие разбудило поток.
5. `poll: delivered` и `got sencha` — выполнение продолжилось **с места `await`**, а `order placed` не повторилось.

`Delivery` ждёт одного события. Настоящие библиотеки вместо потока на каждую операцию регистрируют `Waker` в одном механизме уведомлений операционной системы.

## Когда использовать

| Критерий | async | Потоки |
|---|---|---|
| тысячи ожидающих операций | дёшево | память на стек каждого |
| вычисления | блокируют исполнителя | подходят |
| нужна библиотека-исполнитель | да | нет |
| сообщения об ошибках компиляции | сложнее | проще |

Как то же устроено в других языках: [C#](../../../csharp/modules/10-async-await/overview.ru.md), [Python](../../../python/modules/14-asyncio/overview.ru.md).

## Попробуйте сами

<details>
<summary>Уберите из `Delivery::poll` вызов `waker.wake()`. Что произойдёт?</summary>


Программа зависнет после `event: calling wake`: исполнитель спит, и никто его не разбудит. Это типичная ошибка ручных реализаций.


</details>

<details>
<summary>Уберите `.await` после `Delivery { started: false }`. Что изменится?</summary>


Код не скомпилируется: `got {tea}` пытается напечатать само значение `Delivery`, а оно не реализует `Display`.


</details>

## Ошибки новичка

- ❌ Вызвать `async fn` без `.await` → ✅ компилятор предупреждает: `unused implementer of Future`.
- ❌ `thread::sleep` внутри `async` → ✅ асинхронный таймер исполнителя.
- ❌ Ждать, что будущее само запустится в фоне → ✅ для этого есть `spawn` ([модуль 02](../02-runtime-and-tasks/overview.ru.md)).

## Итоги

- Будущее ленивое.
- Работу продвигает `poll`, повторный опрос запрашивает `Waker`.
- Исполнитель — обычный код.
- `Pending` без будущего `wake` означает зависание.

**Дальше:** настоящий исполнитель с задачами и таймерами: [модуль 02](../02-runtime-and-tasks/overview.ru.md).

## Связанные материалы

- [Runtime и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Async и Tokio (Rust)](../../../rust/modules/13-async-and-tokio/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [std::future::Future](https://doc.rust-lang.org/std/future/trait.Future.html)
- [std::task::Waker](https://doc.rust-lang.org/std/task/struct.Waker.html)
- [Async Book](https://rust-lang.github.io/async-book/)
