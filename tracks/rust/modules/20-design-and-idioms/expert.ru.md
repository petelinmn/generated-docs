---
title: "20 · Проектирование и идиомы: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 20-design-and-idioms
part: 3
tags: [rust, api-design, idioms, semver, builder]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 20 · Проектирование и идиомы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## SemVer в Cargo

Несовместимыми считаются изменения самой левой ненулевой компоненты: для `1.2.3` это major, для `0.2.3` — `2`, а каждая версия `0.0.z` несовместима с предыдущей.

| Изменение | Класс по Cargo SemVer |
|---|---|
| добавить публичный элемент | minor |
| переименовать или удалить публичный элемент | major |
| добавить поле структуре, все поля которой публичны | major |
| добавить вариант `enum` без `non_exhaustive` | major |
| добавить `non_exhaustive` типу без приватных полей | major |
| добавить элемент трейта без значения по умолчанию | major |
| добавить элемент трейта со значением по умолчанию | возможна поломка |
| ужесточить ограничения дженериков | major |
| ослабить ограничения | minor |
| добавить feature или зависимость | minor |
| удалить feature | major |
| поднять минимальную версию Rust | возможна поломка |

Features должны только добавлять возможности: Cargo объединяет включённые features всех пользователей крейта. Проверить совместимость можно сторонним `cargo semver-checks`.

> ⚠️ Проверить: 

## Замечания Clippy

`src/main.rs`:

```rust
fn total(values: &Vec<u32>) -> u32 {
    let mut sum = 0;
    for i in 0..values.len() {
        sum += values[i];
    }
    return sum;
}

fn main() {
    println!("{}", total(&vec![1, 2]));
}
```

```console
$ cargo clippy -q
warning: unneeded `return` statement
  |
6 |     return sum;
  |     ^^^^^^^^^^
  |
  = help: for further information visit https://rust-lang.github.io/rust-clippy/rust-1.100.0/index.html#needless_return
  = note: `#[warn(clippy::needless_return)]` on by default
help: remove `return`
  |
6 -     return sum;
6 +     sum
  |

warning: writing `&Vec` instead of `&[_]` involves a new object where a slice will do
  |
