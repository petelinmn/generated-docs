---
title: "10 · Замыкания и итераторы: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 10-closures-and-iterators
part: 2
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 10 · Замыкания и итераторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Модули [08](../08-traits-and-generics/basics.ru.md) и [09](../09-lifetimes/basics.ru.md) дали трейты и ссылки; теперь они нужны для передачи поведения. Замыкание (closure) — анонимная функция, которая запоминает окружение. Итератор (iterator) — последовательность, из которой значения берутся по одному. Вместе они заменяют большинство циклов. К концу модуля читатель умеет:

- писать замыкания и понимать, что они захватывают;
- строить конвейеры `filter` / `map` / `collect`;
- объяснить, почему итераторы ленивы;
- различать `Fn`, `FnMut`, `FnOnce` и использовать `move`.

## Модель: конвейер на ленте

**Замыкание** — маленькая функция с «рюкзаком»: захваченными переменными окружения. **Итератор** — конвейерная лента: каждый **адаптер** (`map`, `filter`) добавляет станцию, а **потребитель** (`collect`, `sum`, `find`) запускает ленту. Пока потребителя нет, ничего не происходит (**ленивость**). Элемент проходит все станции по одному и не создаёт промежуточных коллекций, а `find` останавливает ленту, как только ответ найден.

```mermaid
flowchart LR
  S["source: iter()"] --> F["filter"] --> M["map"] --> C["consumer: collect / sum / find"]
  C -.->|"pulls next"| M
  M -.-> F
  F -.-> S
```

## Замыкания

```rust
fn main() {
    let factor = 3;
    let scale = |x| x * factor; // captures `factor`
    println!("{} {}", scale(2), scale(10));

    let mut names = vec!["bob", "Ann"];
    names.sort_by_key(|n| n.to_lowercase());
    println!("{names:?}");
}
```

```text
6 30
["Ann", "bob"]
```

Типы параметров выводятся из первого использования и дальше фиксированы:

```rust
fn main() {
    let identity = |x| x;
    let a = identity(1);
    let b = identity("one");
}
```

```text
error[E0308]: mismatched types
 --> main.rs:4:22
  |
4 |     let b = identity("one");
  |             -------- ^^^^^ expected integer, found `&str`
  |             |
  |             arguments to this function are incorrect
  |
note: expected because the closure was earlier called with an argument of type `{integer}`
 --> main.rs:3:22
  |
3 |     let a = identity(1);
  |             -------- ^ expected because this argument is of type `{integer}`
  |             |
  |             in this closure call
note: closure parameter defined here
 --> main.rs:2:21
  |
2 |     let identity = |x| x;
  |                     ^
```

## Цепочки

```rust
fn main() {
    let words = ["apple", "fig", "banana", "kiwi"];
    let long: Vec<String> = words
        .iter()
        .filter(|w| w.len() > 3)
        .map(|w| w.to_uppercase())
        .collect();
    println!("{long:?}");

    let total: usize = words.iter().map(|w| w.len()).sum();
    println!("{total} {:?}", words.iter().position(|w| *w == "fig"));
    println!(
        "{} {}",
        words.iter().any(|w| w.starts_with('k')),
        words.iter().all(|w| w.len() > 3)
    );
    println!("{:?}", words.iter().max_by_key(|w| w.len()));
}
```

```text
["APPLE", "BANANA", "KIWI"]
18 Some(1)
true false
Some("banana")
```

`iter()` даёт `&T`, `iter_mut()` — `&mut T`, `into_iter()` у `Vec` — `T`.

## Ленивость

```rust
fn main() {
    let numbers = [1, 2, 3, 4, 5];
    let result = numbers
        .iter()
        .inspect(|n| print!("take {n}; "))
        .map(|n| n * 10)
        .find(|n| *n >= 20);
    println!("\n{result:?}");
}
```

```text
take 1; take 2; 
Some(20)
```

Элементы идут по цепочке по одному, и `find` остановил обход после второго. Без потребителя не происходит ничего:

