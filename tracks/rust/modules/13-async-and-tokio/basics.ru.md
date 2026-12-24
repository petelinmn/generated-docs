---
title: "13 · Async и Tokio: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 13-async-and-tokio
part: 2
tags: [rust, async-await, tokio, cancellation]
versions: "Rust 1.100; edition 2024; tokio 1.54"
status: draft
updated: 2026-12-24
---

# 13 · Async и Tokio: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Потоки из [модуля 12](../12-concurrency/basics.ru.md) дороги: у каждого свой стек, а ожидание ответа сети занимает целый поток. Для тысяч одновременных ожиданий используют асинхронность (async): функция при ожидании отдаёт поток другим задачам. В Rust механизм устроен иначе, чем в других языках, и требует среды выполнения. К концу модуля читатель умеет:

- писать `async fn` и вызывать её через `.await`;
- объяснить, что будущее (future) ленивое;
- запускать задачи параллельно: `join!`, `spawn`, `JoinSet`;
- ограничивать число одновременных задач и время ожидания: `Semaphore`, `timeout`, `select!`.

## Модель: официант с несколькими столами

**Будущее (future)** — значение «работа, которая когда-нибудь завершится», это объект с методом `poll`. `async fn` возвращает такое будущее, но ничего не запускает. **Среда выполнения (runtime)**, здесь `tokio`, — официант: опрашивает будущие, а когда одно ожидает ввод-вывод (`.await`), переходит к другому. Поэтому один поток обслуживает множество задач. **Задача (task)** — будущее, переданное среде через `tokio::spawn`: она живёт независимо. Правило: между `.await` код не должен блокировать поток, иначе встают все столы.

```mermaid
flowchart LR
  F["async fn call → Future (lazy)"] -->|".await / spawn"| R["tokio runtime"]
  R --> P["poll"]
  P -->|"Pending: I/O not ready"| R
  P -->|"Ready(value)"| D["result"]
```

## Подключение и первый запуск

```toml
[dependencies]
tokio = { version = "1", features = ["full"] }
```

`#[tokio::main]` создаёт runtime и выполняет на нём тело `main`.

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::time::sleep;

async fn fetch(id: u32) -> String {
    sleep(Duration::from_millis(10)).await;
    format!("user {id}")
}

#[tokio::main]
async fn main() {
    println!("{}", fetch(1).await);
}
```

```console
$ cargo run -q
user 1
```

## Future ленив

`src/main.rs`:

```rust
async fn greet() {
    println!("inside");
}

#[tokio::main]
async fn main() {
    let future = greet(); // nothing has run yet
    println!("created");
    future.await;
}
```

```console
$ cargo run -q
created
inside
```

Это отличается от `Task` в C# и от горутин: вызов функции ничего не запускает.

## Последовательно и одновременно

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::time::{Instant, sleep};

async fn step(name: &str, ms: u64) -> &str {
    println!("{name} starts");
    sleep(Duration::from_millis(ms)).await;
    println!("{name} ends");
    name
}

#[tokio::main(flavor = "current_thread")]
async fn main() {
    let start = Instant::now();
    step("a", 100).await;
    step("b", 100).await;
    println!(
        "one after another: {}",
        start.elapsed() >= Duration::from_millis(200)
    );

    let start = Instant::now();
    let pair = tokio::join!(step("slow", 100), step("fast", 50));
    println!("{pair:?}");
    println!("together: {}", start.elapsed() < Duration::from_millis(150));
}
```

```console
$ cargo run -q
a starts
a ends
b starts
b ends
one after another: true
slow starts
fast starts
fast ends
slow ends
("slow", "fast")
together: true
```

`join!` опрашивает несколько future в одной задаче. Это конкурентность без дополнительных потоков.

## Задачи

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::task::JoinSet;
use tokio::time::sleep;

#[tokio::main]
async fn main() {
    let handle = tokio::spawn(async { 6 * 7 });
    println!("{}", handle.await.unwrap());

    let mut set = JoinSet::new();
    for ms in [60, 20, 40] {
        set.spawn(async move {
            sleep(Duration::from_millis(ms)).await;
            ms
        });
    }
    while let Some(done) = set.join_next().await {
        print!("{} ", done.unwrap()); // in completion order
    }
    println!();
}
```

```console
$ cargo run -q
42
20 40 60 
```

`tokio::spawn` отдаёт future в runtime: задача выполняется самостоятельно, возможно в другом потоке.

## Сценарий: параллельные запросы с лимитом и таймаутом

Нужно получить четыре элемента. Одновременно допускается не больше двух запросов, а каждому даётся 100 мс. Элемент 3 «зависает». Файл `Cargo.toml` — как в разделе выше.

```rust
use std::time::Duration;
use tokio::sync::Semaphore;
use tokio::task::JoinSet;
use tokio::time::{sleep, timeout};
use std::sync::Arc;

async fn fetch(id: u32) -> Result<String, String> {
    // Pretend that item 3 hangs.
    let delay = if id == 3 { 500 } else { 20 * id as u64 };
    sleep(Duration::from_millis(delay)).await;
    Ok(format!("item {id}"))
}

