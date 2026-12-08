---
title: "20 · Design and idioms: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 20-design-and-idioms
part: 3
tags: [rust, api-design, idioms, semver, builder]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 20 · Design and idioms: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). SemVer, common mistakes and an API checklist.

## SemVer in Cargo

What counts as incompatible is a change of the leftmost non-zero component: for `1.2.3` that is the major number, for `0.2.3` the `2`, and every `0.0.z` release is incompatible with the previous one.

| Change | Class per Cargo SemVer |
|---|---|
| add a public item | minor |
| rename or remove a public item | major |
| add a field to a struct whose fields are all public | major |
| add an `enum` variant without `non_exhaustive` | major |
| add `non_exhaustive` to a type with no private fields | major |
| add a trait item without a default | major |
| add a trait item with a default | possibly breaking |
| tighten generic bounds | major |
| loosen bounds | minor |
| add a feature or a dependency | minor |
| remove a feature | major |
| raise the minimum Rust version | possibly breaking |

Features must only add capabilities: Cargo unifies the features enabled by all users of a crate. The third-party `cargo semver-checks` can check compatibility.

> ⚠️ Check: `cargo semver-checks` was not run here.

## Clippy findings

`src/main.rs`:

```rust
fn total(values: &Vec<u32>) -> u32 {
    let mut sum = 0;
    for i in 0..values.len() {
        sum += values[i];
    }
    return sum;
}

fn main() {
    println!("{}", total(&vec![1, 2]));
}
```

```console
$ cargo clippy -q
warning: unneeded `return` statement
  |
6 |     return sum;
  |     ^^^^^^^^^^
  |
  = help: for further information visit https://rust-lang.github.io/rust-clippy/rust-1.100.0/index.html#needless_return
  = note: `#[warn(clippy::needless_return)]` on by default
help: remove `return`
  |
6 -     return sum;
6 +     sum
  |

warning: writing `&Vec` instead of `&[_]` involves a new object where a slice will do
  |
