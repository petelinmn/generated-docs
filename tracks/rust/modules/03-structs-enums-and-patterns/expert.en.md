---
title: "03 · Structs, enums and patterns: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 03-structs-enums-and-patterns
part: 1
tags: [rust, struct, enum, pattern-matching, option]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 03 · Structs, enums and patterns: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Layout, discriminants and recursion.

## Enum size

```rust
use std::mem::size_of;

enum Message {
    Quit,
    Move { x: i32, y: i32 },
    Write(String),
}

fn main() {
    println!(
        "String {} Message {}",
        size_of::<String>(),
        size_of::<Message>()
    );
    println!(
        "&u8 {} Option<&u8> {}",
        size_of::<&u8>(),
        size_of::<Option<&u8>>()
    );
    println!(
        "u32 {} Option<u32> {}",
        size_of::<u32>(),
        size_of::<Option<u32>>()
    );
}
```

```text
String 24 Message 24
&u8 8 Option<&u8> 8
u32 4 Option<u32> 8
```

An enum is as large as its largest variant needs, plus a tag if there is nowhere to hide it. `Option<&T>` is no bigger than `&T`: the invalid null value encodes `None` (the niche optimization). This is guaranteed for references, `Box`, function pointers, `NonNull` and the `NonZero` numbers; other layouts are not promised.

## Discriminants

```rust
#[derive(Debug, Clone, Copy)]
enum Status {
    Ok = 200,
    NotFound = 404,
}

impl TryFrom<u16> for Status {
    type Error = u16;

    fn try_from(code: u16) -> Result<Self, u16> {
        match code {
            200 => Ok(Status::Ok),
            404 => Ok(Status::NotFound),
            other => Err(other),
        }
    }
}

fn main() {
    println!("{}", Status::NotFound as u16);
    println!("{:?} {:?}", Status::try_from(200), Status::try_from(500));
}
```

```text
404
Ok(Ok) Err(500)
```

The language gives no conversion from a number back: write `TryFrom` or use a crate with a derive macro.

## Recursive types

```rust
enum List {
    Node(i32, Box<List>), // Box gives the recursive variant a known size
    End,
}

fn sum(list: &List) -> i32 {
    match list {
        List::Node(v, next) => v + sum(next),
        List::End => 0,
    }
}

fn main() {
    use List::{End, Node};
    let list = Node(1, Box::new(Node(2, Box::new(End))));
    println!("{}", sum(&list));
}
```

```text
3
```

## Pattern reference

| Pattern | Meaning |
|---|---|
| `_` | any value, not bound |
| `x` | bind |
| `1 \| 2` | either alternative |
| `1..=5` | a range |
| `..` | the remaining fields or elements |
| `n @ 1..=5` | test and bind |
| `(a, b)`, `S { x, .. }` | destructuring |
| `ref x`, `mut x` | how to bind |
| `if condition` | an extra check (a guard) |

A guarded arm does not count towards exhaustiveness. `#[non_exhaustive]` on a public `enum` makes other crates keep a `_` arm, so new variants do not break them.

> ⚠️ Check: `ref` and `#[non_exhaustive]` were not run here.

## Interview questions

<details><summary>1. `self` versus `&self`?</summary>

The method consumes the value.

→ [basics](basics.en.md#structs-and-methods)

</details>

<details><summary>2. Why a newtype?</summary>

A distinct type at no cost.

→ [basics](basics.en.md#tuple-structs)

</details>

<details><summary>3. What is an exhaustive `match`?</summary>

Every variant is handled.

→ [basics](basics.en.md#enums-with-data)

</details>

<details><summary>4. Why `Option` over `null`?</summary>

Absence is in the type and must be handled.

→ [basics](basics.en.md#option)

</details>

<details><summary>5. What does `@` do?</summary>

Binds a value that matched.

→ [advanced](advanced.en.md#patterns)

</details>

<details><summary>6. `map` versus `and_then`?</summary>

`and_then` for functions returning `Option`.

→ [advanced](advanced.en.md#option-combinators)

</details>

<details><summary>7. When is `expect` fine?</summary>

When absence is a bug.

→ [advanced](advanced.en.md#unwrap-and-expect)

</details>

<details><summary>8. Why is `Option<&T>` no bigger than `&T`?</summary>

`None` uses the null address.

→ [expert](expert.en.md#enum-size)

</details>

<details><summary>9. Is `500 as Status` possible?</summary>

No, write a conversion.

→ [expert](expert.en.md#discriminants)

</details>

<details><summary>10. Why `Box` in a recursive type?</summary>

To give it a finite size.

→ [expert](expert.en.md#recursive-types)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [Go structs and methods](../../../golang/modules/03-functions-structs-methods/overview.en.md)

## Sources

- [The Book: structs](https://doc.rust-lang.org/book/ch05-00-structs.html)
- [The Book: enums and pattern matching](https://doc.rust-lang.org/book/ch06-00-enums.html)
- [Reference: patterns](https://doc.rust-lang.org/reference/patterns.html)
- [std::option](https://doc.rust-lang.org/std/option/)
- [Reference: type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [Reference: non_exhaustive](https://doc.rust-lang.org/reference/attributes/type_system.html#the-non_exhaustive-attribute)
