---
title: "02 · Runtime и задачи: базовая теория"
lang: ru
track: rust-async
kind: module
doc: basics
slug: 02-runtime-and-tasks
part: 1
tags: [rust, tokio, runtime, tasks, spawn-blocking]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 02 · Runtime и задачи: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-futures-and-executor/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Оформляя заказ, «Лавка чая» проверяет склад по каждому товару и отправляет письмо. Проверки можно вести одновременно, а письмо — не заставлять покупателя ждать. К концу модуля читатель умеет:

- запускать ожидания одновременно;
- создавать задачи и собирать результаты;
- не останавливать runtime блокирующим кодом.

## Модель: очередь задач и рабочие потоки

**Runtime** — исполнитель из [модуля 01](../01-futures-and-executor/basics.ru.md) с таймерами и сетью. **Задача** (task) — лёгкий аналог потока: будущее, которое runtime опрашивает сам.

```mermaid
flowchart LR
  S[tokio::spawn] --> Q[task queue]
  Q --> W1[worker thread 1]
  Q --> W2[worker thread 2]
  R[reactor: timers, network] -->|wake| Q
```

## Подготовка

```bash
cargo new learn && cd learn
cargo add tokio --features full
```

Каждая программа модуля целиком заменяет `src/main.rs`. `#[tokio::main]` создаёт runtime и выполняет на нём `main`.

## По очереди и одновременно

```rust
use std::time::{Duration, Instant};
use tokio::time::sleep;

async fn check(tea: &'static str) -> &'static str {
    sleep(Duration::from_millis(100)).await;
    tea
}

#[tokio::main]
async fn main() {
    let start = Instant::now();
    let a = check("sencha").await;
    let b = check("assam").await;
    println!("one by one: {a} {b}, at least 200 ms: {}", start.elapsed().as_millis() >= 200);

    let start = Instant::now();
    let (a, b) = tokio::join!(check("sencha"), check("assam"));
    println!("join!: {a} {b}, under 190 ms: {}", start.elapsed().as_millis() < 190);
}
```

```text
one by one: sencha assam, at least 200 ms: true
join!: sencha assam, under 190 ms: true
```

Два `await` подряд — это сумма задержек. `join!` опрашивает оба будущих в текущей задаче, поэтому общее время близко к самой долгой задержке.

## Задачи

```rust
use std::time::Duration;
use tokio::task::JoinSet;
use tokio::time::sleep;

async fn check(id: u64) -> u64 {
    sleep(Duration::from_millis(30 * id)).await;
    id * 10
}

#[tokio::main]
async fn main() {
    let handle = tokio::spawn(async {
        println!("spawned task runs on its own");
        7
    });
    sleep(Duration::from_millis(20)).await;
    println!("main awaits the handle: {}", handle.await.unwrap());

    let mut set = JoinSet::new();
    for id in [3, 1, 2] {
        set.spawn(check(id));
    }
    while let Some(result) = set.join_next().await {
        println!("finished: {}", result.unwrap());
    }

    let broken = tokio::spawn(async {
        if true {
            panic!("broken order");
        }
    });
    let error = broken.await.unwrap_err();
    println!("is_panic: {}, the program goes on", error.is_panic());
}
```

```text
spawned task runs on its own
main awaits the handle: 7
finished: 10
finished: 20
finished: 30
is_panic: true, the program goes on
```

Разбор:

- Задача начала работать сразу после `spawn`, не дожидаясь `handle.await`.
- `JoinSet` отдаёт результаты **по мере готовности**: 10, 20, 30, хотя запускались 3, 1, 2.
- Паника в задаче не роняет программу: она приходит как ошибка в `await`.

## Блокирующий код

**Блокирующий вызов** занимает поток и не возвращает управление: `std::thread::sleep`, синхронное чтение большого файла, долгие вычисления.

```rust
use std::sync::Arc;
use std::sync::atomic::{AtomicU32, Ordering};
use std::time::Duration;

async fn ticks_during(blocking_properly: bool) -> u32 {
    let ticks = Arc::new(AtomicU32::new(0));
    let counter = ticks.clone();
    let ticker = tokio::spawn(async move {
        loop {
            tokio::time::sleep(Duration::from_millis(10)).await;
            counter.fetch_add(1, Ordering::Relaxed);
        }
    });
    tokio::task::yield_now().await; // let the ticker start

    let work = || std::thread::sleep(Duration::from_millis(200));
    if blocking_properly {
        tokio::task::spawn_blocking(work).await.unwrap();
    } else {
        work();
    }
    ticker.abort();
    ticks.load(Ordering::Relaxed)
}

#[tokio::main(flavor = "current_thread")]
async fn main() {
    println!("thread::sleep in async, ticks: {}", ticks_during(false).await);
    println!("spawn_blocking, ticks > 5: {}", ticks_during(true).await > 5);
}
```

```text
thread::sleep in async, ticks: 0
spawn_blocking, ticks > 5: true
```

На runtime с одним потоком за 200 мс блокировки не прошло ни одного тика: задача с таймером не получала управления. `spawn_blocking` выполняет работу на отдельном пуле потоков, и остальные задачи продолжаются.

## Когда использовать

| Критерий | `join!` | `spawn` |
|---|---|---|
| где выполняется | в текущей задаче | отдельная задача |
| параллельно на ядрах | нет | возможно |
| заимствование локальных переменных | да | нет (`'static`) |
| переживает вызывающего | нет | да |

Для вычислений на всех ядрах удобнее потоки или `rayon` ([модуль 12 Rust](../../../rust/modules/12-concurrency/overview.ru.md)).

## Попробуйте сами

<details>
<summary>Во второй программе уберите `sleep` перед `handle.await`. Изменится ли порядок двух строк?</summary>


Нет: сообщение из задачи печатается раньше, чем `await` вернёт её результат. Но порядок с любыми другими действиями `main` уже не гарантирован.


</details>

<details>
<summary>В первой программе замените `join!` на `spawn` двух задач. Что изменится?</summary>


Время останется около 100 мс, но нужно ждать два `JoinHandle`, а аргументы должны быть `'static`.


</details>

## Ошибки новичка

- ❌ `std::thread::sleep` в `async` → ✅ `tokio::time::sleep`.
- ❌ `spawn` там, где хватает `join!` → ✅ меньше задач — проще отмена и ошибки.
- ❌ Игнорировать `JoinHandle` → ✅ паника задачи пройдёт незамеченной для вызывающего.

## Итоги

- Одновременность получают `join!` или `spawn`.
- `JoinSet` отдаёт результаты по готовности.
- Паника задачи — это `Err` у ожидающего.
- Блокирующее — в `spawn_blocking`.

**Дальше:** как задачам обмениваться данными: [модуль 03](../03-channels-and-sync/overview.ru.md).

## Связанные материалы

- [Future и исполнитель](../01-futures-and-executor/overview.ru.md)
- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Многопоточность (Rust)](../../../rust/modules/12-concurrency/overview.ru.md)

## Источники

- [Tokio: spawning](https://tokio.rs/tokio/tutorial/spawning)
- [tokio::task](https://docs.rs/tokio/1/tokio/task/)
- [JoinSet](https://docs.rs/tokio/1/tokio/task/struct.JoinSet.html)
