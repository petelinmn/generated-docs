---
title: "08 · Async in traits and closures: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 08-async-traits-and-closures
part: 2
tags: [rust, async-traits, async-closures, trait-objects, send]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 08 · Async in traits and closures: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## The size of a future

A future stores everything that lives across an `await`. Nested futures lie inside the outer one:

```rust
async fn small() -> u8 {
    tokio::task::yield_now().await;
    1
}

async fn big() -> u8 {
    let buffer = [0u8; 4096];
    small().await;
    buffer[0]
}

fn main() {
    println!("small {} bytes", size_of_val(&small()));
    println!("big over 4096: {}", size_of_val(&big()) > 4096);
    println!("boxed {}", size_of_val(&Box::pin(big())));
}
```

```text
small 24 bytes
big over 4096: true
boxed 8
```

A big buffer on the "stack" of an asynchronous function is copied with it on `spawn`. Such data goes into a `Vec`, and a rare heavy branch into `Box::pin`. For the same reason a recursive `async fn` needs `Box::pin(…)` around the recursive call: otherwise the size would be infinite.

## Comparing the ways

| Notation | `dyn` | `Send` | Allocation |
|---|---|---|---|
| an `async fn` in a trait | no | not promised | no |
| `-> impl Future + Send` | no | yes | no |
| `#[async_trait]` | yes | yes, by default | yes |
| `#[async_trait(?Send)]` | yes | no | yes |
| `-> Pin<Box<dyn Future + Send + '_>>` | yes | yes | yes |
| the `trait-variant` crate | no | creates both versions of the trait | no |

`async-trait` writes the last but one line for you.

## Gotchas

- A trait method returning `impl Future` **captures** all lifetimes of the parameters. For the future not to hold a borrow it is separated with `+ use<>` or an owning parameter.
- An `Rc`, a `RefCell` borrow or a `MutexGuard` living across an `await` makes the future non-`Send`. The error appears far away, at `spawn`.
- `async-trait` hides the real signature, and error messages speak of `Pin<Box<…>>`.
- An `async fn` method can be excluded from `dyn` with the bound `where Self: Sized`: then the rest of the trait is `dyn` compatible.
- `Drop` is never asynchronous: an explicit method `close(self)` is made for cleanup.

## Interview questions

<details>
<summary>Why is a trait with an `async fn` incompatible with `dyn`?</summary>


Every implementation has a future of its own type and size, which cannot be described in a method table.


</details>

<details>
<summary>What does `async-trait` do?</summary>


Turns the method into one returning `Pin<Box<dyn Future + Send>>`.


</details>

<details>
<summary>How to demand `Send` from a trait method?</summary>


Declare `fn f() -> impl Future<Output = T> + Send`.


</details>

<details>
<summary>What does `async fn f() -> T` expand to?</summary>


To `fn f() -> impl Future<Output = T>`.


</details>

<details>
<summary>How does `async |x|` differ from `|x| async move`?</summary>


The future may borrow what the closure captured.


</details>

<details>
<summary>Why does a recursive `async fn` need a `Box`?</summary>


The future would contain itself.


</details>

<details>
<summary>When is `async-trait` not needed?</summary>


When the type is known at compile time.


</details>

<details>
<summary>What makes a future non-`Send`?</summary>


A non-`Send` value living across an `await`.


</details>

<details>
<summary>Is `async-trait` expensive?</summary>


One allocation per call; next to I/O it is unnoticeable.


</details>

<details>
<summary>How to let a closure change a variable?</summary>


The `AsyncFnMut` bound.


</details>

## Code review checklist

- `async-trait` is only where `dyn` is needed.
- A public trait promises `Send` if it will be used with `spawn`.
- No big arrays living across an `await`.
- The trait has more than one implementation, counting the test one.
- Closures use `AsyncFn`, not cloning for the sake of `async move`.

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Traits and generics (Rust)](../../../rust/modules/08-traits-and-generics/overview.en.md)
- [State and configuration (Rust web)](../../../rust-web/modules/04-state-and-configuration/overview.en.md)

## Sources

- [Reference: dyn compatibility](https://doc.rust-lang.org/reference/items/traits.html#dyn-compatibility)
- [Recursion in async](https://rust-lang.github.io/async-book/07_workarounds/04_recursion.html)
- [trait-variant](https://docs.rs/trait-variant/latest/trait_variant/)