1 | fn total(values: &Vec<u32>) -> u32 {
  |                  ^^^^^^^^^
  |
  = help: for further information visit https://rust-lang.github.io/rust-clippy/rust-1.100.0/index.html#ptr_arg
  = note: `#[warn(clippy::ptr_arg)]` on by default
help: change this to
  |
1 - fn total(values: &Vec<u32>) -> u32 {
1 + fn total(values: &[u32]) -> u32 {
  |

warning: the loop variable `i` is only used to index `values`
  |
3 |     for i in 0..values.len() {
  |              ^^^^^^^^^^^^^^^
  |
note: for this index operation
  |
4 |         sum += values[i];
  |                ^^^^^^^^^
  = help: for further information visit https://rust-lang.github.io/rust-clippy/rust-1.100.0/index.html#needless_range_loop
  = note: `#[warn(clippy::needless_range_loop)]` on by default
help: consider using an iterator
  |
3 -     for i in 0..values.len() {
3 +     for <item> in &values {
  |
```

`src/main.rs`:

```rust
fn total(values: &[u32]) -> u32 {
    values.iter().sum()
}

fn main() {
    println!("{}", total(&[1, 2]));
}
```

```console
$ cargo clippy -q
$ cargo run -q
3
```

## Cloning versus restructuring

A common beginner mistake is to `clone()` a whole collection to silence the compiler:

```rust
struct Store {
    items: Vec<String>,
    log: Vec<String>,
}

impl Store {
    fn items(&self) -> &Vec<String> {
        &self.items
    }

    fn record(&mut self, entry: &str) {
        self.log.push(entry.to_string());
    }
}

fn main() {
    let mut store = Store {
        items: vec!["a".into()],
        log: vec![],
    };
    for item in store.items() {
        store.record(item);
    }
}
```

```text
error[E0502]: cannot borrow `store` as mutable because it is also borrowed as immutable
  --> main.rs:22:9
   |
21 |       for item in store.items() {
   |       -           -------------
   |       |           |
   |       |           immutable borrow occurs here
   |  _____|           immutable borrow later used here
   | |
22 | |         store.record(item);
   | |         ^^^^^^^^^^^^^^^^^^ mutable borrow occurs here
23 | |     }
   | |_____- this for loop borrows `store` immutably, preventing mutation within its body
   |
   = help: consider using an index-based loop instead, or collecting modifications into a separate collection
```

The `items(&self)` method borrows the whole struct. Borrow the fields separately:

```rust
struct Store {
    items: Vec<String>,
    log: Vec<String>,
}

fn main() {
    let mut store = Store {
        items: vec!["a".into()],
        log: vec![],
    };
    // Borrow two fields, not the whole struct twice: no clone needed.
    let Store { items, log } = &mut store;
    for item in items.iter() {
        log.push(item.clone());
    }
    println!("{:?}", store.log);
}
```

```text
["a"]
```

## Public API checklist

| Item | Why |
|---|---|
| `#[derive(Debug)]` on public types | users need to print them |
| `Clone`, `PartialEq`, `Default` where meaningful | because of the orphan rule only you can add them |
| `Send` and `Sync` not lost by accident | otherwise the type cannot be used across threads |
| `as_`, `to_`, `into_` names | cheap borrow, costly conversion, consuming |
| `iter`, `iter_mut`, `into_iter` | the expected set for a collection |
| `# Errors`, `# Panics`, `# Safety` sections | the contract in the docs |
| `#![warn(missing_docs)]` | undocumented items stand out |
| dependency types in signatures | their major version becomes yours |

## Pitfalls

- `unwrap` in a library turns a user's error into a panic.
- `Deref` used for "inheritance" confuses readers.
- Do not implement `Into` by hand: implement `From`.
- Needless lifetime parameters and `Rc` in public types are hard to remove without a major release.
- `pub` on fields freezes the representation.
- A premature trait with one implementation adds complexity for nothing.
- A `String` error type gives callers no way to tell cases apart.

> ⚠️ Check: These recommendations come from the Rust API Guidelines; they are conventions, not checkable behaviour.

## Interview questions

<details><summary>1. Why `&str` rather than `&String`?</summary>

It accepts more.

→ [basics](basics.en.md#function-parameters)

</details>

<details><summary>2. What does implementing `From` give?</summary>

`Into` for free.

→ [basics](basics.en.md#standard-conversions)

</details>

<details><summary>3. When is a builder needed?</summary>

Many optional settings or validation at build.

→ [basics](basics.en.md#builder)

</details>

<details><summary>4. How to protect an invariant?</summary>

Private fields and a constructor.

→ [basics](basics.en.md#invariants)

</details>

<details><summary>5. How does `_` differ from `_span`?</summary>

`_` does not keep the value.

→ [advanced](advanced.en.md#cleanup-through-drop)

</details>

<details><summary>6. Why `mem::take`?</summary>

To move out of `&mut` without cloning.

→ [advanced](advanced.en.md#changing-state-without-cloning)

</details>

<details><summary>7. What is `source` for?</summary>

Keeping the chain of causes.

→ [advanced](advanced.en.md#library-errors)

</details>

<details><summary>8. What does `non_exhaustive` do?</summary>

Requires `_` outside the crate.

→ [advanced](advanced.en.md#a-change-that-breaks-users)

</details>

<details><summary>9. Are `0.2` and `0.3` compatible?</summary>

No.

→ [expert](expert.en.md#semver-in-cargo)

</details>

<details><summary>10. Why must features be additive?</summary>

Cargo unifies them.

→ [expert](expert.en.md#semver-in-cargo)

</details>

<details><summary>11. What does the `into_` prefix mean?</summary>

The method consumes the value.

→ [expert](expert.en.md#public-api-checklist)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Error handling](../../modules/05-error-handling/overview.en.md)
- [06 · Modules and crates](../../modules/06-modules-and-crates/overview.en.md)
- [16 · Advanced type system](../../modules/16-advanced-types/overview.en.md)
- [Go design and idioms](../../../golang/modules/19-design-and-idioms/overview.en.md)
- [C# architecture](../../../csharp/modules/21-architecture/overview.en.md)
- [Dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)

## Sources

- [Rust API Guidelines](https://rust-lang.github.io/api-guidelines/checklist.html)
- [Cargo: SemVer compatibility](https://doc.rust-lang.org/cargo/reference/semver.html)
- [Cargo: features](https://doc.rust-lang.org/cargo/reference/features.html)
- [std::convert](https://doc.rust-lang.org/std/convert/)
- [Clippy lints](https://rust-lang.github.io/rust-clippy/stable/index.html)
- [Reference: non_exhaustive](https://doc.rust-lang.org/reference/attributes/type_system.html)
