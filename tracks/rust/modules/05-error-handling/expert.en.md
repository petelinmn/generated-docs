---
title: "05 · Error handling: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 05-error-handling
part: 1
tags: [rust, error-handling, result, thiserror, anyhow, panic]
versions: "Rust 1.100; edition 2024; thiserror 2.0.21; anyhow 1.0.105"
status: draft
updated: 2026-12-08
---

# 05 · Error handling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Panics under the hood, and error design.

## Catching panics

```rust
use std::panic;

struct Guard;

impl Drop for Guard {
    fn drop(&mut self) {
        println!("guard dropped during unwinding");
    }
}

fn main() {
    panic::set_hook(Box::new(|_| println!("hook: a panic happened")));
    let result = panic::catch_unwind(|| {
        let _g = Guard;
        panic!("bug");
    });
    println!("caught: {}", result.is_err());

    let handle = std::thread::spawn(|| panic!("in a thread"));
    println!("thread failed: {}", handle.join().is_err());
}
```

```text
hook: a panic happened
guard dropped during unwinding
caught: true
hook: a panic happened
thread failed: true
```

`catch_unwind` is not `try/catch`: it serves boundaries (thread pools, calls from C) so a panic goes no further. A panic in another thread shows up through `join`.

## panic = abort

With `panic = "abort"` in the build profile there is no unwinding: destructors do not run, a panic cannot be caught, and the binary is smaller.

```rust
struct Guard;

impl Drop for Guard {
    fn drop(&mut self) {
        println!("never printed");
    }
}

fn main() {
    std::panic::set_hook(Box::new(|_| println!("hook runs, then the process aborts")));
    let result = std::panic::catch_unwind(|| {
        let _g = Guard;
        panic!("bug");
    });
    println!("not reached: {}", result.is_err());
}
```

```text
hook runs, then the process aborts
```

| Strategy | Destructors | `catch_unwind` |
|---|---|---|
| `unwind` (default) | run | works |
| `abort` | do not run | does not help |

A panic while already unwinding from another one also aborts the process.

> ⚠️ Check: The double panic was not run here.

## Error design

- Variants match what the caller can do differently, not every internal cause.
- `#[non_exhaustive]` lets you add variants without a breaking change.
- A large error enlarges every `Result`: put big payloads in a `Box`.
- An error type should be `Send + Sync + 'static` to move between threads and into `anyhow`.
- Messages start lower-case with no trailing period: they get chained.
- `RUST_BACKTRACE=1` shows a panic's backtrace.

`?` works with `Result` and `Option` separately: mixing them in one function needs an explicit conversion (`ok_or`, `ok`).

## Interview questions

<details><summary>1. What is `Result`?</summary>

An `enum` with `Ok` and `Err`.

→ [basics](basics.en.md#result)

</details>

<details><summary>2. What does `?` do?</summary>

Unwraps success or returns the error.

→ [basics](basics.en.md#the--operator)

</details>

<details><summary>3. When to panic?</summary>

When the program's assumptions are broken.

→ [basics](basics.en.md#panic)

</details>

<details><summary>4. Why implement `From` for an error?</summary>

So `?` converts it.

→ [advanced](advanced.en.md#a-custom-error-type)

</details>

<details><summary>5. How to get the concrete type behind `Box<dyn Error>`?</summary>

`downcast_ref`.

→ [advanced](advanced.en.md#box-dyn-error)

</details>

<details><summary>6. When `thiserror`?</summary>

When callers match on variants.

→ [advanced](advanced.en.md#thiserror)

</details>

<details><summary>7. What does `context` add?</summary>

What was being done when it failed.

→ [advanced](advanced.en.md#anyhow)

</details>

<details><summary>8. What does `collect` into `Result<Vec<_>, _>` give?</summary>

All values or the first error.

→ [advanced](advanced.en.md#many-results-at-once)

</details>

<details><summary>9. What is `catch_unwind` for?</summary>

To stop a panic at a boundary.

→ [expert](expert.en.md#catching-panics)

</details>

<details><summary>10. What does `panic = "abort"` change?</summary>

No unwinding, no destructors.

→ [expert](expert.en.md#panic--abort)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Structs, enums and patterns](../../modules/03-structs-enums-and-patterns/overview.en.md)
- [Errors in Go](../../../golang/modules/05-errors/overview.en.md)
- [Exceptions in C#](../../../csharp/modules/08-exceptions/overview.en.md)

## Sources

- [The Book: error handling](https://doc.rust-lang.org/book/ch09-00-error-handling.html)
- [std::result](https://doc.rust-lang.org/std/result/)
- [std::error::Error](https://doc.rust-lang.org/std/error/trait.Error.html)
- [std::panic](https://doc.rust-lang.org/std/panic/)
- [thiserror](https://docs.rs/thiserror/2.0.21/thiserror/)
- [anyhow](https://docs.rs/anyhow/1.0.105/anyhow/)
