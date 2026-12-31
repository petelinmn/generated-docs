---
title: "02 · Runtime и задачи: экспертная теория"
lang: ru
track: rust-async
kind: module
doc: expert
slug: 02-runtime-and-tasks
part: 1
tags: [rust, tokio, runtime, tasks, spawn-blocking]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 02 · Runtime и задачи: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Как runtime делит время

- Каждый рабочий поток многопоточного runtime имеет свою очередь и может забирать задачи у других (work stealing).
- У задачи есть бюджет кооперации: ресурсы Tokio периодически возвращают `Pending`, чтобы постоянно готовая задача не заняла поток навсегда.
- Обычный вычислительный цикл без ресурсов Tokio бюджет не расходует; добавляйте `yield_now` или выносите его.

## Подвохи

- `abort` действует только на `await`: задача в вычислении продолжит до него.
- Уже запущенную работу `spawn_blocking` прервать нельзя.
- Пул блокирующих потоков большой, но не бесконечный: тяжёлые вычисления ограничивайте сами.
- `#[tokio::main]` при завершении `main` уничтожает runtime, и незавершённые задачи отбрасываются.
- `block_on` внутри runtime вызывает панику.
- `!Send`-задачи запускают через `LocalSet` и `spawn_local`.

## Вопросы с собеседований

<details>
<summary>Чем задача отличается от потока?</summary>


Дешевле и переключается кооперативно.


</details>

<details>
<summary>`join!` или `spawn`?</summary>


`join!` — в одной задаче, `spawn` — независимо.


</details>

<details>
<summary>Что будет при `drop(JoinHandle)`?</summary>


Задача продолжится.


</details>

<details>
<summary>А при `drop(JoinSet)`?</summary>


Задачи будут прерваны.


</details>

<details>
<summary>Почему `spawn` требует `Send`?</summary>


Задача может переехать между потоками.


</details>

<details>
<summary>Что делать с блокирующим вызовом?</summary>


`spawn_blocking`.


</details>

<details>
<summary>Что происходит с паникой в задаче?</summary>


Возвращается как `JoinError`.


</details>

<details>
<summary>Как ограничить параллельность?</summary>


Семафором или `buffer_unordered`.


</details>

<details>
<summary>Что такое work stealing?</summary>


Свободный поток забирает задачи из чужой очереди.


</details>

<details>
<summary>Что происходит с задачами после `main`?</summary>


Отбрасываются вместе с runtime.


</details>

## Чек-лист code review

- Нет блокирующих вызовов в асинхронном коде.
- `JoinHandle` ожидается или отсоединение намеренно.
- Число одновременных задач ограничено.
- Долгие циклы уступают управление.
- Работа не теряется при выходе из `main`.

## Связанные материалы

- [Future и исполнитель](../01-futures-and-executor/overview.ru.md)
- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Многопоточность (Rust)](../../../rust/modules/12-concurrency/overview.ru.md)

## Источники

- [Cooperative task scheduling](https://docs.rs/tokio/1/tokio/task/coop/)
- [LocalSet](https://docs.rs/tokio/1/tokio/task/struct.LocalSet.html)
- [spawn_blocking](https://docs.rs/tokio/1/tokio/task/fn.spawn_blocking.html)