```rust
fn main() {
    let v = vec![1, 2, 3];
    v.iter().map(|x| println!("{x}")); // nothing runs
    println!("done");
}
```

```text
warning: `Iterator::map` call that discard the iterator's values
 --> main.rs:3:14
  |
3 |     v.iter().map(|x| println!("{x}")); // nothing runs
  |              ^^^^-------------------^
  |              |   |
  |              |   this function returns `()`, which is likely not what you wanted
  |              |   called `Iterator::map` with callable that returns `()`
  |              after this call to map, the resulting iterator is `impl Iterator<Item = ()>`, which means the only information carried by the iterator is the number of items
  |
  = note: `Iterator::map`, like many of the methods on `Iterator`, gets executed lazily, meaning that its effects won't be visible until it is iterated
  = note: `#[warn(map_unit_fn)]` (part of `#[warn(unused)]`) on by default
help: you might have meant to use `Iterator::for_each`
  |
3 -     v.iter().map(|x| println!("{x}")); // nothing runs
3 +     v.iter().for_each(|x| println!("{x}")); // nothing runs
  |

warning: unused `Map` that must be used
 --> main.rs:3:5
  |
3 |     v.iter().map(|x| println!("{x}")); // nothing runs
  |     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  |
  = note: iterators are lazy and do nothing unless consumed
  = note: `#[warn(unused_must_use)]` (part of `#[warn(unused)]`) on by default
help: use `let _ = ...` to ignore the resulting value
  |
3 |     let _ = v.iter().map(|x| println!("{x}")); // nothing runs
  |     +++++++

warning: 2 warnings emitted
done
```

## collect

```rust
use std::collections::{BTreeMap, BTreeSet};

fn main() {
    let pairs = [("b", 2), ("a", 1), ("b", 3)];
    let map: BTreeMap<_, _> = pairs.into_iter().collect(); // the last value wins
    let keys: BTreeSet<_> = pairs.iter().map(|p| p.0).collect();
    let text: String = ['h', 'i'].iter().collect();
    let checked: Option<Vec<u8>> = [1u32, 2, 3].iter().map(|n| u8::try_from(*n).ok()).collect();
    println!("{map:?}");
    println!("{keys:?} {text} {checked:?}");
}
```

```text
{"a": 1, "b": 3}
{"a", "b"} hi Some([1, 2, 3])
```

## Сценарий: три вида замыканий

Замыкание реализует один из трёх трейтов в зависимости от того, что оно делает с захваченными значениями: `Fn` (только читает), `FnMut` (изменяет), `FnOnce` (отдаёт владение, вызывается один раз).

```rust
fn make_counter() -> impl FnMut() -> u32 {
    let mut count = 0;
    // `move` copies `count` into the closure so it outlives the function.
    move || {
        count += 1;
        count
    }
}

fn call_twice(mut f: impl FnMut() -> u32) -> (u32, u32) {
    (f(), f())
}

fn consume(f: impl FnOnce() -> String) -> String {
    f()
}

fn main() {
    let mut counter = make_counter();
    println!("{} {}", counter(), counter());
    println!("{:?}", call_twice(&mut counter));

    let name = String::from("order-17");
    // Moving `name` out makes the closure FnOnce: it can be called once.
    let once = move || name;
    println!("{}", consume(once));
}
```

```text
1 2
(3, 4)
order-17
```

Повторный вызов `FnOnce` не компилируется:

```rust
fn main() {
    let name = String::from("order-17");
    let once = move || name;
    println!("{}", once());
    println!("{}", once());
}
```

```text
error[E0382]: use of moved value: `once`
 --> main.rs:5:20
  |
4 |     println!("{}", once());
  |                    ------ `once` moved due to this call
5 |     println!("{}", once());
  |                    ^^^^ value used here after move
  |
note: closure cannot be invoked more than once because it moves the variable `name` out of its environment
 --> main.rs:3:24
  |
3 |     let once = move || name;
  |                        ^^^^
note: this value implements `FnOnce`, which causes it to be moved when called
 --> main.rs:4:20
  |
