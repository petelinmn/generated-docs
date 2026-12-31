---
title: "02 · Runtime и задачи"
lang: ru
track: rust-async
kind: module
doc: overview
slug: 02-runtime-and-tasks
part: 1
levels: [1, 2, 3, 4]
tags: [rust, tokio, runtime, tasks, spawn-blocking]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 02 · Runtime и задачи

🌐 **Русский** · [English](overview.en.md)

> Runtime Tokio — это исполнитель, таймеры и ввод-вывод. Задача (task) — будущее, отданное ему на самостоятельное выполнение.

## Коротко

Модуль разбирает, чем `join!` отличается от `spawn`, как собирать результаты и что делать с блокирующим кодом.

## Ключевые идеи

- `await` по очереди выполняет работу последовательно.
- `join!` ведёт будущие одновременно внутри одной задачи.
- `spawn` создаёт независимую задачу.
- Блокирующий код останавливает поток runtime.
- Брошенный `JoinHandle` не отменяет задачу, брошенный `JoinSet` отменяет.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| несколько ожиданий с результатом здесь же | `join!` |
| независимая работа | `spawn` |
| переменное число задач | `JoinSet` |
| блокирующий вызов | `spawn_blocking` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `spawn`, `JoinHandle`, `JoinSet`, блокирующий код |
| [2. Продвинутая теория](advanced.ru.md) | виды runtime, `Send + 'static`, ограничение параллельности |
| [3. Экспертная теория](expert.ru.md) | бюджет задач, `LocalSet`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 02-runtime-and-tasks level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 02-runtime-and-tasks level 6` |

## Связанные материалы

- [Future и исполнитель](../01-futures-and-executor/overview.ru.md)
- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Многопоточность (Rust)](../../../rust/modules/12-concurrency/overview.ru.md)
