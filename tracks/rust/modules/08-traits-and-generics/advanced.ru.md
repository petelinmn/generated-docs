---
title: "08 · Трейты и дженерики: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 08-traits-and-generics
part: 2
tags: [rust, traits, generics, polymorphism, monomorphization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 08 · Трейты и дженерики: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## dyn Trait

```rust
trait Notify {
    fn send(&self, text: &str) -> String;
}

struct Email(String);
struct Sms(u64);

impl Notify for Email {
    fn send(&self, text: &str) -> String {
        format!("email {}: {text}", self.0)
    }
}

impl Notify for Sms {
    fn send(&self, text: &str) -> String {
        format!("sms {}: {text}", self.0)
    }
}

fn broadcast(channels: &[Box<dyn Notify>]) {
    for c in channels {
        println!("{}", c.send("hi")); // dispatched through a vtable
    }
}

fn main() {
    broadcast(&[Box::new(Email("a@b.c".into())), Box::new(Sms(112))]);
    println!("{} {}", size_of::<&Email>(), size_of::<&dyn Notify>());
}
```

```text
email a@b.c: hi
sms 112: hi
8 16
```

Ссылка на `dyn Trait` вдвое больше обычной: указатель на данные и указатель на таблицу методов.

Не всякий трейт можно использовать так:

```rust
trait Duplicate {
    fn duplicate(&self) -> Self;
}

fn use_it(_x: &dyn Duplicate) {}

fn main() {}
```

```text
error[E0038]: the trait `Duplicate` is not dyn compatible
 --> main.rs:5:16
  |
5 | fn use_it(_x: &dyn Duplicate) {}
  |                ^^^^^^^^^^^^^ `Duplicate` is not dyn compatible
  |
note: for a trait to be dyn compatible it needs to allow building a vtable
      for more information, visit <https://doc.rust-lang.org/reference/items/traits.html#dyn-compatibility>
 --> main.rs:2:28
  |
1 | trait Duplicate {
  |       --------- this trait is not dyn compatible...
2 |     fn duplicate(&self) -> Self;
  |                            ^^^^ ...because method `duplicate` references the `Self` type in its return type
  = help: consider moving `duplicate` to another trait
```

Метод, возвращающий `Self` или имеющий свои параметры типа, нельзя вызвать, не зная конкретного типа. Такой метод можно исключить из `dyn`, добавив `where Self: Sized`.

> ⚠️ Проверить: 

## Операторы и Display

```rust
use std::fmt;
use std::ops::{Add, AddAssign};

#[derive(Clone, Copy)]
struct Money(i64);

impl Add for Money {
    type Output = Money;

    fn add(self, other: Money) -> Money {
        Money(self.0 + other.0)
    }
}

impl AddAssign for Money {
    fn add_assign(&mut self, other: Money) {
        self.0 += other.0;
    }
}

impl fmt::Display for Money {
    fn fmt(&self, f: &mut fmt::Formatter) -> fmt::Result {
        write!(f, "{}.{:02}", self.0 / 100, self.0 % 100)
    }
}

impl std::iter::Sum for Money {
    fn sum<I: Iterator<Item = Money>>(iter: I) -> Money {
        iter.fold(Money(0), Add::add)
    }
}

fn main() {
    let mut total = Money(150) + Money(5);
    total += Money(1000);
    println!("{total} {}", total.to_string());
    println!("{}", [Money(1), Money(2)].into_iter().sum::<Money>());
}
```

```text
11.55 11.55
0.03
```

Реализовав `Display`, вы бесплатно получаете `to_string`.

## From и Into

```rust
struct Celsius(f64);
struct Fahrenheit(f64);

impl From<Celsius> for Fahrenheit {
    fn from(c: Celsius) -> Self {
        Fahrenheit(c.0 * 9.0 / 5.0 + 32.0)
    }
}

fn main() {
    let a = Fahrenheit::from(Celsius(100.0));
    let b: Fahrenheit = Celsius(0.0).into(); // Into comes for free
    println!("{} {}", a.0, b.0);

    let name: String = "x".into();
    let path = std::path::PathBuf::from(&name);
    println!("{}", path.display());
}
```

```text
212 32
x
```

Реализуйте `From`, а `Into` появится сам. Для преобразований с возможной ошибкой — `TryFrom`.

## Ассоциированные типы

```rust
trait Stack {
    type Item; // one choice per implementation

    fn push(&mut self, item: Self::Item);
    fn pop(&mut self) -> Option<Self::Item>;
}

struct Numbers(Vec<i32>);

impl Stack for Numbers {
    type Item = i32;

    fn push(&mut self, item: i32) {
        self.0.push(item);
    }

    fn pop(&mut self) -> Option<i32> {
        self.0.pop()
    }
}

fn drain<S: Stack>(s: &mut S) -> usize {
    std::iter::from_fn(|| s.pop()).count()
}

fn main() {
    let mut n = Numbers(vec![]);
    n.push(1);
    n.push(2);
    println!("{}", drain(&mut n));
}
```

```text
2
```

Ассоциированный тип — когда у реализации один естественный выбор (`Iterator::Item`). Параметр трейта — когда реализаций может быть несколько (`From<T>`).

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