4 |     println!("{}", once());
  |                    ^^^^

For more information about this error, try `rustc --explain E0382`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

### Разбор

- `make_counter` возвращает замыкание, которое изменяет `count`, поэтому оно `FnMut`. Слово `move` переносит `count` внутрь замыкания, иначе оно ссылалось бы на локальную переменную, которая исчезнет при выходе из функции.
- Первая строка вывода `1 2`: состояние хранится в самом замыкании. `call_twice(&mut counter)` продолжает счёт: `(3, 4)`.
- `once` возвращает `name`, то есть отдаёт владение: оно `FnOnce`. Вызов `consume(once)` допустим, второй вызов `once()` — ошибка `E0382`: замыкание уже перемещено первым вызовом.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| преобразовать или отфильтровать коллекцию | цепочка итераторов | ручной цикл с `push` (длиннее) |
| передать поведение: сортировка по ключу, колбэк | замыкание | отдельная функция для одноразовой логики |
| сложный цикл с несколькими состояниями и `break` | обычный `for` | длинная цепочка, которую трудно читать |
| побочные эффекты для каждого элемента | `for` или `for_each` | `map` без потребителя (не выполнится) |
| вернуть замыкание из функции | `impl Fn…` с `move` или `Box<dyn Fn…>` | замыкание, ссылающееся на локальные переменные |

Сравнение с аналогами: Цепочки итераторов аналогичны [LINQ](../../../csharp/modules/07-linq/overview.ru.md) и [итераторам Python](../../../python/modules/07-iterators-and-generators/overview.ru.md): те же `map`/`filter`, та же ленивость. Отличие Rust: цепочка компилируется в такой же код, как ручной цикл (абстракция без накладных расходов), а замыкания описываются трейтами `Fn`/`FnMut`/`FnOnce`, которые отражают права на захваченное. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что выведет `let mut c = make_counter(); c(); c(); println!("{}", c());` для счётчика из сценария?
2. Почему `v.iter().map(|x| println!("{x}"));` ничего не печатает и как это исправить?
3. Чем отличается `iter()` от `into_iter()` для `Vec<String>`?

<details>
<summary>Ответы</summary>

1. `3`: состояние `count` хранится в замыкании и растёт при каждом вызове.
2. `map` — адаптер, он ленив, а потребителя нет; компилятор предупреждает `unused Map that must be used`. Нужен потребитель: `for_each`, `for` или `collect`.
3. `iter()` выдаёт `&String` и оставляет вектор на месте; `into_iter()` потребляет вектор и выдаёт `String`.

</details>

## Итоги

- Замыкание захватывает окружение; параметры выводятся по первому использованию.
- Итератор — ленивая последовательность: адаптеры (`map`, `filter`) ничего не делают без потребителя (`collect`, `sum`, `find`).
- `iter()` даёт `&T`, `iter_mut()` — `&mut T`, `into_iter()` — `T`.
- `collect` собирает результат в нужный тип: `Vec`, `BTreeMap`, `String`, `Option<Vec<_>>`.
- `Fn` / `FnMut` / `FnOnce` показывают, что замыкание делает с захваченным; `move` переносит владение внутрь.

**Дальше:** как хранить значения в куче и делить владение — умные указатели `Box`, `Rc` и `RefCell` — в [модуле 11](../11-smart-pointers/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [LINQ](../../../csharp/modules/07-linq/overview.ru.md)
- [Итераторы и генераторы в Python](../../../python/modules/07-iterators-and-generators/overview.ru.md)

## Источники

- [The Book: closures and iterators](https://doc.rust-lang.org/book/ch13-00-functional-features.html)
- [Reference: closure types](https://doc.rust-lang.org/reference/types/closure.html)
- [std::iter](https://doc.rust-lang.org/std/iter/)
- [Iterator trait](https://doc.rust-lang.org/std/iter/trait.Iterator.html)
- [Edition Guide: disjoint capture](https://doc.rust-lang.org/edition-guide/rust-2021/disjoint-capture-in-closures.html)
