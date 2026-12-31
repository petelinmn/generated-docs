---
title: "11 · Диагностика и производительность: базовая теория"
lang: ru
track: rust-async
kind: module
doc: basics
slug: 11-diagnostics
part: 3
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# 11 · Диагностика и производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-runtime-and-tasks/basics.ru.md), [модуль 05](../05-timeouts-and-shutdown/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Сервис «Лавки чая» раз в день отвечает по десять секунд, хотя процессор свободен. Отладчик показывает потоки, ждущие системного события: по ним не видно, какой заказ застрял и почему. К концу модуля читатель умеет:

- вести журнал, в котором записи одного заказа связаны;
- отличать блокировку исполнителя от ожидания;
- находить виновника.

## Модель: кухня с одним поваром

Повар ведёт десять блюд и, пока одно варится, занят другим. Жалоба «долго» имеет две причины. Либо повар полчаса режет лук и не смотрит на остальное — **блокировка** (blocking). Либо блюдо ждёт продуктов, которых никто не везёт, — **зависание**. В первом случае стоят все блюда, во втором — одно.

```mermaid
flowchart TD
  S[slow] --> A{everything is slow?}
  A -->|yes| B{is the CPU busy?}
  B -->|one core at 100%| C[computation without await]
  B -->|idle| D[blocking call: file, std mutex, sync HTTP]
  A -->|one request| E{is there a timeout?}
  E -->|no| F[an endless wait: lock, channel, network]
```

## Подготовка

Проект из [модуля 02](../02-runtime-and-tasks/basics.ru.md) и `cargo add tracing tracing-subscriber`.

## Журнал с контекстом

`println!` из ста одновременных задач — каша. Крейт `tracing` добавляет **спан** (span): отрезок работы с именем и полями, внутри которого сделаны записи.

```rust
use tracing::{Instrument, info, info_span, instrument};

#[instrument(skip(card))]
async fn charge(amount: u32, card: &str) -> bool {
    tokio::task::yield_now().await;
    info!(digits = card.len(), "asking the bank");
    amount < 1000
}

#[tokio::main]
async fn main() {
    tracing_subscriber::fmt().without_time().with_ansi(false).with_target(false).init();

    let mut tasks = Vec::new();
    for (order, amount) in [(1, 450), (2, 5000)] {
        let work = async move {
            let paid = charge(amount, "4111111111111111").await;
            info!(paid, "order processed");
        };
        tasks.push(tokio::spawn(work.instrument(info_span!("order", id = order))));
    }
    for task in tasks {
        task.await.unwrap();
    }
}
```

```text
 INFO order{id=1}:charge{amount=450}: asking the bank digits=16
 INFO order{id=1}: order processed paid=true
 INFO order{id=2}:charge{amount=5000}: asking the bank digits=16
 INFO order{id=2}: order processed paid=false
```

Разбор:

- Каждая запись начинается с `order{id=…}`: отобрать всё про заказ 2 можно поиском.
- `#[instrument]` открывает спан на время функции и записывает аргументы. `skip(card)` убирает номер карты: без него он попал бы в журнал.
- `.instrument(span)` прикрепляет спан к будущему. Он открывается при каждом опросе и закрывается, когда задача уступает поток. Поэтому чередование не путает записи.
- Порядок строк от запуска к запуску меняется, связь с заказом — нет.

## Кто занял поток

Сторожевая задача просыпается каждые 20 мс. Если она проснулась позже — поток был занят:

```rust
use std::time::Duration;
use tokio::time::{Instant, MissedTickBehavior, interval};

async fn watchdog() {
    let period = Duration::from_millis(20);
    let mut tick = interval(period);
    tick.set_missed_tick_behavior(MissedTickBehavior::Delay);
    tick.tick().await;
    let mut last = Instant::now();
    loop {
        tick.tick().await;
        let late = last.elapsed().saturating_sub(period);
        if late > Duration::from_millis(100) {
            println!("the runtime was blocked for more than 100 ms");
        }
        last = Instant::now();
    }
}

#[tokio::main(flavor = "current_thread")]
async fn main() {
    tokio::spawn(watchdog());
    tokio::time::sleep(Duration::from_millis(70)).await;

    std::thread::sleep(Duration::from_millis(300)); // the culprit
    tokio::time::sleep(Duration::from_millis(70)).await;

    let work = || std::thread::sleep(Duration::from_millis(300));
    tokio::task::spawn_blocking(work).await.unwrap(); // the cure
    println!("done");
}
```

```text
the runtime was blocked for more than 100 ms
done
```

Разбор:

- `std::thread::sleep` остановил поток, и сторож сообщил об опоздании. На его месте может быть чтение файла, сжатие, синхронный HTTP-клиент.
- Та же работа в [`spawn_blocking`](../02-runtime-and-tasks/advanced.ru.md) сторожа не потревожила.
- Исполнитель здесь однопоточный. На восьми потоках одна блокировка незаметна, а восемь одновременных остановят всё: отсюда «раз в день».

## Когда использовать

| Инструмент | Что видно | Цена |
|---|---|---|
| `tracing` | история запроса | мала, держат всегда |
| сторожевой таймер | факт блокировки | ничтожна |
| `tokio-console` | каждая задача и её опросы | заметна, при отладке |
| профилировщик | где тратится процессор | по требованию |

Для сбора трасс с нескольких сервисов — [наблюдаемость](../../../observability/overview.ru.md).

## Попробуйте сами

<details>
<summary>Замените `.instrument(…)` на `let _guard = span.enter();` внутри `async`-блока. Что испортится?</summary>


Спан останется открытым, пока задача ждёт, и записи другой задачи на том же потоке попадут в чужой заказ. К тому же такое будущее не `Send`, и `spawn` его не примет.


</details>

<details>
<summary>Поменяйте исполнитель сторожевого примера на многопоточный. Появится ли сообщение?</summary>


Скорее всего нет: `main` заблокирует свой поток, а сторож проснётся на другом.


</details>

## Ошибки новичка

- ❌ `span.enter()` через `await` → ✅ `#[instrument]` или `.instrument`.
- ❌ `#[instrument]` на функции с паролем → ✅ `skip` или `skip_all`.
- ❌ «Добавим потоков» → ✅ сначала найти блокировку.

## Итоги

- Медлит всё — ищите блокировку, медлит одно — ожидание.
- Спан связывает записи одного запроса.
- Опоздание таймера выдаёт занятый поток.
- Таймаут превращает зависание в ошибку с местом.

**Дальше:** как строить программу, чтобы таких проблем было меньше: [модуль 12](../12-design-patterns/overview.ru.md).

## Связанные материалы

- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Производительность и память (Rust)](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [Tokio: tracing](https://tokio.rs/tokio/topics/tracing)
- [tracing: instrument](https://docs.rs/tracing/0.1/tracing/attr.instrument.html)
