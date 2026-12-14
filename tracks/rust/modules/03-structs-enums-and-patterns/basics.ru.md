---
title: "03 · Структуры, перечисления, шаблоны: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 03-structs-enums-and-patterns
part: 1
tags: [rust, struct, enum, pattern-matching, option]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 03 · Структуры, перечисления, шаблоны: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Структуры, перечисления и match.

## Структуры и методы

```rust
#[derive(Debug, Clone)]
struct Account {
    owner: String,
    balance: i64,
}

impl Account {
    // An associated function: no self, called as Account::new.
    fn new(owner: &str) -> Self {
        Self {
            owner: owner.to_string(),
            balance: 0,
        }
    }

    fn balance(&self) -> i64 {
        self.balance
    }

    fn deposit(&mut self, amount: i64) {
        self.balance += amount;
    }

    fn close(self) -> String {
        format!("{} leaves with {}", self.owner, self.balance)
    }
}

fn main() {
    let mut a = Account::new("Ann");
    a.deposit(100);
    println!("{} {a:?}", a.balance());

    let b = Account {
        owner: "Bob".into(),
        ..a.clone()
    };
    println!("{b:?}");
    println!("{}", a.close()); // `a` is consumed
}
```

```text
100 Account { owner: "Ann", balance: 100 }
Account { owner: "Bob", balance: 100 }
Ann leaves with 100
```

| Получатель | Метод |
|---|---|
| `&self` | читает |
| `&mut self` | изменяет |
| `self` | забирает значение |
| нет | связанная функция, например конструктор |

## Кортежные структуры

```rust
struct Meters(f64);
struct Feet(f64);

fn climb(height: Meters) {
    println!("{}", height.0);
}

fn main() {
    climb(Meters(3.0));
    climb(Feet(10.0));
}
```

```text
error[E0308]: mismatched types
  --> main.rs:10:11
   |
10 |     climb(Feet(10.0));
   |     ----- ^^^^^^^^^^ expected `Meters`, found `Feet`
   |     |
   |     arguments to this function are incorrect
   |
note: function defined here
  --> main.rs:4:4
   |
 4 | fn climb(height: Meters) {
   |    ^^^^^ --------------
```

Обёртка из одного поля (newtype) создаёт отдельный тип без накладных расходов во время выполнения.

## Перечисления с данными

```rust
#[derive(Debug)]
enum Shape {
    Circle { radius: f64 },
    Rect { w: f64, h: f64 },
    Empty,
}

impl Shape {
    fn area(&self) -> f64 {
        match self {
            Shape::Circle { radius } => std::f64::consts::PI * radius * radius,
            Shape::Rect { w, h } => w * h,
            Shape::Empty => 0.0,
        }
    }
}

fn main() {
    let shapes = [
        Shape::Circle { radius: 1.0 },
        Shape::Rect { w: 2.0, h: 3.0 },
        Shape::Empty,
    ];
    for s in &shapes {
        println!("{s:?} -> {:.2}", s.area());
    }
}
```

```text
Circle { radius: 1.0 } -> 3.14
Rect { w: 2.0, h: 3.0 } -> 6.00
Empty -> 0.00
```

```rust
enum Command {
    Start,
    Stop,
    Pause,
}

fn run(c: Command) {
    match c {
        Command::Start => println!("start"),
        Command::Stop => println!("stop"),
    }
}

fn main() {
    run(Command::Pause);
}
```

```text
error[E0004]: non-exhaustive patterns: `Command::Pause` not covered
  --> main.rs:8:11
   |
 8 |     match c {
   |           ^ pattern `Command::Pause` not covered
   |
note: `Command` defined here
  --> main.rs:1:6
   |
 1 | enum Command {
   |      ^^^^^^^
...
 4 |     Pause,
   |     ----- not covered
   = note: the matched value is of type `Command`
help: ensure that all possible cases are being handled by adding a match arm with a wildcard pattern or an explicit pattern as shown
   |
10 ~         Command::Stop => println!("stop"),
11 ~         Command::Pause => todo!(),
   |
```

Это главное преимущество: добавив вариант, вы получите ошибку во всех местах, где он не обработан. Ветвь `_` это отключает.

## Option

```rust
fn find_age(name: &str) -> Option<u32> {
    match name {
        "Ann" => Some(30),
        _ => None,
    }
}

fn main() {
    match find_age("Ann") {
        Some(age) => println!("age {age}"),
        None => println!("unknown"),
    }
    if let Some(age) = find_age("Ann") {
        println!("{age}");
    }
    let Some(age) = find_age("Bob") else {
        println!("no Bob");
        return;
    };
    println!("{age}");
}
```

```text
age 30
30
no Bob
```

```rust
fn main() {
    let age: Option<u32> = Some(30);
    println!("{}", age + 1);
}
```

```text
error[E0369]: cannot add `{integer}` to `Option<u32>`
   --> main.rs:3:24
    |
  3 |     println!("{}", age + 1);
    |                    --- ^ - {integer}
    |                    |
    |                    Option<u32>
    |
```

Значение сначала нужно достать — забыть проверку на отсутствие невозможно.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [Структуры и методы в Go](../../../golang/modules/03-functions-structs-methods/overview.ru.md)

## Источники

- [The Book: structs](https://doc.rust-lang.org/book/ch05-00-structs.html)
- [The Book: enums and pattern matching](https://doc.rust-lang.org/book/ch06-00-enums.html)
- [Reference: patterns](https://doc.rust-lang.org/reference/patterns.html)
- [std::option](https://doc.rust-lang.org/std/option/)
- [Reference: type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [Reference: non_exhaustive](https://doc.rust-lang.org/reference/attributes/type_system.html#the-non_exhaustive-attribute)
