---
title: "08 · Traits and generics: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 08-traits-and-generics
part: 2
tags: [rust, traits, generics, polymorphism, monomorphization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 08 · Traits and generics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Coherence, monomorphization and a reference.

## The orphan rule

```rust
use std::fmt;

impl fmt::Display for Vec<u8> {
    fn fmt(&self, f: &mut fmt::Formatter) -> fmt::Result {
        write!(f, "bytes")
    }
}

fn main() {}
```

```text
error[E0117]: only traits defined in the current crate can be implemented for types defined outside of the crate
 --> main.rs:3:1
  |
3 | impl fmt::Display for Vec<u8> {
  | ^^^^^^^^^^^^^^^^^^^^^^-------
  |                       |
  |                       `Vec` is not defined in the current crate
  |
  = note: impl doesn't have any local type before any uncovered type parameters
  = note: for more information see https://doc.rust-lang.org/reference/items/implementations.html#orphan-rules
  = note: define and implement a trait or new type instead
```

An implementation is allowed only if your crate declares the trait or the type. Otherwise two crates could provide conflicting ones. The workarounds:

```rust
// An extension trait implemented for every type that is Display.
trait Shout {
    fn shout(&self) -> String;
}

impl<T: std::fmt::Display> Shout for T {
    fn shout(&self) -> String {
        self.to_string().to_uppercase()
    }
}

struct Wrapper(Vec<String>); // a newtype gets around the orphan rule

impl std::fmt::Display for Wrapper {
    fn fmt(&self, f: &mut std::fmt::Formatter) -> std::fmt::Result {
        write!(f, "[{}]", self.0.join(", "))
    }
}

fn main() {
    println!("{} {}", "abc".shout(), true.shout());
    println!("{}", Wrapper(vec!["a".into(), "b".into()]).shout());
}
```

```text
ABC TRUE
[A, B]
```

## Monomorphization and const generics

For each set of concrete types the compiler produces its own copy of the code: calls are direct and inlinable, but compile time and binary size grow. Move heavy non-generic work into an inner plain function.

```rust
use std::any::type_name;

struct Matrix<const R: usize, const C: usize>([[i32; C]; R]);

impl<const R: usize, const C: usize> Matrix<R, C> {
    fn transpose(&self) -> Matrix<C, R> {
        Matrix(std::array::from_fn(|c| {
            std::array::from_fn(|r| self.0[r][c])
        }))
    }
}

fn name<T>(_: &T) -> &'static str {
    type_name::<T>()
}

fn main() {
    let m = Matrix([[1, 2, 3], [4, 5, 6]]);
    println!("{:?}", m.transpose().0);
    println!("{}", name(&1u8));
}
```

```text
[[1, 4], [2, 5], [3, 6]]
u8
```

> ⚠️ Check: The effect on size and build time was not measured here.

## Standard traits

| Trait | Gives |
|---|---|
| `Clone`, `Copy` | explicit and implicit copying |
| `Debug`, `Display` | output for developers and for users |
| `PartialEq`, `Eq` | `==`; `Eq` means every value equals itself |
| `PartialOrd`, `Ord` | comparison; `Ord` is a total order |
| `Hash` | a key in hash collections |
| `Default` | a default value |
| `From`, `TryFrom`, `FromStr` | conversions and parsing |
| `AsRef`, `Borrow` | viewing a value as another type |
| `Deref` | smart pointer behaviour |
| `Drop` | code run on release |
| `Iterator`, `IntoIterator`, `FromIterator` | iteration and collecting |
| `Send`, `Sync` | moving and sharing across threads |

## Interview questions

<details><summary>1. What is a default implementation?</summary>

A method body in the trait.

→ [basics](basics.en.md#traits)

</details>

<details><summary>2. Why bounds?</summary>

They permit operations on `T`.

→ [basics](basics.en.md#generics)

</details>

<details><summary>3. `impl Trait` as a return type?</summary>

A hidden concrete type.

→ [basics](basics.en.md#ways-to-write-bounds)

</details>

<details><summary>4. What makes up `&dyn Trait`?</summary>

Data and vtable pointers.

→ [advanced](advanced.en.md#dyn-trait)

</details>

<details><summary>5. Why can a `-> Self` trait not be `dyn`?</summary>

The concrete type is unknown.

→ [advanced](advanced.en.md#dyn-trait)

</details>

<details><summary>6. What to implement to get `into`?</summary>

`From`.

→ [advanced](advanced.en.md#from-and-into)

</details>

<details><summary>7. Associated type or parameter?</summary>

A type means one choice per implementation.

→ [advanced](advanced.en.md#associated-types)

</details>

<details><summary>8. What does the orphan rule forbid?</summary>

A foreign trait on a foreign type.

→ [expert](expert.en.md#the-orphan-rule)

</details>

<details><summary>9. What is monomorphization?</summary>

A code copy per set of types.

→ [expert](expert.en.md#monomorphization-and-const-generics)

</details>

<details><summary>10. `Eq` versus `PartialEq`?</summary>

It guarantees `x == x`.

→ [expert](expert.en.md#standard-traits)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Structs, enums and patterns](../../modules/03-structs-enums-and-patterns/overview.en.md)
- [Interfaces in Go](../../../golang/modules/04-interfaces/overview.en.md)
- [Generics in Go](../../../golang/modules/08-generics-and-iterators/overview.en.md)
- [C# interfaces and records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)

## Sources

- [The Book: generics and traits](https://doc.rust-lang.org/book/ch10-00-generics.html)
- [The Book: trait objects](https://doc.rust-lang.org/book/ch18-02-trait-objects.html)
- [Reference: traits](https://doc.rust-lang.org/reference/items/traits.html)
- [Reference: orphan rules](https://doc.rust-lang.org/reference/items/implementations.html#orphan-rules)
- [std::ops](https://doc.rust-lang.org/std/ops/)
- [std::convert](https://doc.rust-lang.org/std/convert/)