1 | fn total(values: &Vec<u32>) -> u32 {
  |                  ^^^^^^^^^
  |
  = help: for further information visit https://rust-lang.github.io/rust-clippy/rust-1.100.0/index.html#ptr_arg
  = note: `#[warn(clippy::ptr_arg)]` on by default
help: change this to
  |
1 - fn total(values: &Vec<u32>) -> u32 {
1 + fn total(values: &[u32]) -> u32 {
  |

warning: the loop variable `i` is only used to index `values`
  |
3 |     for i in 0..values.len() {
  |              ^^^^^^^^^^^^^^^
  |
note: for this index operation
  |
4 |         sum += values[i];
  |                ^^^^^^^^^
  = help: for further information visit https://rust-lang.github.io/rust-clippy/rust-1.100.0/index.html#needless_range_loop
  = note: `#[warn(clippy::needless_range_loop)]` on by default
help: consider using an iterator
  |
3 -     for i in 0..values.len() {
3 +     for <item> in &values {
  |
```

`src/main.rs`:

```rust
fn total(values: &[u32]) -> u32 {
    values.iter().sum()
}

fn main() {
    println!("{}", total(&[1, 2]));
}
```

```console
$ cargo clippy -q
$ cargo run -q
3
```

## Клонирование против перестройки

Частая ошибка новичка — `clone()` всей коллекции, чтобы компилятор замолчал:

```rust
struct Store {
    items: Vec<String>,
    log: Vec<String>,
}

impl Store {
    fn items(&self) -> &Vec<String> {
        &self.items
    }

    fn record(&mut self, entry: &str) {
        self.log.push(entry.to_string());
    }
}

fn main() {
    let mut store = Store {
        items: vec!["a".into()],
        log: vec![],
    };
    for item in store.items() {
        store.record(item);
    }
}
```

```text
error[E0502]: cannot borrow `store` as mutable because it is also borrowed as immutable
  --> main.rs:22:9
   |
21 |       for item in store.items() {
   |       -           -------------
   |       |           |
   |       |           immutable borrow occurs here
   |  _____|           immutable borrow later used here
   | |
22 | |         store.record(item);
   | |         ^^^^^^^^^^^^^^^^^^ mutable borrow occurs here
23 | |     }
   | |_____- this for loop borrows `store` immutably, preventing mutation within its body
   |
   = help: consider using an index-based loop instead, or collecting modifications into a separate collection
```

Метод `items(&self)` заимствует всю структуру. Заимствуйте поля раздельно:

```rust
struct Store {
    items: Vec<String>,
    log: Vec<String>,
}

fn main() {
    let mut store = Store {
        items: vec!["a".into()],
        log: vec![],
    };
    // Borrow two fields, not the whole struct twice: no clone needed.
    let Store { items, log } = &mut store;
    for item in items.iter() {
        log.push(item.clone());
    }
    println!("{:?}", store.log);
}
```

```text
["a"]
```

## Чек-лист публичного API

| Пункт | Зачем |
|---|---|
| `#[derive(Debug)]` на публичных типах | пользователю нужно их печатать |
| `Clone`, `PartialEq`, `Default` там, где имеет смысл | из-за правила сироты добавить их можете только вы |
| `Send` и `Sync` не теряются случайно | иначе тип нельзя использовать в потоках |
| имена `as_`, `to_`, `into_` | дешёвое заимствование, дорогое преобразование, поглощение |
| `iter`, `iter_mut`, `into_iter` | ожидаемый набор для коллекции |
| разделы `# Errors`, `# Panics`, `# Safety` | контракт в документации |
| `#![warn(missing_docs)]` | недокументированное заметно |
| типы зависимостей в сигнатурах | их major-версия становится вашей |

## Подвохи

- `unwrap` в библиотеке превращает ошибку пользователя в панику.
- `Deref` ради «наследования» путает читателя.
- `Into` не реализуют вручную: реализуют `From`.
- Лишние параметры времени жизни и `Rc` в публичных типах трудно убрать без major-версии.
- `pub` на полях фиксирует представление навсегда.
- Преждевременный трейт с одной реализацией усложняет код без пользы.
- `String` как тип ошибки не даёт вызывающему различать случаи.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Почему `&str`, а не `&String`?</summary>

Принимает больше вариантов.

→ [основы](basics.ru.md#параметры-функций)

</details>

<details><summary>2. Что даёт реализация `From`?</summary>

`Into` бесплатно.

→ [основы](basics.ru.md#стандартные-преобразования)

</details>

<details><summary>3. Когда нужен builder?</summary>

Много необязательных настроек или проверка при сборке.

→ [основы](basics.ru.md#builder)

</details>

<details><summary>4. Как защитить инвариант?</summary>

Приватные поля и конструктор.

→ [основы](basics.ru.md#инварианты)

</details>

<details><summary>5. Чем `_` отличается от `_span`?</summary>

`_` не удерживает значение.

→ [продвинутая](advanced.ru.md#освобождение-через-drop)

</details>

<details><summary>6. Зачем `mem::take`?</summary>

Переместить из `&mut` без клонирования.

→ [продвинутая](advanced.ru.md#смена-состояния-без-клонирования)

</details>

<details><summary>7. Зачем `source`?</summary>

Сохранить цепочку причин.

→ [продвинутая](advanced.ru.md#ошибки-библиотеки)

</details>

<details><summary>8. Что делает `non_exhaustive`?</summary>

Требует `_` снаружи крейта.

→ [продвинутая](advanced.ru.md#изменение-ломающее-пользователей)

</details>

<details><summary>9. Совместимы ли `0.2` и `0.3`?</summary>

Нет.

→ [эксперт](expert.ru.md#semver-в-cargo)

</details>

<details><summary>10. Почему features должны быть аддитивными?</summary>

Cargo объединяет их.

→ [эксперт](expert.ru.md#semver-в-cargo)

</details>

<details><summary>11. Что значит префикс `into_`?</summary>

Метод поглощает значение.

→ [эксперт](expert.ru.md#чек-лист-публичного-api)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Обработка ошибок](../../modules/05-error-handling/overview.ru.md)
- [06 · Модули и крейты](../../modules/06-modules-and-crates/overview.ru.md)
- [16 · Продвинутая система типов](../../modules/16-advanced-types/overview.ru.md)
- [Проектирование и идиомы в Go](../../../golang/modules/19-design-and-idioms/overview.ru.md)
- [Архитектура в C#](../../../csharp/modules/21-architecture/overview.ru.md)
- [Внедрение зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [Rust API Guidelines](https://rust-lang.github.io/api-guidelines/checklist.html)
- [Cargo: SemVer compatibility](https://doc.rust-lang.org/cargo/reference/semver.html)
- [Cargo: features](https://doc.rust-lang.org/cargo/reference/features.html)
- [std::convert](https://doc.rust-lang.org/std/convert/)
- [Clippy lints](https://rust-lang.github.io/rust-clippy/stable/index.html)
- [Reference: non_exhaustive](https://doc.rust-lang.org/reference/attributes/type_system.html)
