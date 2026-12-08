---
title: "07 · Тестирование: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 07-testing
part: 1
tags: [rust, testing, cargo-test, doctest, clippy]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 07 · Тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Три вида тестов

`src/lib.rs`:

```rust
/// Adds a tax percentage to a price in cents.
///
/// ```
/// assert_eq!(learn::with_tax(1000, 20), 1200);
/// ```
pub fn with_tax(cents: u64, percent: u64) -> u64 {
    cents + round_half_up(cents * percent, 100)
}

fn round_half_up(value: u64, by: u64) -> u64 {
    (value + by / 2) / by
}

#[cfg(test)]
mod tests {
    #[test]
    fn private_functions_are_testable() {
        assert_eq!(super::round_half_up(150, 100), 2);
    }
}
```

`tests/pricing.rs`:

```rust
// An integration test: a separate crate that sees only the public API.
use learn::with_tax;

#[test]
fn zero_tax_changes_nothing() {
    assert_eq!(with_tax(999, 0), 999);
}
```

```console
$ cargo test -q
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
all doctests ran in 0.36s; merged doctests compilation took 0.27s
```

Запускаются по очереди unit-тесты, интеграционные и doc-тесты. Фильтр по имени и выбор цели:

```console
$ cargo test --lib private
running 1 test
test tests::private_functions_are_testable ... ok
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

## Подмены через трейты

```rust
use std::cell::RefCell;

// The code under test depends on a trait, not on a concrete mail server.
trait Mailer {
    fn send(&self, to: &str, text: &str) -> Result<(), String>;
}

fn welcome(mailer: &impl Mailer, user: &str) -> Result<(), String> {
    mailer
        .send(user, "welcome")
        .map_err(|e| format!("welcoming {user}: {e}"))
}

#[derive(Default)]
struct Recording {
    sent: RefCell<Vec<String>>,
    fail: bool,
}

impl Mailer for Recording {
    fn send(&self, to: &str, text: &str) -> Result<(), String> {
        if self.fail {
            return Err("server down".into());
        }
        self.sent.borrow_mut().push(format!("{to}:{text}"));
        Ok(())
    }
}

#[test]
fn sends_one_message() {
    let mailer = Recording::default();
    welcome(&mailer, "ann").unwrap();
    assert_eq!(*mailer.sent.borrow(), ["ann:welcome"]);
}

#[test]
fn reports_the_user_on_failure() {
    let mailer = Recording {
        fail: true,
        ..Default::default()
    };
    assert_eq!(
        welcome(&mailer, "bob").unwrap_err(),
        "welcoming bob: server down"
    );
}
```

```text

running 2 tests
test reports_the_user_on_failure ... ok
test sends_one_message ... ok

test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

## Табличные тесты

```rust
fn grade(score: u32) -> char {
    match score {
        90.. => 'A',
        75.. => 'B',
        _ => 'C',
    }
}

#[test]
fn boundaries() {
    for (score, want) in [
        (100, 'A'),
        (90, 'A'),
        (89, 'B'),
        (75, 'B'),
        (74, 'C'),
        (0, 'C'),
    ] {
        assert_eq!(grade(score), want, "score {score}");
    }
}
```

```text

running 1 test
test boundaries ... ok

test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

Один тест остановится на первом несовпадении, поэтому пишите в сообщении, какой случай упал.

## clippy и rustfmt

`src/main.rs`:

```rust
fn main() {
    let items = vec![1, 2, 3];
    for i in 0..items.len() {
        println!("{}", items[i]);
    }
    let flag = items.len() > 0;
    if flag == true {
        println!("not empty");
    }
}
```

```console
$ cargo clippy -q
warning: the loop variable `i` is only used to index `items`
 --> src\main.rs:3:14
  |
3 |     for i in 0..items.len() {
  |              ^^^^^^^^^^^^^^
  |
note: for this index operation
 --> src\main.rs:4:24
  |
4 |         println!("{}", items[i]);
  |                        ^^^^^^^^
  = help: for further information visit https://rust-lang.github.io/rust-clippy/rust-1.100.0/index.html#needless_range_loop
  = note: `#[warn(clippy::needless_range_loop)]` on by default
help: consider using an iterator
  |
3 -     for i in 0..items.len() {
3 +     for <item> in &items {
  |

warning: length comparison to zero
 --> src\main.rs:6:16
  |
6 |     let flag = items.len() > 0;
  |                ^^^^^^^^^^^^^^^ help: using `!is_empty` is clearer and more explicit: `!items.is_empty()`
  |
  = help: for further information visit https://rust-lang.github.io/rust-clippy/rust-1.100.0/index.html#len_zero
  = note: `#[warn(clippy::len_zero)]` on by default

warning: equality checks against true are unnecessary
 --> src\main.rs:7:8
  |
7 |     if flag == true {
  |        ^^^^^^^^^^^^ help: try: `flag`
  |
  = help: for further information visit https://rust-lang.github.io/rust-clippy/rust-1.100.0/index.html#bool_comparison
  = note: `#[warn(clippy::bool_comparison)]` on by default

warning: useless use of `vec!`
 --> src\main.rs:2:17
  |
2 |     let items = vec![1, 2, 3];
  |                 ^^^^^^^^^^^^^ help: you can use an array directly: `[1, 2, 3]`
  |
  = help: for further information visit https://rust-lang.github.io/rust-clippy/rust-1.100.0/index.html#useless_vec
  = note: `#[warn(clippy::useless_vec)]` on by default
```

Проверка форматирования для CI — молчание означает успех:

```console
$ cargo fmt --check
```

`cargo clippy --all-targets -- -D warnings` превращает замечания в ошибку сборки.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [05 · Обработка ошибок](../../modules/05-error-handling/overview.ru.md)
- [06 · Модули и крейты](../../modules/06-modules-and-crates/overview.ru.md)
- [Тестирование в Go](../../../golang/modules/07-testing/overview.ru.md)
- [Unit-тесты в .NET](../../../csharp/modules/16-testing-unit/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [The Book: testing](https://doc.rust-lang.org/book/ch11-00-testing.html)
- [cargo test](https://doc.rust-lang.org/cargo/commands/cargo-test.html)
- [rustc: tests](https://doc.rust-lang.org/rustc/tests/index.html)
- [rustdoc: documentation tests](https://doc.rust-lang.org/rustdoc/write-documentation/documentation-tests.html)
- [Clippy](https://doc.rust-lang.org/clippy/)
