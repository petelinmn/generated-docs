---
title: "01 · Future и исполнитель: экспертная теория"
lang: ru
track: rust-async
kind: module
doc: expert
slug: 01-futures-and-executor
part: 1
tags: [rust, async-await, future, waker, executor]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# 01 · Future и исполнитель: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Контракт poll

| Правило | Что будет при нарушении |
|---|---|
| не блокировать поток | остальные задачи потока стоят |
| вернув `Pending`, обеспечить `wake` | задача зависнет |
| помнить последний переданный `Waker` | пробуждение уйдёт не той задаче |
| после `Ready` не опрашивать снова | поведение не определено контрактом трейта: паника, зависание; не нарушение безопасности памяти |
| лишнее пробуждение допустимо | `poll` должен перепроверять готовность |

## Подвохи

- `Future` не гарантирует, что `poll` вызовут после каждого `wake` ровно один раз.
- Переменная с деструктором, объявленная до `await`, живёт до конца области видимости и попадает в будущее, даже если больше не используется.
- `std::sync::MutexGuard` через `await` делает будущее не `Send`.
- Рекурсивная `async fn` требует упаковки: `Box::pin`.
- Брошенное (dropped) будущее просто перестаёт выполняться на текущем `await`.

## Вопросы с собеседований

<details>
<summary>Что делает вызов `async fn`?</summary>


Создаёт будущее, тело не выполняется.


</details>

<details>
<summary>Что вернуть из `poll`, если результата нет?</summary>


`Pending`, предварительно сохранив `Waker`.


</details>

<details>
<summary>Зачем `Waker`?</summary>


Чтобы исполнитель не опрашивал всех непрерывно.


</details>

<details>
<summary>Есть ли в стандартной библиотеке исполнитель?</summary>


Нет.


</details>

<details>
<summary>Во что компилируется `async fn`?</summary>


В конечный автомат.


</details>

<details>
<summary>От чего зависит размер будущего?</summary>


От данных, переживающих `await`.


</details>

<details>
<summary>Зачем `Pin`?</summary>


Будущее может ссылаться на собственные поля, поэтому его нельзя перемещать.


</details>

<details>
<summary>Можно ли опрашивать после `Ready`?</summary>


Нет.


</details>

<details>
<summary>Что значит «кооперативная многозадачность»?</summary>


Задача отдаёт управление сама.


</details>

<details>
<summary>Как отменить будущее?</summary>


Уничтожить его.


</details>

## Чек-лист code review

- В `poll` нет блокирующих вызовов.
- Перед `Pending` сохранён актуальный `Waker`.
- Крупные массивы не живут через `await`.
- Нет защитника блокировки через `await`.
- Каждое будущее ожидается или запускается.

## Связанные материалы

- [Runtime и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Async и Tokio (Rust)](../../../rust/modules/13-async-and-tokio/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [Future::poll](https://doc.rust-lang.org/std/future/trait.Future.html#tymethod.poll)
- [std::task::Wake](https://doc.rust-lang.org/std/task/trait.Wake.html)
