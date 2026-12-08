---
title: "11 · Умные указатели: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 11-smart-pointers
part: 2
tags: [rust, smart-pointers, reference-counting, interior-mutability]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 11 · Умные указатели: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник по типам

| Тип | Владельцы | Изменение | Потоки |
|---|---|---|---|
| `Box<T>` | один | через `&mut` | если `T: Send` / `Sync` |
| `Rc<T>` | много | нет | нет |
| `Arc<T>` | много | нет | если `T: Send + Sync` |
| `Cell<T>` | один | `set`, `replace` | нельзя разделять |
| `RefCell<T>` | один | `borrow_mut`, проверка при выполнении | нельзя разделять |
| `Mutex<T>` | один | `lock` | да |
| `RwLock<T>` | один | `read`, `write` | да |
| `OnceCell<T>` / `OnceLock<T>` | один | запись один раз | нет / да |
| `LazyCell<T>` / `LazyLock<T>` | один | инициализация при первом доступе | нет / да |
| `Cow<'a, T>` | заимствует или владеет | `to_mut` | как `T` |

`Cell` и `RefCell` можно передать в другой поток целиком, но нельзя разделить между потоками по ссылке: они не `Sync`.

## Ленивая инициализация

```rust
use std::cell::OnceCell;
use std::sync::LazyLock;

static TABLE: LazyLock<Vec<u32>> = LazyLock::new(|| {
    println!("building the table");
    (1..=5).map(|x| x * x).collect()
});

fn main() {
    println!("start");
    println!("{}", TABLE[2]);
    println!("{}", TABLE[4]);

    let cell = OnceCell::new();
    println!("{:?}", cell.get_or_init(|| 1));
    println!("{:?}", cell.set(2)); // already filled
}
```

```text
start
building the table
9
25
1
Err(2)
```

## Размеры в памяти

```rust
use std::cell::{Cell, RefCell};
use std::fmt::Debug;
use std::rc::Rc;

fn main() {
    println!("Box<u64>        {}", size_of::<Box<u64>>());
    println!("Option<Box<u64>> {}", size_of::<Option<Box<u64>>>());
    println!("Box<[u8]>       {}", size_of::<Box<[u8]>>());
    println!("Box<dyn Debug>  {}", size_of::<Box<dyn Debug>>());
    println!("Rc<u64>         {}", size_of::<Rc<u64>>());
    println!("Cell<u64>       {}", size_of::<Cell<u64>>());
    println!("RefCell<u64>    {}", size_of::<RefCell<u64>>());
}
```

```text
Box<u64>        8
Option<Box<u64>> 8
Box<[u8]>       16
Box<dyn Debug>  16
Rc<u64>         8
Cell<u64>       8
RefCell<u64>    16
```

`Option<Box<T>>` не занимает лишнего места: `Box` не бывает нулевым, и нулевой указатель означает `None`. Указатель на срез или трейт-объект «толстый»: к адресу добавляется длина или таблица методов. У `Rc` и `Arc` счётчики лежат в куче рядом со значением.

## Подвохи

- `Rc<RefCell<T>>` повсюду — признак, что модель владения не продумана; часто помогают индексы в `Vec`.
- Паника `RefCell` возникает на редком пути выполнения, а не при компиляции.
- Временный `borrow()` в условии `match` живёт до конца `match`.
- `Arc` делает атомарным счётчик, но не само значение.
- `mem::forget` и циклы не вызывают `Drop`: освобождение нельзя считать гарантией безопасности.
- `Drop` не может вернуть ошибку: для сброса буферов вызывайте метод явно.
- Паника внутри `Drop` во время раскрутки стека аварийно завершает процесс.
- `Deref` на обычной структуре скрывает, откуда взялся метод.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Зачем `Box` в рекурсивном типе?</summary>

Даёт известный размер поля.

→ [основы](basics.ru.md#box)

</details>

<details><summary>2. Что делает `Rc::clone`?</summary>

Увеличивает счётчик, не копируя значение.

→ [основы](basics.ru.md#rc)

</details>

<details><summary>3. Что такое внутренняя изменяемость?</summary>

Изменение через разделяемую ссылку.

→ [основы](basics.ru.md#refcell)

</details>

<details><summary>4. Что будет при двух `borrow_mut`?</summary>

Паника.

→ [основы](basics.ru.md#цена-паника)

</details>

<details><summary>5. В каком порядке освобождаются переменные?</summary>

В обратном объявлению.

→ [продвинутая](advanced.ru.md#drop)

</details>

<details><summary>6. Что возвращает `Weak::upgrade`?</summary>

`Option<Rc<T>>`.

→ [продвинутая](advanced.ru.md#weak-и-циклы)

</details>

<details><summary>7. Чем `Arc` отличается от `Rc`?</summary>

Атомарным счётчиком.

→ [продвинутая](advanced.ru.md#arc-и-потоки)

</details>

<details><summary>8. Когда `Cow` копирует?</summary>

При первом изменении заимствованного.

→ [продвинутая](advanced.ru.md#cow)

</details>

<details><summary>9. Чем `Cell` отличается от `RefCell`?</summary>

Не выдаёт ссылок внутрь.

→ [эксперт](expert.ru.md#справочник-по-типам)

</details>

<details><summary>10. Почему `Option<Box<T>>` не больше `Box<T>`?</summary>

`None` кодируется нулём.

→ [эксперт](expert.ru.md#размеры-в-памяти)

</details>

<details><summary>11. Гарантирован ли вызов `Drop`?</summary>

Нет.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [Память и GC в C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Память и GC в Go](../../../golang/modules/15-memory-and-gc/overview.ru.md)

## Источники

- [The Book: smart pointers](https://doc.rust-lang.org/book/ch15-00-smart-pointers.html)
- [std::rc](https://doc.rust-lang.org/std/rc/)
- [std::cell](https://doc.rust-lang.org/std/cell/)
- [std::sync::Arc](https://doc.rust-lang.org/std/sync/struct.Arc.html)
- [std::borrow::Cow](https://doc.rust-lang.org/std/borrow/enum.Cow.html)
- [Reference: destructors](https://doc.rust-lang.org/reference/destructors.html)
