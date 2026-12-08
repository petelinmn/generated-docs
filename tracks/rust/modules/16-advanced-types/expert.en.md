---
title: "16 · Advanced type system: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 16-advanced-types
part: 3
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 16 · Advanced type system: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Const generics, GATs, HRTBs, never and captures in impl Trait.

## Const generics

```rust
#[derive(Debug)]
struct Matrix<const R: usize, const C: usize>([[i32; C]; R]);

impl<const R: usize, const C: usize> Matrix<R, C> {
    fn mul<const K: usize>(&self, other: &Matrix<C, K>) -> Matrix<R, K> {
        let mut out = [[0; K]; R];
        for (i, row) in out.iter_mut().enumerate() {
            for (j, cell) in row.iter_mut().enumerate() {
                *cell = (0..C).map(|x| self.0[i][x] * other.0[x][j]).sum();
            }
        }
        Matrix(out)
    }
}

fn main() {
    let row = Matrix([[1, 2]]); // 1x2
    let column = Matrix([[3], [4]]); // 2x1
    println!("{:?}", row.mul(&column));
    println!("{:?}", column.mul(&row));
}
```

```text
Matrix([[11]])
Matrix([[3, 6], [4, 8]])
```

Incompatible matrix sizes will not compile. Const parameters may be integers, `bool` and `char`.

## Generic associated types

```rust
trait Lender {
    type Item<'a>
    where
        Self: 'a;

    // Each item borrows from the lender itself, which `Iterator` cannot express.
    fn lend<'a>(&'a mut self) -> Option<Self::Item<'a>>;
}

struct Windows {
    data: Vec<u32>,
    at: usize,
}

impl Lender for Windows {
    type Item<'a> = &'a mut [u32];

    fn lend<'a>(&'a mut self) -> Option<&'a mut [u32]> {
        let start = self.at;
        self.at += 1;
        self.data.get_mut(start..start + 2)
    }
}

fn main() {
    let mut windows = Windows {
        data: vec![1, 1, 1],
        at: 0,
    };
    while let Some(pair) = windows.lend() {
        pair[1] += pair[0];
    }
    println!("{:?}", windows.data);
}
```

```text
[1, 2, 3]
```

## Higher-ranked bounds

```rust
// `for<'a>`: the closure must work with a reference of any lifetime,
// including one to a local created inside the function.
fn apply<F>(f: F) -> usize
where
    F: for<'a> Fn(&'a str) -> &'a str,
{
    let local = String::from("  padded  ");
    f(&local).len()
}

fn main() {
    println!("{}", apply(|s| s.trim()));
    println!("{}", apply(str::trim_start));
}
```

```text
6
8
```

In simple signatures `Fn(&str) -> &str` the compiler inserts `for<'a>` itself.

## Types with no values

```rust
use std::convert::Infallible;

fn always_works() -> Result<u32, Infallible> {
    Ok(1)
}

fn stop() -> ! {
    std::process::exit(0)
}

fn main() {
    let Ok(value) = always_works(); // the error case cannot exist
    println!("{value} {}", size_of::<Result<u32, Infallible>>());
    let number: u32 = if value == 1 { 5 } else { stop() }; // `!` fits any type
    println!("{number}");
}
```

```text
1 4
5
```

`!` is the type of expressions that never return. Since Rust 1.100 it can also be written as an ordinary type, and `Infallible` is an alias of it.

## What impl Trait captures

```rust
struct Registry {
    names: Vec<String>,
}

impl Registry {
    // `use<'_>`: the hidden type may borrow from self and from nothing else listed.
    fn short(&self, limit: usize) -> impl Iterator<Item = &str> + use<'_> {
        self.names
            .iter()
            .map(String::as_str)
            .filter(move |n| n.len() <= limit)
    }

    // `use<>`: borrows nothing, so it can outlive the registry.
    fn count(&self) -> impl Fn() -> usize + use<> {
        let n = self.names.len();
        move || n
    }
}

