---
title: "08 · Трейты и дженерики: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 08-traits-and-generics
part: 2
tags: [rust, traits, generics, polymorphism, monomorphization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 08 · Трейты и дженерики: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Структуры и перечисления из [модуля 03](../03-structs-enums-and-patterns/basics.ru.md) описывают данные, а функция часто должна работать с любым типом, который умеет нужное. В [модуле 04](../04-collections-and-strings/basics.ru.md) `Vec<T>` уже был обобщённым. Модуль показывает трейты (общее поведение), обобщённые функции и типы, границы и `derive`. К концу модуля читатель умеет:

- объявлять трейт со стандартной реализацией и реализовывать его для типов;
- писать обобщённые функции и структуры с границами `T: Trait`;
- выбирать запись границ: `impl Trait`, `where`;
- выводить типовые трейты через `#[derive]` и различать статическую и динамическую диспетчеризацию.

## Модель: договор и взаимозаменяемые исполнители

**Трейт (trait)** — договор: набор методов, который тип обязан предоставить. Аналогия: должностная инструкция; любой, кто её выполняет, может занять должность. Реализация пишется отдельно: `impl Shape for Square`. **Обобщение (generic)** — функция или тип с параметром типа (`fn largest<T>`); **граница (bound)** — условие на параметр: `T: PartialOrd` означает «только типы, которые можно сравнивать». Компилятор проверяет границы внутри обобщённой функции, а не при вызове. Обобщённый код порождается для каждого типа отдельно (**мономорфизация**) и работает без накладных расходов. Когда типы неизвестны заранее, используют **объект-трейт** `dyn Trait`: вызов идёт через таблицу.

```mermaid
flowchart LR
  T["trait Shape: area()"]
  T --> S["impl Shape for Square"]
  T --> C["impl Shape for Circle"]
  G["fn total&lt;T: Shape&gt;"] -->|"static: one copy per type"| T
  D["Vec&lt;Box&lt;dyn Shape&gt;&gt;"] -->|"dynamic: vtable"| T
```

## Трейты

```rust
trait Shape {
    fn area(&self) -> f64;

    fn name(&self) -> String {
        "shape".to_string() // a default implementation
    }

    fn describe(&self) -> String {
        format!("{} of area {:.1}", self.name(), self.area())
    }
}

struct Square(f64);
struct Circle(f64);

impl Shape for Square {
    fn area(&self) -> f64 {
        self.0 * self.0
    }
}

impl Shape for Circle {
    fn area(&self) -> f64 {
        std::f64::consts::PI * self.0 * self.0
    }

    fn name(&self) -> String {
        "circle".to_string()
    }
}

fn main() {
    println!("{}", Square(2.0).describe());
    println!("{}", Circle(1.0).describe());
}
```

```text
shape of area 4.0
circle of area 3.1
```

## Дженерики

```rust
fn largest<T: PartialOrd>(items: &[T]) -> Option<&T> {
    let mut best = items.first()?;
    for item in items {
        if item > best {
            best = item;
        }
    }
    Some(best)
}

struct Pair<T> {
    a: T,
    b: T,
}

impl<T: std::fmt::Display + PartialEq> Pair<T> {
    fn show(&self) -> String {
        format!("{} {} same={}", self.a, self.b, self.a == self.b)
    }
}

fn main() {
    println!("{:?}", largest(&[3, 9, 2]));
    println!("{:?}", largest(&["b", "a"]));
    println!("{:?}", largest::<f64>(&[]));
    println!("{}", Pair { a: 'x', b: 'x' }.show());
}
```

```text
Some(9)
Some("b")
None
x x same=true
```

Без ограничения компилятор не знает, что значения можно сравнивать:

```rust
fn largest<T>(a: T, b: T) -> T {
    if a > b { a } else { b }
}

fn main() {
    println!("{}", largest(1, 2));
}
```

```text
error[E0369]: binary operation `>` cannot be applied to type `T`
 --> main.rs:2:10
  |
2 |     if a > b { a } else { b }
  |        - ^ - T
  |        |
  |        T
  |
help: consider restricting type parameter `T` with trait `PartialOrd`
  |
1 | fn largest<T: std::cmp::PartialOrd>(a: T, b: T) -> T {
  |             ++++++++++++++++++++++
```

Ошибка возникает в самой функции, а не в месте вызова с неподходящим типом.

## Формы записи ограничений

```rust
use std::fmt::{Debug, Display};

fn short(x: impl Display) -> String {
    format!("<{x}>")
}

fn long<T, U>(x: T, y: U) -> String
where
    T: Display + Clone,
    U: Debug,
{
    format!("{} {y:?}", x.clone())
}

// The caller only learns that the result is an iterator.
fn evens(limit: u32) -> impl Iterator<Item = u32> {
    (0..limit).step_by(2)
}

fn main() {
    println!("{} {}", short(5), long("a", vec![1]));
    println!("{:?}", evens(7).collect::<Vec<_>>());
}
```

```text
<5> a [1]
[0, 2, 4, 6]
```

`impl Trait` в параметре — краткая форма дженерика; в результате — «какой-то конкретный тип, реализующий трейт», один на функцию.

## derive

```rust
use std::collections::BTreeSet;

#[derive(Debug, Clone, Copy, PartialEq, Eq, PartialOrd, Ord, Hash, Default)]
struct Version {
    major: u32,
    minor: u32,
}

fn main() {
    let a = Version { major: 1, minor: 9 };
    let b = Version { major: 2, minor: 0 };
    println!("{} {} {:?}", a < b, a == a, Version::default());
    println!("{:?}", BTreeSet::from([b, a, a]));
    println!("{:#?}", a);
}
```

```text
true true Version { major: 0, minor: 0 }
{Version { major: 1, minor: 9 }, Version { major: 2, minor: 0 }}
Version {
    major: 1,
    minor: 9,
}
```

Производный порядок сравнивает поля в порядке объявления.

## Сценарий: статическая и динамическая диспетчеризация

Один и тот же трейт можно использовать двумя способами. Обобщённая функция `T: Shape` работает с одним типом на вызов и быстрее. Объект-трейт `Box<dyn Shape>` позволяет положить в один вектор разные типы, но вызывает метод через таблицу.

```rust
use std::fmt::Display;

trait Shape {
    fn area(&self) -> f64;
}

struct Square(f64);
struct Circle(f64);

impl Shape for Square {
    fn area(&self) -> f64 { self.0 * self.0 }
}
impl Shape for Circle {
    fn area(&self) -> f64 { std::f64::consts::PI * self.0 * self.0 }
}

// Static dispatch: the compiler generates a copy of `total_static` per type.
fn total_static<T: Shape>(items: &[T]) -> f64 {
    items.iter().map(|s| s.area()).sum()
}

// Dynamic dispatch: one function, a call through a vtable.
fn total_dyn(items: &[Box<dyn Shape>]) -> f64 {
    items.iter().map(|s| s.area()).sum()
}

fn label(x: impl Display) -> String {
    format!("[{x}]")
}

fn main() {
    println!("{:.2}", total_static(&[Square(1.0), Square(2.0)]));
    // total_static(&[Square(1.0), Circle(1.0)]) would not compile: one T per call

    let mixed: Vec<Box<dyn Shape>> = vec![Box::new(Square(2.0)), Box::new(Circle(1.0))];
    println!("{:.2}", total_dyn(&mixed));

    println!("{} {}", label(7), label("seven"));
    println!(
        "{} {}",
        size_of::<&dyn Shape>(),
        size_of::<&Square>()
    );
}
```

```text
5.00
7.14
[7] [seven]
16 8
```

### Разбор

- `total_static<T: Shape>` компилируется отдельно для каждого типа (мономорфизация): вызов встраивается и быстр, но один вызов обслуживает один тип `T`, поэтому смешанный массив `[Square, Circle]` не скомпилируется.
- `Vec<Box<dyn Shape>>` хранит значения разных типов за указателями. Вызов `area` идёт через таблицу виртуальных методов (vtable): чуть медленнее, зато типы выбираются во время выполнения. Площадь `4.00 + 3.14 = 7.14`.
- Ссылка на объект-трейт `&dyn Shape` — «толстый» указатель из двух слов: адрес значения и адрес таблицы (16 байтов), обычная ссылка `&Square` — 8 (вывод `16 8`).
- `impl Display` в параметре — сокращённая запись обобщения: подходят и число, и строка.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| общее поведение разных типов | трейт | копирование методов |
| функция работает с любым подходящим типом | обобщение `T: Trait` или `impl Trait` | `dyn Trait` (медленнее) |
| в одной коллекции разные типы | `Vec<Box<dyn Trait>>` | перечисление, если множество типов закрыто |
| закрытое множество вариантов известно | `enum` ([модуль 03](../03-structs-enums-and-patterns/basics.ru.md)) | трейт-объекты |
| сравнение, печать, копирование, значение по умолчанию | `#[derive(...)]` | ручная реализация (если не нужно особого поведения) |

Сравнение с аналогами: Трейты Rust похожи на интерфейсы [C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md) и [Go](../../../golang/modules/04-interfaces/basics.ru.md), но реализуются явно (`impl Trait for Type`), могут иметь реализации по умолчанию и применяются и как границы обобщений. Обобщения Rust мономорфизируются, как шаблоны C++, а не стираются, как в Java. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему `total_static(&[Square(1.0), Circle(1.0)])` не компилируется, а `total_dyn` с `Vec<Box<dyn Shape>>` работает?
2. Что выведет `size_of::<&dyn Shape>()` и `size_of::<&Square>()` на 64-битной платформе?
3. Что сообщит компилятор для `fn largest<T>(a: T, b: T) -> T { if a > b { a } else { b } }`?

<details>
<summary>Ответы</summary>

1. У `total_static` один параметр типа `T` на вызов, а в массиве два разных типа; `Vec<Box<dyn Shape>>` хранит указатели на значения любых типов, реализующих `Shape`, и выбор метода идёт во время выполнения.
2. `16` и `8`: ссылка на объект-трейт содержит два указателя (на данные и на vtable), обычная ссылка — один.
3. Ошибку `E0369: binary operation > cannot be applied to type T` с подсказкой ограничить параметр `T: PartialOrd`: без границы компилятор не знает, что значения можно сравнивать.

</details>

## Итоги

- Трейт — набор методов, которые тип реализует явно; методы по умолчанию избавляют от повторов.
- Обобщения принимают границы (`T: PartialOrd`); отсутствующую границу компилятор находит внутри функции, а не при вызове.
- Границы пишут в угловых скобках, в `where` или как `impl Trait` (в параметре — сокращение обобщения, в возвращаемом значении — «некий тип с трейтом»).
- `#[derive(Debug, Clone, PartialEq, PartialOrd, Default, ...)]` порождает типовые реализации; порядок полей определяет сравнение.
- Обобщения мономорфизируются (быстро, но по одному типу на вызов), `dyn Trait` вызывает через vtable и допускает разные типы в одной коллекции.

**Дальше:** как компилятор понимает, сколько живут ссылки в обобщённом коде, — времена жизни — в [модуле 09](../09-lifetimes/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Структуры, перечисления, шаблоны](../../modules/03-structs-enums-and-patterns/overview.ru.md)
- [Интерфейсы в Go](../../../golang/modules/04-interfaces/overview.ru.md)
- [Дженерики в Go](../../../golang/modules/08-generics-and-iterators/overview.ru.md)
- [Интерфейсы и записи в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)

## Источники

- [The Book: generics and traits](https://doc.rust-lang.org/book/ch10-00-generics.html)
- [The Book: trait objects](https://doc.rust-lang.org/book/ch18-02-trait-objects.html)
- [Reference: traits](https://doc.rust-lang.org/reference/items/traits.html)
- [Reference: orphan rules](https://doc.rust-lang.org/reference/items/implementations.html#orphan-rules)
- [std::ops](https://doc.rust-lang.org/std/ops/)
- [std::convert](https://doc.rust-lang.org/std/convert/)
