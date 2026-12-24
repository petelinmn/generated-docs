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
updated: 2026-12-24
---

# 02 · Ownership and borrowing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 01](../01-basics-and-cargo/basics.en.md) variables held numbers and short values. But strings, vectors and other heap data must be released at some point and every language has its own answer: a garbage collector, manual management or rules. Rust chooses rules checked by the compiler. The module explains ownership, moves, borrowing and slices. By the end of the module the reader can:

- predict when a value is moved, copied or cloned;
- pass data into functions by value, by reference and by mutable reference;
- read the errors `E0382`, `E0499`, `E0502`, `E0106`;
- use the slices `&str` and `&[T]` in function parameters.

## The model: a thing has one owner

**Ownership** has three rules: every value has exactly one owner; when the owner goes out of scope the value is freed (**`Drop`**); an assignment or a pass into a function **moves** ownership. An analogy: a key to a flat in a single copy: hand over the key and you can no longer enter yourself. **Borrowing** is a temporary grant of access without passing ownership: `&T` — read (any number of readers), `&mut T` — change (only one and without readers at the same time). This is how the compiler rules out races and dangling references without a garbage collector. Values safe to copy bit by bit (numbers, `bool`, `char`) implement **`Copy`** and are not moved.

```mermaid
flowchart LR
  A["let a = String::from(data)"] -->|"let b = a (move)"| B["b owns the heap buffer"]
  A -.->|"a is no longer usable"| X["E0382"]
  B -->|"&b"| R1["many readers"]
  B -->|"&mut b"| W["one writer, no readers"]
  B -->|"end of scope"| D["Drop: freed once"]
```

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

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a function only reads data | a parameter `&str`, `&[T]` | `String`, `Vec<T>` (takes ownership) |
| a function changes the caller's data | `&mut T` | returning a new value if a copy is cheap |
| a function must keep the value | a parameter by value (`String`) | a reference (needs a lifetime) |
| a value is needed in two places | an explicit `.clone()` or `Rc`/`Arc` ([module 11](../11-smart-pointers/basics.en.md)) | implicit copies |
| release a resource (a file, a lock) at the end of a scope | RAII through `Drop` | manual closing |

Comparison with analogues: In [Go](../../../golang/modules/02-slices-maps-strings/basics.en.md) slices share memory and responsibility for it lies with the programmer; in Rust the compiler will not let data be changed while it is being looked at. In [C#](../../../csharp/modules/12-memory-and-gc/overview.en.md) freeing is managed by a collector and there are no questions of ownership; the price of Rust is rules that must be learned but there are no collection pauses. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does the compiler say for `let s = String::from("a"); let t = s; println!("{}", s.len());`?
2. Does the program print anything for `#[derive(Clone, Copy)] struct P { x: i32 }` if `show(p)` is called twice with one `p`?
3. What does the compiler report for `let r; { let x = 5; r = &x; } println!("{r}");`?

<details>
<summary>Answers</summary>

1. The error `E0382: borrow of moved value: s`: after `let t = s` the owner is `t` and `s` cannot be used; the fix is `s.clone()` or borrowing `&s`.
2. Yes, `P { x: 1 }` twice (it compiles): a type with `Copy` is not moved but copied bit by bit so `p` stays available.
3. The error `E0597: x does not live long enough`: the reference `r` outlived `x` which is freed at the end of the inner block; this is the same protection from dangling references.

</details>

## Summary

- Every value has one owner; when the owner leaves the scope the value is freed (`Drop`) so there are no leaks or double frees.
- Assignment and passing into a function move ownership; `Copy` types (numbers, `bool`, `char`) are copied and the rest needs an explicit `.clone()`.
- `&T` is any number of readers and `&mut T` is one writer without readers; a borrow ends at the last use of the reference.
- A reference to a local value cannot be returned (`E0106`, `E0597`): the value itself is returned.
- The parameters `&str` and `&[T]` accept more callers than `&String` and `&Vec<T>`.

**Next:** how to describe your own data types — structs, enums and pattern matching — in [module 03](../03-structs-enums-and-patterns/basics.en.md).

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
