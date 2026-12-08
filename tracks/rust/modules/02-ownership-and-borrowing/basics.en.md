---
title: "02 · Ownership and borrowing: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 02-ownership-and-borrowing
part: 1
tags: [rust, ownership, borrowing, references, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 02 · Ownership and borrowing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Ownership, moves and references.

## Moves and copies

```rust
fn main() {
    let a = String::from("data");
    let b = a; // ownership moves to b
    println!("{a} {b}");
}
```

```text
error[E0382]: borrow of moved value: `a`
 --> main.rs:4:16
  |
2 |     let a = String::from("data");
  |         - move occurs because `a` has type `String`, which does not implement the `Copy` trait
3 |     let b = a; // ownership moves to b
  |             - value moved here
4 |     println!("{a} {b}");
  |                ^ value borrowed here after move
  |
help: consider cloning the value if the performance cost is acceptable
  |
3 |     let b = a.clone(); // ownership moves to b
  |              ++++++++
```

A string has a heap buffer. Two owning variables would free it twice, so assignment transfers ownership.

```rust
fn main() {
    let a = String::from("data");
    let b = a.clone(); // an explicit deep copy
    println!("{a} {b}");

    let x = 5;
    let y = x; // i32 is Copy: x stays usable
    println!("{x} {y}");
}
```

```text
data data
5 5
```

`Copy` is implemented by types that are safe to copy bit by bit: numbers, `bool`, `char`, `&T` references, and tuples and arrays of such types.

## Passing to functions

```rust
fn consume(s: String) -> usize {
    s.len()
} // s is dropped here

fn borrow(s: &str) -> usize {
    s.len()
}

fn shout(s: &mut String) {
    s.push('!');
}

fn main() {
    let mut name = String::from("Ann");
    println!("{}", borrow(&name));
    shout(&mut name);
    println!("{name}");
    println!("{}", consume(name)); // name cannot be used afterwards
}
```

```text
3
Ann!
4
```

## Dropping

```rust
struct Noisy(&'static str);

impl Drop for Noisy {
    fn drop(&mut self) {
        println!("drop {}", self.0);
    }
}

fn take(_value: Noisy) {
    println!("inside take");
}

fn main() {
    let _a = Noisy("a");
    let b = Noisy("b");
    let _c = Noisy("c");
    take(b);
    println!("end of main");
}
```

```text
inside take
drop b
end of main
drop c
drop a
```

Variables are dropped in reverse declaration order; a moved value is dropped by its new owner. Files close and locks release the same way (RAII).

## Reference rules

```rust
fn main() {
    let mut v = vec![1, 2, 3];
    let first = &mut v;
    let second = &mut v;
    first.push(4);
    second.push(5);
}
```

```text
error[E0499]: cannot borrow `v` as mutable more than once at a time
 --> main.rs:4:18
  |
3 |     let first = &mut v;
  |                 ------ first mutable borrow occurs here
4 |     let second = &mut v;
  |                  ^^^^^^ second mutable borrow occurs here
5 |     first.push(4);
  |     ----- first borrow later used here
```

```rust
fn main() {
    let mut v = vec![1, 2, 3];
    let first = &v[0];
    v.push(4); // may reallocate and leave `first` dangling
    println!("{first}");
}
```

```text
error[E0502]: cannot borrow `v` as mutable because it is also borrowed as immutable
 --> main.rs:4:5
  |
3 |     let first = &v[0];
  |                  - immutable borrow occurs here
4 |     v.push(4); // may reallocate and leave `first` dangling
  |     ^^^^^^^^^ mutable borrow occurs here
5 |     println!("{first}");
  |                ----- immutable borrow later used here
```

```rust
fn main() {
    let mut v = vec![1, 2, 3];
    let first = &v[0];
    println!("{first}"); // the last use: the borrow ends here
    v.push(4);

    let r1 = &v;
    let r2 = &v; // any number of shared borrows
    println!("{r1:?} {}", r2.len());
}
```

```text
1
[1, 2, 3, 4] 4
```

A borrow lasts until the reference's last use, not to the end of the block.

## Dangling references

```rust
fn make() -> &String {
    let s = String::from("local");
    &s
}

fn main() {
    println!("{}", make());
}
```

```text
error[E0106]: missing lifetime specifier
 --> main.rs:1:14
  |
1 | fn make() -> &String {
  |              ^ expected named lifetime parameter
  |
  = help: this function's return type contains a borrowed value, but there is no value for it to be borrowed from
help: consider using the `'static` lifetime, but this is uncommon unless you're returning a borrowed value from a `const` or a `static`
  |
1 | fn make() -> &'static String {
  |               +++++++
help: instead, you are more likely to want to return an owned value
  |
1 - fn make() -> &String {
1 + fn make() -> String {
  |
```

A local value vanishes on return. Return the value itself: a move is cheap and the heap data is not copied.

## Slices

```rust
fn first_word(s: &str) -> &str {
    s.split(' ').next().unwrap_or("")
}

fn sum(values: &[i32]) -> i32 {
    values.iter().sum()
}

fn main() {
    let text = String::from("hello world");
    println!("{}", first_word(&text)); // &String coerces to &str
    println!("{}", first_word("literal text"));

    let numbers = vec![1, 2, 3, 4];
    println!(
        "{} {} {}",
        sum(&numbers),
        sum(&numbers[1..3]),
        sum(&[10, 20])
    );
}
```

```text
hello
literal
10 5 30
```

A slice is a reference to part of someone else's data: an address and a length. `&str` and `&[T]` parameters accept more callers than `&String` and `&Vec<T>`.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Basics and Cargo](../../modules/01-basics-and-cargo/overview.en.md)
- [Go slices and shared memory](../../../golang/modules/02-slices-maps-strings/overview.en.md)
- [Memory and GC in .NET](../../../csharp/modules/12-memory-and-gc/overview.en.md)

## Sources

- [The Book: ownership](https://doc.rust-lang.org/book/ch04-00-understanding-ownership.html)
- [Reference: destructors](https://doc.rust-lang.org/reference/destructors.html)
- [std::marker::Copy](https://doc.rust-lang.org/std/marker/trait.Copy.html)
- [std::mem](https://doc.rust-lang.org/std/mem/index.html)
- [slice::split_at_mut](https://doc.rust-lang.org/std/primitive.slice.html#method.split_at_mut)
- [Rustonomicon: references](https://doc.rust-lang.org/nomicon/references.html)
