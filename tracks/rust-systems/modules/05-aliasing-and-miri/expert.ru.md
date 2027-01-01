---
title: "05 · Алиасинг и Miri: экспертная теория"
lang: ru
track: rust-systems
kind: module
doc: expert
slug: 05-aliasing-and-miri
part: 2
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 05 · Алиасинг и Miri: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Stacked Borrows: стопка разрешений

Точные правила пока не утверждены; есть две модели, и Miri умеет обе.

В **Stacked Borrows** у каждого байта — стопка разрешений. Новая ссылка кладёт своё сверху. Обращение через разрешение снимает всё, что выше него. Если разрешения в стопке уже нет — UB. Отсюда слова отчёта: «that tag does not exist in the borrow stack».

```text
&raw mut price          [pointer]
&mut *pointer           [pointer, unique]
*pointer = 500          [pointer]              unique снято
*unique += 1            unique не найдено → UB
```

| Разрешение | Кто |
|---|---|
| `Unique` | `&mut T`, `Box<T>` |
| `SharedReadWrite` | `*mut T`, `&UnsafeCell<T>` |
| `SharedReadOnly` | `&T`, `*const T` из `&T` |

## Границы разрешения

Указатель из ссылки на один элемент вправе ходить только по этому элементу:

```rust
fn main() {
    let mut prices = [450, 900];
    let first = &raw mut *(&mut prices[0]); // permission for one element
    unsafe { *first.add(1) = 800 };
    println!("{prices:?}");
}
```

```text
error: Undefined Behavior: attempting a write access using <520> at alloc1[0x4], but that tag does not exist in the borrow stack for this location
 --> src/main.rs:4:14
  |
4 |     unsafe { *first.add(1) = 800 };
  |              ^^^^^^^^^^^^^^^^^^^ Undefined Behavior occurred here
  |
  = help: this error occurs as part of an access at alloc1[0x4..0x8]
help: <520> was created by a SharedReadWrite retag at offsets [0x0..0x4]
 --> src/main.rs:3:17
  |
3 |     let first = &raw mut *(&mut prices[0]); // permission for one element
  |                 ^^^^^^^^^^^^^^^^^^^^^^^^^^
```

```rust
fn main() {
    let mut prices = [450, 900];
    let first = prices.as_mut_ptr(); // permission for the whole array
    unsafe { *first.add(1) = 800 };
    println!("{prices:?}");
}
```

```text
[450, 800]
```

Это самая частая находка Miri: `&mut v[0] as *mut T` вместо `v.as_mut_ptr()`.

## Tree Borrows

Новая модель хранит не стопку, а **дерево**: кто от кого произошёл. Она разрешает больше: границы уточняются при обращении, а `&mut` становится единственной лишь при первой записи. Тот же код с `-Zmiri-tree-borrows` проходит:

```rust
fn main() {
    let mut prices = [450, 900];
    let first = &raw mut *(&mut prices[0]);
    unsafe { *first.add(1) = 800 };
    println!("{prices:?}");
}
```

```text
[450, 800]
```

Что из этого следует:

- Код, который проходит в Stacked Borrows, **как правило**, верен в обеих моделях.
- Ошибка только в Stacked Borrows — повод исправить, но не паника.
- Ошибка в Tree Borrows — почти наверняка настоящая.

## Что Miri не увидит

| Ограничение | Чем дополнить |
|---|---|
| путь не выполнялся | тесты, `proptest` |
| код на C и большинство системных вызовов | AddressSanitizer |
| не все слабые порядки атомиков | loom |
| зависимость от адресов | `-Zmiri-many-seeds` |
| `asm!`, часть SIMD | обычные тесты |

## Повторный вход

`RefCell` паникует, если войти дважды. Своя обёртка должна ответить на тот же вопрос. В [упражнении](exercises.ru.md) функция, вычисляющая значение, может сама вызвать `get`: ссылок в этот момент быть не должно.

## Подвохи

- **`&mut` в аргументе** защищён до конца функции: прекратить её действие раньше — UB, даже если ею больше не пользуются.
- **`&T` на структуру с `UnsafeCell` внутри** разрешает менять только байты ячейки; в Stacked и Tree Borrows граница проходит по полям.
- **`addr_of!` и `&raw`** не создают ссылок, поэтому ничего не прекращают.
- **`slice::iter_mut` и индекс** на тот же срез через указатель: итератор — живой `&mut`.
- **`static mut`**: каждая `&mut STATE` прекращает прежнюю. В edition 2024 такие ссылки запрещены проверкой `static_mut_refs`.

## Вопросы с собеседований

<details>
<summary>Что такое алиасинг?</summary>


Несколько путей к одному месту памяти.


</details>

<details>
<summary>Какую выгоду даёт правило единственности?</summary>


Значения держат в регистрах, обращения переставляют и векторизуют без проверок на пересечение.


</details>

<details>
<summary>Что делает `UnsafeCell`?</summary>


Снимает обещание неизменности за `&`. Единственный законный способ.


</details>

<details>
<summary>Снимает ли `UnsafeCell` правило для `&mut`?</summary>


Нет.


</details>

<details>
<summary>Почему `&mut v[0] as *mut _` плох для обхода?</summary>


Право только на один элемент.


</details>

<details>
<summary>Чем отличаются Stacked и Tree Borrows?</summary>


Стопка разрешений против дерева; вторая разрешает больше.


</details>

<details>
<summary>Почему `Cell` не отдаёт `&T`?</summary>


Кто-то изменит значение, пока ссылка жива.


</details>

<details>
<summary>Можно ли держать `*mut T` и `&mut T` на одно место?</summary>


Держать можно, пользоваться попеременно — нет.


</details>

<details>
<summary>Указатель внутрь `Box` после перемещения?</summary>


Недействителен по правилам, хотя адрес тот же.


</details>

<details>
<summary>Miri молчит. Доказана ли корректность?</summary>


Нет: проверены только выполненные пути.


</details>

## Чек-лист code review

- Каждая `&mut` из указателя короткая.
- Все указатели на блок получены от одного начала.
- Запись за `&` — только через `UnsafeCell`.
- Пока жива `&mut` на содержимое, чужой код не вызывается.
- Типы с самоссылками не держат `Box`.
- Miri есть в CI.

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Атомики](../06-atomics/overview.ru.md)
- [Умные указатели](../../../rust/modules/11-smart-pointers/overview.ru.md)

## Источники

- [Stacked Borrows](https://plv.mpi-sws.org/rustbelt/stacked-borrows/)
- [Tree Borrows](https://perso.crans.org/vanille/treebor/)
- [Unsafe Code Guidelines](https://rust-lang.github.io/unsafe-code-guidelines/)
