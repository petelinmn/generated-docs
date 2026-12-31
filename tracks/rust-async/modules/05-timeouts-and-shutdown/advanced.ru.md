---
title: "05 · Таймауты и остановка: продвинутая теория"
lang: ru
track: rust-async
kind: module
doc: advanced
slug: 05-timeouts-and-shutdown
part: 2
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 05 · Таймауты и остановка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Общий срок

Покупателю всё равно, на каком шаге прошло время: ответ нужен за 150 мс. Если дать каждому из трёх шагов по 150 мс, ожидание растянется до 450. **Срок** (deadline) — момент времени, общий для всех шагов:

```rust
use std::time::Duration;
use tokio::time::{Instant, sleep, timeout_at};

async fn step(name: &str, millis: u64) {
    sleep(Duration::from_millis(millis)).await;
    println!("{name} done");
}

#[tokio::main]
async fn main() {
    let deadline = Instant::now() + Duration::from_millis(150);
    for (name, millis) in [("stock", 60), ("payment", 60), ("receipt", 60)] {
        if timeout_at(deadline, step(name, millis)).await.is_err() {
            println!("{name}: out of time");
            break;
        }
    }
}
```

```text
stock done
payment done
receipt: out of time
```

Третий шаг получил остаток, 30 мс, и не уложился.

## Дерево токенов

```rust
use tokio_util::sync::CancellationToken;

fn main() {
    let shop = CancellationToken::new();
    let online = shop.child_token();
    let hall = shop.child_token();

    online.cancel();
    println!("online {} hall {} shop {}", online.is_cancelled(), hall.is_cancelled(), shop.is_cancelled());
    shop.cancel();
    println!("online {} hall {} shop {}", online.is_cancelled(), hall.is_cancelled(), shop.is_cancelled());
}
```

```text
online true hall false shop false
online true hall true shop true
```

Отмена идёт от родителя к детям, но не обратно. Так закрывают одно соединение, не трогая сервис, а при остановке сервиса — всё сразу.

## Предел на остановку

Одна зависшая задача не должна держать весь процесс: оркестратор всё равно убьёт его через отведённое время (в Kubernetes по умолчанию 30 секунд).

```rust
use std::time::Duration;
use tokio::task::JoinSet;
use tokio::time::{sleep, timeout};

#[tokio::main]
async fn main() {
    let mut tasks = JoinSet::new();
    tasks.spawn(async {
        sleep(Duration::from_millis(50)).await;
        "quick"
    });
    tasks.spawn(async {
        sleep(Duration::from_secs(600)).await;
        "stuck"
    });

    let graceful = timeout(Duration::from_millis(200), async {
        while let Some(result) = tasks.join_next().await {
            println!("{} finished", result.unwrap());
        }
    })
    .await;
    if graceful.is_err() {
        println!("time is up, aborting {}", tasks.len());
        tasks.shutdown().await; // abort and wait
    }
    println!("left {}", tasks.len());
}
```

```text
quick finished
time is up, aborting 1
left 0
```

Сначала вежливо, затем принудительно. `shutdown` прерывает оставшиеся задачи и ждёт, пока они уничтожатся.

## Когда таймаут бессилен

```rust
use std::time::{Duration, Instant};
use tokio::time::timeout;

async fn grind() {
    std::thread::sleep(Duration::from_millis(300)); // blocks, no await inside
}

#[tokio::main]
async fn main() {
    let start = Instant::now();
    let result = timeout(Duration::from_millis(50), grind()).await;
    println!("timed out: {}, took over 300 ms: {}", result.is_err(), start.elapsed().as_millis() >= 300);
}
```

```text
timed out: false, took over 300 ms: true
```

`timeout` проверяет время, когда его опрашивают. Синхронный код не возвращает управление, и проверка откладывается. Результат успел раньше проверки, поэтому `timeout` вернул `Ok`: сначала он опрашивает операцию и только потом таймер. Тяжёлую работу выносят в [`spawn_blocking`](../02-runtime-and-tasks/advanced.ru.md).

## Связанные материалы

- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [context и синхронизация (Go)](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [timeout_at](https://docs.rs/tokio/1/tokio/time/fn.timeout_at.html)
- [JoinSet::shutdown](https://docs.rs/tokio/1/tokio/task/struct.JoinSet.html#method.shutdown)
- [Termination of Pods](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
