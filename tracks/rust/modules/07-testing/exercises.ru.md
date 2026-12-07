---
title: "Упражнения: 07 · Тестирование"
lang: ru
track: rust
kind: module
doc: exercises
slug: 07-testing
part: 1
tags: [rust, testing, cargo-test, doctest, clippy]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Упражнения: 07 · Тестирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Тесты на разбор версии

**Задача:** напишите `parse` для `"1.2"` и тесты на успех и ошибку.

**Ожидаемый результат:** Два пройденных теста.

<details><summary>Подсказка</summary>

`split_once` и `?`.

</details>

<details><summary>Решение</summary>

```rust
fn parse(text: &str) -> Option<(u32, u32)> {
    let (major, minor) = text.split_once('.')?;
    Some((major.parse().ok()?, minor.parse().ok()?))
}

#[test]
fn parses_two_numbers() {
    assert_eq!(parse("1.2"), Some((1, 2)));
}

#[test]
fn rejects_garbage() {
    for bad in ["1", "a.b", ""] {
        assert_eq!(parse(bad), None, "input {bad:?}");
    }
}
```

```text

running 2 tests
test parses_two_numbers ... ok
test rejects_garbage ... ok

test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

</details>

## 2. Подменить часы

**Задача:** протестируйте функцию, зависящую от текущего часа.

**Ожидаемый результат:** Один пройденный тест.

<details><summary>Подсказка</summary>

Трейт `Clock` с методом `hour`.

</details>

<details><summary>Решение</summary>

```rust
trait Clock {
    fn hour(&self) -> u32;
}

struct Fixed(u32);

impl Clock for Fixed {
    fn hour(&self) -> u32 {
        self.0
    }
}

fn greeting(clock: &impl Clock) -> &'static str {
    if clock.hour() < 12 {
        "morning"
    } else {
        "evening"
    }
}

#[test]
fn depends_on_the_hour() {
    assert_eq!(greeting(&Fixed(9)), "morning");
    assert_eq!(greeting(&Fixed(18)), "evening");
}
```

```text

running 1 test
test depends_on_the_hour ... ok

test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

</details>

## 3. Тест инварианта

**Задача:** стек не должен извлекать больше, чем положили.

**Ожидаемый результат:** Один пройденный тест.

<details><summary>Подсказка</summary>

Проверяйте и значения, и `None`.

</details>

<details><summary>Решение</summary>

```rust
#[derive(Default)]
struct Stack(Vec<i32>);

impl Stack {
    fn push(&mut self, v: i32) {
        self.0.push(v);
    }

    fn pop(&mut self) -> Option<i32> {
        self.0.pop()
    }
}

#[test]
fn pops_in_reverse_order_then_nothing() {
    let mut s = Stack::default();
    s.push(1);
    s.push(2);
    assert_eq!((s.pop(), s.pop(), s.pop()), (Some(2), Some(1), None));
}
```

```text

running 1 test
test pops_in_reverse_order_then_nothing ... ok

test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

</details>
