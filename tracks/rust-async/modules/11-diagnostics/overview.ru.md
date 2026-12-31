---
title: "11 · Диагностика и производительность"
lang: ru
track: rust-async
kind: module
doc: overview
slug: 11-diagnostics
part: 3
levels: [1, 2, 3, 4]
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# 11 · Диагностика и производительность

🌐 **Русский** · [English](overview.en.md)

> Асинхронная программа чаще всего ломается двумя способами: одна задача заняла поток или все чего-то ждут. Журнал с контекстом, метрики и сторожевой таймер показывают, что именно.

## Коротко

Модуль разбирает поиск блокировок и зависаний, `tracing` со спанами, метрики Tokio и tokio-console.

## Ключевые идеи

- Стек вызовов не показывает, чего ждёт задача: она лежит в памяти, а не на стеке.
- Спан (span) связывает записи журнала с заказом, даже когда задачи чередуются.
- Долгий код без `await` останавливает соседей.
- Две задачи, берущие замки в разном порядке, замирают навсегда.
- Измерение идёт раньше настройки.

## Минимальный пример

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

## Когда использовать и когда нет

| Симптом | Инструмент |
|---|---|
| все ответы внезапно медленны | сторожевой таймер, поиск блокирующего кода |
| один запрос завис | спаны, таймауты |
| растёт память | число живых задач, длины очередей |
| высокая загрузка процессора | профилировщик |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | симптомы, журнал с контекстом, поиск блокировки |
| [2. Продвинутая теория](advanced.ru.md) | метрики исполнителя, взаимная блокировка, tokio-console |
| [3. Экспертная теория](expert.ru.md) | бюджет опросов, настройка исполнителя, профилирование, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 11-diagnostics level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 11-diagnostics level 6` |

## Связанные материалы

- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Производительность и память (Rust)](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)
