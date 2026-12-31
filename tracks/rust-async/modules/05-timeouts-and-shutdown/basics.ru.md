---
title: "05 · Таймауты и остановка: базовая теория"
lang: ru
track: rust-async
kind: module
doc: basics
slug: 05-timeouts-and-shutdown
part: 2
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 05 · Таймауты и остановка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-select-and-cancellation/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Банк, через который платят в «Лавке чая», иногда не отвечает, а сервис время от времени перезапускают. В обоих случаях нужно вовремя прекратить ждать. [Отмена](../04-select-and-cancellation/basics.ru.md) уже известна; здесь она применяется к целой программе. К концу модуля читатель умеет:

- ограничивать время операции;
- просить задачи остановиться;
- дожидаться их завершения.

## Модель: закрытие лавки

Вечером хозяин объявляет «закрываемся» — новых гостей не пускают, а начатые заказы доделывают. Потом он обходит зал и запирает дверь. **Корректная остановка** (graceful shutdown) устроена так же: сигнал, завершение начатого, ожидание, выход. Выключить свет сразу — тоже остановка, но гости останутся без чая.

```mermaid
sequenceDiagram
  participant M as main
  participant K as kitchen
  participant D as delivery
  M->>K: cancel()
  M->>D: cancel()
  K-->>M: saved, finished
  D-->>M: saved, finished
  M->>M: exit
```

## Подготовка

Проект из [модуля 02](../02-runtime-and-tasks/basics.ru.md) и крейт `tokio-util`: `cargo add tokio-util --features rt`.

## Предел времени

```rust
use std::time::Duration;
use tokio::time::{sleep, timeout};

async fn payment(delay: u64) -> Result<u32, &'static str> {
    sleep(Duration::from_millis(delay)).await;
    if delay == 20 { Err("card declined") } else { Ok(450) }
}

#[tokio::main]
async fn main() {
    for delay in [10, 20, 500] {
        match timeout(Duration::from_millis(100), payment(delay)).await {
            Ok(Ok(amount)) => println!("paid {amount}"),
            Ok(Err(reason)) => println!("refused: {reason}"),
            Err(_) => println!("no answer in 100 ms"),
        }
    }
}
```

```text
paid 450
refused: card declined
no answer in 100 ms
```

Разбор:

- `timeout` добавляет внешний `Result`: `Err` означает «не успели», а `Ok` содержит результат самой операции.
- Поэтому три исхода различаются: оплата, отказ банка, молчание банка.
- По истечении времени будущее `payment` уничтожено. Но если запрос уже дошёл до банка, деньги могли списаться: отмена действует только на нашей стороне. Повторять такую операцию можно лишь с ключом идемпотентности.

## Остановка задач

```rust
use std::time::Duration;
use tokio::time::sleep;
use tokio_util::sync::CancellationToken;
use tokio_util::task::TaskTracker;

async fn worker(name: &'static str, step: u64, stop: CancellationToken) {
    let mut done = 0;
    loop {
        tokio::select! {
            _ = stop.cancelled() => break,
            _ = sleep(Duration::from_millis(step)) => done += 1,
        }
    }
    sleep(Duration::from_millis(step / 10)).await; // save the results
    println!("{name}: finished after {done} orders");
}

#[tokio::main]
async fn main() {
    let stop = CancellationToken::new();
    let tracker = TaskTracker::new();
    tracker.spawn(worker("kitchen", 100, stop.clone()));
    tracker.spawn(worker("delivery", 200, stop.clone()));
    tracker.close(); // no more tasks

    sleep(Duration::from_millis(450)).await; // in a service: the stop signal
    println!("stopping");
    stop.cancel();
    tracker.wait().await;
    println!("bye");
}
```

```text
stopping
kitchen: finished after 4 orders
delivery: finished after 2 orders
bye
```

Разбор:

- **Токен отмены** (`CancellationToken`) — общий флажок. Копии токена видят один и тот же флажок.
- `stop.cancelled()` — будущее, которое готово после вызова `cancel`. Оно стоит ветвью в `select!`.
- После выхода из цикла задача дописывает результаты: сигнал её не прерывает. Для этого он и нужен вместо `abort`.
- **`TaskTracker`** считает живые задачи. `wait` вернётся, когда трекер закрыт и все задачи завершены.

Без `tracker.wait()` функция `main` закончилась бы сразу после `cancel`, а вместе с ней исполнитель и все задачи.

## Когда использовать

| Критерий | `CancellationToken` | `abort` | уничтожить канал |
|---|---|---|---|
| задача успевает убрать за собой | да | нет | да |
| нужна помощь самой задачи | да | нет | да |
| много задач сразу | да | по одной или `JoinSet` | только читатели канала |

Ближайший родственник — [`CancellationToken` в C#](../../../csharp/modules/10-async-await/overview.ru.md), а в Go — [`context`](../../../golang/modules/10-synchronization-and-context/overview.ru.md).

## Попробуйте сами

<details>
<summary>Удалите `tracker.close()`. Что произойдёт?</summary>


`wait` не вернётся никогда: открытый трекер ждёт, что в него добавят новые задачи.


</details>

<details>
<summary>Замените `stop.cancel()` на `drop(stop)`. Остановятся ли задачи?</summary>


Нет: уничтожение токена ничего не сообщает. Для этого есть `drop_guard()`, который вызывает `cancel` при уничтожении.


</details>

## Ошибки новичка

- ❌ Сетевой вызов без предела времени → ✅ `timeout` вокруг каждого.
- ❌ Считать, что после таймаута на сервере ничего не произошло → ✅ исход неизвестен.
- ❌ `cancel()` без ожидания → ✅ `cancel`, затем `wait`.

## Итоги

- `timeout` возвращает `Err`, если время вышло.
- Токен просит, задача завершается сама.
- `TaskTracker` позволяет дождаться всех.
- Остановка состоит из сигнала и ожидания.

**Дальше:** что делать, когда значения приходят одно за другим: [модуль 06](../06-streams/overview.ru.md).

## Связанные материалы

- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [context и синхронизация (Go)](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Tokio: graceful shutdown](https://tokio.rs/tokio/topics/shutdown)
- [timeout](https://docs.rs/tokio/1/tokio/time/fn.timeout.html)
- [CancellationToken](https://docs.rs/tokio-util/0.7/tokio_util/sync/struct.CancellationToken.html)
- [TaskTracker](https://docs.rs/tokio-util/0.7/tokio_util/task/task_tracker/struct.TaskTracker.html)
