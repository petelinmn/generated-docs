---
title: "08 · Async в трейтах и замыканиях: экспертная теория"
lang: ru
track: rust-async
kind: module
doc: expert
slug: 08-async-traits-and-closures
part: 2
tags: [rust, async-traits, async-closures, trait-objects, send]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 08 · Async в трейтах и замыканиях: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Размер будущего

Будущее хранит всё, что живёт через `await`. Вложенные будущие лежат внутри внешнего:

```rust
async fn small() -> u8 {
    tokio::task::yield_now().await;
    1
}

async fn big() -> u8 {
    let buffer = [0u8; 4096];
    small().await;
    buffer[0]
}

fn main() {
    println!("small {} bytes", size_of_val(&small()));
    println!("big over 4096: {}", size_of_val(&big()) > 4096);
    println!("boxed {}", size_of_val(&Box::pin(big())));
}
```

```text
small 24 bytes
big over 4096: true
boxed 8
```

Большой буфер на «стеке» асинхронной функции копируется вместе с ней при `spawn`. Такие данные кладут в `Vec`, а редкую тяжёлую ветвь — в `Box::pin`. По той же причине рекурсивная `async fn` требует `Box::pin(…)` вокруг рекурсивного вызова: иначе размер был бы бесконечным.

## Способы сравнить

| Запись | `dyn` | `Send` | Выделение |
|---|---|---|---|
| `async fn` в трейте | нет | не обещан | нет |
| `-> impl Future + Send` | нет | да | нет |
| `#[async_trait]` | да | да, по умолчанию | да |
| `#[async_trait(?Send)]` | да | нет | да |
| `-> Pin<Box<dyn Future + Send + '_>>` | да | да | да |
| крейт `trait-variant` | нет | создаёт обе версии трейта | нет |

`async-trait` пишет за вас предпоследнюю строку.

## Подвохи

- Метод трейта, возвращающий `impl Future`, **захватывает** все времена жизни параметров. Чтобы будущее не держало заимствование, его отделяют: `+ use<>` или владеющий параметр.
- `Rc`, `RefCell`-заём или `MutexGuard`, живущий через `await`, делает будущее не-`Send`. Ошибка появится далеко — у `spawn`.
- `async-trait` стирает настоящую сигнатуру, и сообщения об ошибках говорят о `Pin<Box<…>>`.
- Метод с `async fn` можно исключить из `dyn` границей `where Self: Sized`: тогда остальной трейт с `dyn` совместим.
- `Drop` асинхронным не бывает: для очистки заводят явный метод `close(self)`.

## Вопросы с собеседований

<details>
<summary>Почему трейт с `async fn` несовместим с `dyn`?</summary>


У каждой реализации будущее своего типа и размера, в таблице методов его не описать.


</details>

<details>
<summary>Что делает `async-trait`?</summary>


Превращает метод в возвращающий `Pin<Box<dyn Future + Send>>`.


</details>

<details>
<summary>Как потребовать `Send` от метода трейта?</summary>


Объявить `fn f() -> impl Future<Output = T> + Send`.


</details>

<details>
<summary>Во что раскрывается `async fn f() -> T`?</summary>


В `fn f() -> impl Future<Output = T>`.


</details>

<details>
<summary>Чем `async |x|` отличается от `|x| async move`?</summary>


Будущее может заимствовать захваченное замыканием.


</details>

<details>
<summary>Почему рекурсивной `async fn` нужен `Box`?</summary>


Будущее содержало бы само себя.


</details>

<details>
<summary>Когда `async-trait` не нужен?</summary>


Когда тип известен при компиляции.


</details>

<details>
<summary>Что делает будущее не-`Send`?</summary>


Не-`Send` значение, живущее через `await`.


</details>

<details>
<summary>Дорого ли `async-trait`?</summary>


Одно выделение на вызов; рядом с вводом-выводом незаметно.


</details>

<details>
<summary>Как дать замыканию изменять переменную?</summary>


Граница `AsyncFnMut`.


</details>

## Чек-лист code review

- `async-trait` стоит только там, где нужен `dyn`.
- Публичный трейт обещает `Send`, если им будут пользоваться со `spawn`.
- Нет больших массивов, живущих через `await`.
- Трейт имеет больше одной реализации, считая тестовую.
- Замыкания используют `AsyncFn`, а не клонирование ради `async move`.

## Связанные материалы

- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Трейты и обобщения (Rust)](../../../rust/modules/08-traits-and-generics/overview.ru.md)
- [Состояние и конфигурация (Rust web)](../../../rust-web/modules/04-state-and-configuration/overview.ru.md)

## Источники

- [Reference: dyn compatibility](https://doc.rust-lang.org/reference/items/traits.html#dyn-compatibility)
- [Recursion in async](https://rust-lang.github.io/async-book/07_workarounds/04_recursion.html)
- [trait-variant](https://docs.rs/trait-variant/latest/trait_variant/)
