---
title: "03 · Структуры, перечисления, шаблоны: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 03-structs-enums-and-patterns
part: 1
tags: [rust, struct, enum, pattern-matching, option]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 03 · Структуры, перечисления, шаблоны: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Шаблоны

```rust
struct Point {
    x: i32,
    y: i32,
}

fn describe(p: &Point) -> String {
    match *p {
        Point { x: 0, y: 0 } => "origin".to_string(),
        Point { x, y: 0 } => format!("on x at {x}"),
        Point { x: 0, .. } => "on y".to_string(),
        Point { x, y } if x == y => "diagonal".to_string(),
        Point { x: n @ 1..=9, .. } => format!("small x = {n}"),
        _ => "elsewhere".to_string(),
    }
}

fn main() {
    for (x, y) in [(0, 0), (5, 0), (0, 5), (4, 4), (3, 8), (50, 1)] {
        println!("{}", describe(&Point { x, y }));
    }
}
```

```text
origin
on x at 5
on y
diagonal
small x = 3
elsewhere
```

```rust
fn shape(v: &[i32]) -> String {
    match v {
        [] => "empty".into(),
        [only] => format!("one: {only}"),
        [first, .., last] if first == last => "same ends".into(),
        [first, rest @ ..] => format!("{first} then {} more", rest.len()),
    }
}

fn main() {
    for v in [&[][..], &[7], &[1, 2, 1], &[1, 2, 3]] {
        println!("{}", shape(v));
    }
}
```

```text
empty
one: 7
same ends
1 then 2 more
```

## Комбинаторы Option

```rust
fn main() {
    let some: Option<i32> = Some(4);
    let none: Option<i32> = None;

    println!("{:?} {:?}", some.map(|n| n * 10), none.map(|n| n * 10));
    println!("{} {}", some.unwrap_or(0), none.unwrap_or_default());
    println!(
        "{:?}",
        some.and_then(|n| if n > 10 { Some(n) } else { None })
    );
    println!("{:?}", some.filter(|n| n % 2 == 0));
    println!("{:?} {:?}", none.or(Some(1)), some.zip(Some('a')));
    println!("{:?}", some.ok_or("missing"));
    println!(
        "{} {}",
        some.is_some_and(|n| n > 3),
        matches!(some, Some(1..=9))
    );
}
```

```text
Some(40) None
4 0
None
Some(4)
Some(1) Some((4, 'a'))
Ok(4)
true true
```

## unwrap и expect

```rust
fn main() {
    let config: Option<&str> = None;
    config.expect("config must be set");
}
```

```text

thread 'main' panicked at main.rs:3:12:
config must be set
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

`unwrap` уместен в тестах, примерах и там, где отсутствие значения означает ошибку программы; тогда лучше `expect` с объяснением. Для ожидаемых случаев используйте `match`, `?` или `unwrap_or`.

## match по ссылке

```rust
#[derive(Debug)]
struct Job {
    name: Option<String>,
}

fn main() {
    let mut job = Job {
        name: Some("build".into()),
    };

    if let Some(name) = &job.name {
        println!("{name}"); // borrows: job.name is untouched
    }
    if let Some(name) = &mut job.name {
        name.push('!');
    }
    println!("{job:?} {:?}", job.name.as_deref());
}
```

```text
build
Job { name: Some("build!") } Some("build!")
```

Сопоставляя ссылку, вы получаете в шаблоне ссылки — значение не перемещается.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [Структуры и методы в Go](../../../golang/modules/03-functions-structs-methods/overview.ru.md)

## Источники

- [The Book: structs](https://doc.rust-lang.org/book/ch05-00-structs.html)
- [The Book: enums and pattern matching](https://doc.rust-lang.org/book/ch06-00-enums.html)
- [Reference: patterns](https://doc.rust-lang.org/reference/patterns.html)
- [std::option](https://doc.rust-lang.org/std/option/)
- [Reference: type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [Reference: non_exhaustive](https://doc.rust-lang.org/reference/attributes/type_system.html#the-non_exhaustive-attribute)
