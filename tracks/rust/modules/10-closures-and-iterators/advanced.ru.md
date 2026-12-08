---
title: "10 · Замыкания и итераторы: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 10-closures-and-iterators
part: 2
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 10 · Замыкания и итераторы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Fn, FnMut, FnOnce

```rust
fn call_twice(f: impl Fn() -> u32) -> u32 {
    f() + f()
}

fn call_mut(mut f: impl FnMut()) {
    f();
    f();
}

fn call_once(f: impl FnOnce() -> String) -> String {
    f()
}

fn main() {
    let base = 10;
    println!("{}", call_twice(|| base + 1)); // reads: Fn

    let mut count = 0;
    call_mut(|| count += 1); // modifies: FnMut
    println!("{count}");

    let name = String::from("Ann");
    println!("{}", call_once(move || name)); // gives away: FnOnce
}
```

```text
22
2
Ann
```

```rust
fn call_twice(f: impl Fn() -> String) {
    f();
    f();
}

fn main() {
    let name = String::from("Ann");
    call_twice(move || name);
}
```

```text
error[E0507]: cannot move out of `name`, a captured variable in an `Fn` closure
 --> main.rs:8:24
  |
7 |     let name = String::from("Ann");
  |         ----   ------------------- move occurs because `name` has type `String`, which does not implement the `Copy` trait
  |         |
  |         captured outer variable
8 |     call_twice(move || name);
  |                ------- ^^^^ `name` is moved here
  |                |
  |                captured by this `Fn` closure
  |
help: `Fn` and `FnMut` closures require captured values to be able to be consumed multiple times, but `FnOnce` closures may consume them only once
 --> main.rs:1:23
  |
1 | fn call_twice(f: impl Fn() -> String) {
  |                       ^^^^^^^^^^^^^^
```

| Трейт | Что делает с захваченным | Сколько раз вызывать |
|---|---|---|
| `FnOnce` | может отдать | один |
| `FnMut` | может менять | много, нужен `mut` |
| `Fn` | только читает | много, в том числе разделяемо |

Принимайте самый широкий подходящий: `FnOnce`, если вызываете раз.

## Возврат и хранение

```rust
fn adder(n: i32) -> impl Fn(i32) -> i32 {
    move |x| x + n // without move, `n` would dangle
}

fn pick(double: bool) -> Box<dyn Fn(i32) -> i32> {
    if double {
        Box::new(|x| x * 2)
    } else {
        Box::new(|x| x + 1)
    }
}

fn square(x: i32) -> i32 {
    x * x
}

fn main() {
    println!("{} {}", adder(5)(1), pick(true)(10));
    let steps: [fn(i32) -> i32; 2] = [square, |x| x - 1];
    println!("{}", steps.iter().fold(4, |acc, f| f(acc)));
}
```

```text
6 20
15
```

`move` перемещает (или копирует) захваченное внутрь замыкания. Он не меняет, какие трейты замыкание реализует: это зависит от того, что делает тело.

## Адаптеры

```rust
fn main() {
    let v = [1, 2, 3, 4, 5, 6];

    println!(
        "{:?}",
        v.iter().enumerate().skip(1).step_by(2).collect::<Vec<_>>()
    );
    println!("{:?}", v.iter().take_while(|x| **x < 4).collect::<Vec<_>>());
    println!("{:?}", v.iter().zip("abc".chars()).collect::<Vec<_>>());
    println!(
        "{:?}",
        [[1, 2], [3, 4]].iter().flatten().rev().collect::<Vec<_>>()
    );
    println!(
        "{:?}",
        "a b".split(' ').flat_map(|w| [w, w]).collect::<String>()
    );
    println!(
        "{:?}",
        v.iter()
            .scan(0, |sum, x| {
                *sum += x;
                Some(*sum)
            })
            .collect::<Vec<_>>()
    );
    let (even, odd): (Vec<u32>, Vec<u32>) = v.iter().partition(|x| *x % 2 == 0);
    println!("{even:?} {odd:?}");
    println!(
        "{}",
        v.iter().fold(String::new(), |s, x| s + &x.to_string())
    );
    println!("{:?}", v.iter().copied().reduce(|a, b| a * b));

    let mut it = v.iter().peekable();
    println!("peek {:?}", it.peek()); // looks without advancing
    println!("next {:?}", it.next());
}
```

```text
[(1, 2), (3, 4), (5, 6)]
[1, 2, 3]
[(1, 'a'), (2, 'b'), (3, 'c')]
[4, 3, 2, 1]
"aabb"
[1, 3, 6, 10, 15, 21]
[2, 4, 6] [1, 3, 5]
123456
Some(720)
peek Some(1)
next Some(1)
```

## Свой итератор

```rust
struct Countdown(u32);

impl Iterator for Countdown {
    type Item = u32;

    fn next(&mut self) -> Option<u32> {
        if self.0 == 0 {
            return None;
        }
        self.0 -= 1;
        Some(self.0 + 1)
    }
}

struct Team {
    members: Vec<String>,
}

// This makes `for m in &team` work.
impl<'a> IntoIterator for &'a Team {
    type Item = &'a String;
    type IntoIter = std::slice::Iter<'a, String>;

    fn into_iter(self) -> Self::IntoIter {
        self.members.iter()
    }
}

fn main() {
    println!("{:?}", Countdown(3).collect::<Vec<_>>());
    println!("{}", Countdown(5).filter(|n| n % 2 == 1).sum::<u32>()); // all adapters come free

    let team = Team {
        members: vec!["Ann".into(), "Bob".into()],
    };
    for m in &team {
        print!("{m} ");
    }
    println!();
}
```

```text
[3, 2, 1]
9
Ann Bob 
```

## Генерация последовательностей

```rust
use std::iter;

fn main() {
    let powers = iter::successors(Some(1u64), |x| x.checked_mul(10));
    println!("{}", powers.count());

    let mut state = (0, 1);
    let fib = iter::from_fn(move || {
        let out = state.0;
        state = (state.1, state.0 + state.1);
        Some(out)
    });
    println!("{:?}", fib.take(8).collect::<Vec<_>>());

    println!(
        "{:?}",
        iter::repeat("ab")
            .take(3)
            .chain(iter::once("c"))
            .collect::<String>()
    );
    println!("{:?}", (0..).map(|x| x * x).skip_while(|x| *x < 10).next());
}
```

```text
20
[0, 1, 1, 2, 3, 5, 8, 13]
"abababc"
Some(16)
```

Бесконечный итератор безопасен, пока цепочку ограничивает `take` или потребитель с ранним выходом.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
