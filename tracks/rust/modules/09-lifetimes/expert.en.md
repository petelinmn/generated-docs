---
title: "09 · Lifetimes: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 09-lifetimes
part: 2
tags: [rust, lifetimes, borrowing, references]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 09 · Lifetimes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Relations, variance and HRTBs.

## Several parameters

```rust
struct Context<'s>(&'s str);

struct Reader<'c, 's: 'c> {
    context: &'c Context<'s>, // 's outlives 'c
}

impl<'c, 's> Reader<'c, 's> {
    fn text(&self) -> &'s str {
        self.context.0
    }
}

fn main() {
    let source = String::from("source");
    let text;
    {
        let context = Context(&source);
        let reader = Reader { context: &context };
        text = reader.text(); // outlives both `context` and `reader`
    }
    println!("{text}");
}
```

```text
source
```

`'s: 'c` reads "`'s` outlives `'c`".

## Variance

A longer-lived reference can be used where a shorter one is expected: `&'a T` is covariant in `'a`. But `&mut T` is invariant in `T`:

```rust
fn add<'a>(list: &mut Vec<&'a str>, item: &'a str) {
    list.push(item);
}

fn main() {
    let mut list: Vec<&'static str> = vec!["forever"];
    {
        let short = String::from("temporary");
        add(&mut list, &short);
    }
    println!("{list:?}");
}
```

```text
error[E0597]: `short` does not live long enough
  --> main.rs:9:24
   |
 6 |     let mut list: Vec<&'static str> = vec!["forever"];
   |                   ----------------- type annotation requires that `short` is borrowed for `'static`
 7 |     {
 8 |         let short = String::from("temporary");
   |             ----- binding `short` declared here
 9 |         add(&mut list, &short);
   |                        ^^^^^^ borrowed value does not live long enough
10 |     }
   |     - `short` dropped here while still borrowed
```

Otherwise a temporary string could be slipped into a list of eternal ones.

| Type | In its parameter |
|---|---|
| `&'a T` | covariant in `'a` and `T` |
| `&'a mut T` | covariant in `'a`, invariant in `T` |
| `Box<T>`, `Vec<T>` | covariant |
| `Cell<T>`, `*mut T` | invariant |
| `fn(T)` | contravariant in the argument |

> ⚠️ Check: Of the table only the `&mut` case was checked by compiling.

## Higher-ranked bounds

```rust
// `for<'x>`: the closure must work with a borrow of any lifetime.
fn apply<F>(f: F) -> usize
where
    F: for<'x> Fn(&'x str) -> &'x str,
{
    let local = String::from("  padded  ");
    f(&local).len()
}

fn trim(s: &str) -> &str {
    s.trim()
}

fn main() {
    println!("{}", apply(trim));
}
```

```text
6
```

`for<>` is usually implicit: `Fn(&str) -> &str` means the same.

## Where the checker falls short

- A self-referential struct (one field referring to another) cannot be expressed with ordinary references: use indices, `Rc`, or `Pin` with `unsafe`.
- Some correct programs are rejected, for example conditionally returning a borrow from a `&mut` and using it again afterwards.
- Graphs and trees with back references are usually built on indices into a `Vec` or on `Rc`/`Weak`.

> ⚠️ Check: These limitations were not reproduced here.

## Interview questions

<details><summary>1. Does an annotation extend a lifetime?</summary>

No, it only describes relations.

→ [basics](basics.en.md#where-the-question-comes-from)

</details>

<details><summary>2. One `'a` on two arguments means?</summary>

The result is bounded by the shorter.

→ [basics](basics.en.md#the-annotation)

</details>

<details><summary>3. When does the output get `self`'s lifetime?</summary>

With `&self` and elision.

→ [basics](basics.en.md#elision)

</details>

<details><summary>4. Why write `&'a str` in a parser method?</summary>

To not keep the parser borrowed.

→ [advanced](advanced.en.md#structs-holding-references)

</details>

<details><summary>5. Does `T: 'static` mean eternal?</summary>

No, no short-lived references inside.

→ [advanced](advanced.en.md#static)

</details>

<details><summary>6. Why does `thread::spawn` need `'static`?</summary>

The thread may outlive the function.

→ [advanced](advanced.en.md#threads)

</details>

<details><summary>7. What is `'s: 'c`?</summary>

`'s` outlives `'c`.

→ [expert](expert.en.md#several-parameters)

</details>

<details><summary>8. Why is `&mut T` invariant?</summary>

Otherwise a shorter reference could be written.

→ [expert](expert.en.md#variance)

</details>

<details><summary>9. What is `for<'x>`?</summary>

For any lifetime.

→ [expert](expert.en.md#higher-ranked-bounds)

</details>

<details><summary>10. How are graphs built?</summary>

With indices or `Rc`/`Weak`.

→ [expert](expert.en.md#where-the-checker-falls-short)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [Span and Memory in C#](../../../csharp/modules/12a-span-and-memory/overview.en.md)

## Sources

- [The Book: lifetimes](https://doc.rust-lang.org/book/ch10-03-lifetime-syntax.html)
- [Reference: lifetime elision](https://doc.rust-lang.org/reference/lifetime-elision.html)
- [Reference: subtyping and variance](https://doc.rust-lang.org/reference/subtyping.html)
- [Reference: higher-ranked trait bounds](https://doc.rust-lang.org/reference/trait-bounds.html#higher-ranked-trait-bounds)
- [Edition Guide: RPIT capture rules](https://doc.rust-lang.org/edition-guide/rust-2024/rpit-lifetime-capture.html)
- [std::thread::scope](https://doc.rust-lang.org/std/thread/fn.scope.html)