fn main() {
    let registry = Registry {
        names: vec!["ann".into(), "robert".into()],
    };
    println!("{:?}", registry.short(3).collect::<Vec<_>>());
    let count = registry.count();
    drop(registry);
    println!("{}", count());
}
```

```text
["ann"]
2
```

In edition 2024 a return-position `impl Trait` captures every lifetime in scope by default; `use<…>` narrows the list.

## Reference

| Construct | Meaning |
|---|---|
| `type Alias = …` | another name for the same type, no new checking |
| `struct New(T)` | a distinct type |
| `PhantomData<T>` | "uses `T`" without storing it |
| `T: ?Sized` | size may be unknown |
| `dyn A + Send` | an object with auto traits; two ordinary traits at once are not allowed |
| `impl Trait` in argument | an anonymous generic |
| `impl Trait` in return | one hidden type |
| `<T as Trait>::Item` | the full name of an associated item |
| `#[repr(transparent)]` | a newtype with the same ABI as its field |

| Requirement for `dyn` compatibility | Violation |
|---|---|
| the trait does not require `Self: Sized` | `trait A: Sized` |
| no generic methods | `fn f<T>(&self)` |
| `Self` is not returned by value | `fn dup(&self) -> Self` |
| there is a receiver | `fn new() -> u32` without `self` |
| no associated constants | `const N: u32;` |

Offending methods can be excluded with `where Self: Sized`.

> ⚠️ Check: The compatibility table comes from the Reference; only the generic method and the `where Self: Sized` exclusion were run.

## Pitfalls

- `type Meters = f64` does not stop you adding meters to feet.
- `impl Deref` on a newtype exposes every method of the inner type and blurs the distinction.
- `Box<dyn Trait>` with no explicit lifetime means `+ 'static`.
- `derive` on a generic type adds bounds on its parameters, even if they only appear in `PhantomData`.
- Typestate doubles the code; it pays off where a wrong order is expensive.
- State known only at run time still has to live in an `enum`.

> ⚠️ Check: These points come from the Reference and the API Guidelines; they were not run here.

## Interview questions

<details><summary>1. What does `&dyn Trait` consist of?</summary>

Data address and vtable address.

→ [basics](basics.en.md#static-and-dynamic-dispatch)

</details>

<details><summary>2. Associated type or trait parameter?</summary>

A type when there is one choice per implementation.

→ [basics](basics.en.md#associated-types)

</details>

<details><summary>3. What does the newtype cost here?</summary>

The same as its field.

→ [basics](basics.en.md#newtype)

</details>

<details><summary>4. What does the orphan rule forbid?</summary>

A foreign trait for a foreign type.

→ [basics](basics.en.md#the-orphan-rule)

</details>

<details><summary>5. Why does a generic method block `dyn`?</summary>

The table cannot be filled for it.

→ [advanced](advanced.en.md#dyn-compatibility)

</details>

<details><summary>6. Why does typestate take `self` by value?</summary>

So the old state disappears.

→ [advanced](advanced.en.md#typestate)

</details>

<details><summary>7. What does `?Sized` mean?</summary>

The size may be unknown.

→ [advanced](advanced.en.md#sized-and-sized)

</details>

<details><summary>8. What is a sealed trait?</summary>

One that cannot be implemented outside.

→ [advanced](advanced.en.md#blanket-and-sealed-implementations)

</details>

<details><summary>9. What do GATs give?</summary>

An associated type with parameters.

→ [expert](expert.en.md#generic-associated-types)

</details>

<details><summary>10. What does `for<'a>` mean?</summary>

For every lifetime.

→ [expert](expert.en.md#higher-ranked-bounds)

</details>

<details><summary>11. What does `use<>` mean?</summary>

The hidden type captures nothing.

→ [expert](expert.en.md#what-impl-trait-captures)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [09 · Lifetimes](../../modules/09-lifetimes/overview.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [C# interfaces, structs and records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)
- [C# collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)

## Sources

- [The Book: advanced features](https://doc.rust-lang.org/book/ch20-00-advanced-features.html)
- [Reference: traits and dyn compatibility](https://doc.rust-lang.org/reference/items/traits.html)
- [Reference: dynamically sized types](https://doc.rust-lang.org/reference/dynamically-sized-types.html)
- [Reference: impl Trait](https://doc.rust-lang.org/reference/types/impl-trait.html)
- [API Guidelines: sealed traits](https://rust-lang.github.io/api-guidelines/future-proofing.html)
- [std::marker::PhantomData](https://doc.rust-lang.org/std/marker/struct.PhantomData.html)
