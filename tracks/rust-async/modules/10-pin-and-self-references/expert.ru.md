---
title: "10 · Pin и самоссылки: экспертная теория"
lang: ru
track: rust-async
kind: module
doc: expert
slug: 10-pin-and-self-references
part: 3
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# 10 · Pin и самоссылки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Точный контракт

Для `T: !Unpin` закреплённое значение обязано:

1. не менять адрес до вызова `drop`;
2. не терять память (не освобождать и не переписывать её), пока `drop` не выполнен.

Второй пункт называют гарантией уничтожения. На неё опираются структуры, чей адрес записан в чужом списке: в `drop` они себя оттуда вычёркивают. `std::mem::forget` для значения в `Box` законен: память просто останется занятой.

| Операция | Безопасна | Условие |
|---|---|---|
| `Pin::new(&mut x)` | да | `T: Unpin` |
| `pin!(x)`, `Box::pin(x)` | да | — |
| `pin.get_mut()` | да | `T: Unpin` |
| `pin.set(new)` | да | старое значение уничтожается на месте |
| `Pin::new_unchecked`, `get_unchecked_mut` | `unsafe` | контракт соблюдаете вы |

## Свой тип с самоссылкой

`PhantomPinned` в поле отнимает у типа `Unpin`. Ссылку хранят как сырой указатель и заполняют после закрепления. Это `unsafe`, и в прикладном коде почти всегда есть замена: хранить индекс вместо ссылки, держать данные в `Arc`, взять крейт `ouroboros` или `self_cell`.

## Структурное закрепление

Для каждого поля автор типа решает, закреплено ли оно вместе со структурой. Решив «да» (`#[pin]`), он обещает: не двигать поле, не двигать его в `Drop`, не выдавать `&mut` на него и давать `Unpin` структуре, только если `Unpin` само поле. Макрос `pin_project!` всё это проверяет и запрещает обычный `impl Drop`: вместо него — `PinnedDrop`.

## Подвохи

- `Pin<&mut T>` не `Copy`. Второй вызов `future.poll(cx)` без `as_mut()` даст «use of moved value».
- `mem::swap` двух закреплённых `!Unpin` значений невозможен безопасным кодом: для него нужны `&mut T`.
- `Option<Pin<Box<F>>>` удобно опрашивать через `as_mut()`: `Option<Pin<&mut F>>` получают методом `as_pin_mut` у `Pin<&mut Option<F>>`.
- `Pin` не имеет отношения к закреплению потоков за ядрами и к `GCHandle` в C#.
- Опрашивать завершённое будущее нельзя: `async`-блок паникует. `fuse()` делает повторный опрос безопасным.

## Вопросы с собеседований

<details>
<summary>Почему `poll` принимает `Pin<&mut Self>`?</summary>


Будущее может ссылаться на свои поля, и перемещение испортило бы ссылки.


</details>

<details>
<summary>Можно ли перемещать будущее до опроса?</summary>


Да, самоссылок ещё нет.


</details>

<details>
<summary>Что такое `Unpin`?</summary>


Маркер: значению не вредит перемещение, даже если оно закреплено.


</details>

<details>
<summary>У каких типов нет `Unpin`?</summary>


У `async`-блоков и функций, у типов с `PhantomPinned` и содержащих их.


</details>

<details>
<summary>Чем `pin!` отличается от `Box::pin`?</summary>


Стек или куча; первое нельзя вернуть из функции.


</details>

<details>
<summary>Почему `Pin<Box<F>>` — `Unpin`?</summary>


Двигается указатель, а не значение в куче.


</details>

<details>
<summary>Что такое проекция?</summary>


Получение закреплённой или обычной ссылки на поле закреплённой структуры.


</details>

<details>
<summary>Зачем `as_mut()`?</summary>


Одолжить `Pin` на вызов и не потерять его.


</details>

<details>
<summary>Гарантирует ли `Pin` вызов `drop`?</summary>


Нет, но память не будет использована повторно, пока `drop` не выполнен.


</details>

<details>
<summary>Как обойтись без самоссылок в своей структуре?</summary>


Индексы, `Arc`, разделение данных и ссылающейся части.


</details>

## Чек-лист code review

- `unsafe` вокруг `Pin` отсутствует или обоснован.
- Свои будущие построены на `pin-project-lite` или `Pin<Box<…>>`.
- `Pending` возвращается, только если кто-то разбудит задачу.
- Нет лишних `Box::pin` на горячем пути.
- Завершённое будущее не опрашивается снова.

## Связанные материалы

- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [unsafe и FFI (Rust)](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [Времена жизни (Rust)](../../../rust/modules/09-lifetimes/overview.ru.md)

## Источники

- [std::pin: the drop guarantee](https://doc.rust-lang.org/std/pin/index.html#subtle-details-and-the-drop-guarantee)
- [PhantomPinned](https://doc.rust-lang.org/std/marker/struct.PhantomPinned.html)
- [self_cell](https://docs.rs/self_cell/latest/self_cell/)