#[tokio::main]
async fn main() {
    // At most two requests at a time, each with its own deadline.
    let limit = Arc::new(Semaphore::new(2));
    let mut set = JoinSet::new();
    for id in 1..=4 {
        let limit = Arc::clone(&limit);
        set.spawn(async move {
            let _permit = limit.acquire().await.unwrap();
            match timeout(Duration::from_millis(100), fetch(id)).await {
                Ok(Ok(text)) => format!("{text}: ok"),
                Ok(Err(e)) => format!("item {id}: error {e}"),
                Err(_) => format!("item {id}: timed out"),
            }
        });
    }
    let mut results = Vec::new();
    while let Some(done) = set.join_next().await {
        results.push(done.unwrap());
    }
    results.sort();
    for line in results {
        println!("{line}");
    }

    // select! takes the first branch to finish and drops the other future.
    tokio::select! {
        v = fetch(1) => println!("fetch won: {v:?}"),
        _ = sleep(Duration::from_millis(5)) => println!("timer won"),
    }
}
```

```console
$ cargo run -q
item 1: ok
item 2: ok
item 3: timed out
item 4: ok
timer won
```

Блокирующий вызов внутри `async` останавливает всех:

```rust
use std::time::Duration;

#[tokio::main(flavor = "current_thread")]
async fn main() {
    let ticker = tokio::spawn(async {
        for i in 0..3 {
            println!("tick {i}");
            tokio::time::sleep(Duration::from_millis(10)).await;
        }
    });
    // Blocks the only thread: the ticker cannot run until this returns.
    std::thread::sleep(Duration::from_millis(100));
    println!("blocking done");
    ticker.await.unwrap();
}
```

```console
$ cargo run -q
blocking done
tick 0
tick 1
tick 2
```

### Разбор

- `Semaphore::new(2)` выдаёт два разрешения; остальные задачи ждут в `acquire()`. Задача — это `async`-блок, поэтому ожидание не занимает поток.
- `timeout(100 мс, fetch(id))` возвращает `Err`, если будущее не завершилось вовремя: элемент 3 получает `timed out`, остальные — `ok`. Отменённое будущее просто отбрасывается.
- `select!` ждёт первое из двух будущих и отбрасывает второе; здесь `fetch(1)` занимает 20 мс, а таймер 5 мс, поэтому выигрывает таймер (`timer won`).
- Во втором примере `std::thread::sleep` держит единственный поток, и задача `ticker` не начинается: `tick 0` печатается только после `blocking done`. Блокирующую работу выносят в `spawn_blocking` или используют `tokio::time::sleep`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| тысячи соединений, ожидание сети и файлов | `async` + `tokio` | поток на соединение |
| несколько запросов одновременно, дождаться всех | `join!` / `JoinSet` | последовательные `.await` |
| ограничить параллелизм, срок ожидания | `Semaphore`, `timeout`, `select!` | бесконечное ожидание |
| тяжёлые вычисления на процессоре | потоки или `spawn_blocking` ([модуль 12](../12-concurrency/basics.ru.md)) | долгий цикл внутри `async` |
| простая последовательная утилита | обычный синхронный код | `async` без необходимости |

Сравнение с аналогами: `async/await` знаком из [C#](../../../csharp/modules/10-async-await/overview.ru.md), [Python asyncio](../../../python/modules/14-asyncio/overview.ru.md) и [Go](../../../golang/modules/10-synchronization-and-context/overview.ru.md) (там вместо этого горутины и `context`). В отличие от `Task` в C#, будущее в Rust ленивое и не запускается без `.await` или `spawn`; среды выполнения нет в стандартной библиотеке, её подключают (`tokio`). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что произойдёт, если вызвать `fetch(1);` без `.await` и `spawn`?
2. Почему `join!(step("slow", 100), step("fast", 50))` занимает около 100 мс, а не 150?
3. Что изменится в сценарии, если заменить `Semaphore::new(2)` на `Semaphore::new(4)`?

<details>
<summary>Ответы</summary>

1. Ничего: будущее создано, но не опрошено, поэтому тело не выполнится (компилятор предупредит о неиспользованном значении).
2. Будущие опрашиваются в одной задаче одновременно: ожидания перекрываются, и общее время — максимальное из двух, а не сумма.
3. Все четыре запроса стартуют сразу; результат тот же, но задачи не ждут разрешения. Элемент 3 всё равно получит `timed out`.

</details>

## Итоги

- `async fn` возвращает ленивое будущее; оно выполняется, только когда его `.await` или передали в `spawn`.
- Среда выполнения (`tokio`) опрашивает будущие и освобождает поток при ожидании ввода-вывода.
- `join!` ждёт несколько будущих в одной задаче, `spawn` и `JoinSet` создают независимые задачи.
- `timeout`, `select!` и `Semaphore` ограничивают время и параллелизм; отменённое будущее отбрасывается.
- Блокирующий вызов внутри `async` останавливает все задачи на потоке: используйте `spawn_blocking`.

**Дальше:** как читать и писать файлы и преобразовывать данные в JSON — ввод-вывод и `serde` — в [модуле 14](../14-io-and-serde/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
