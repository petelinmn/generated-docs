---
title: "19 · Performance and memory: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 19-performance-and-memory
part: 3
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 19 · Performance and memory: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Settings reference, dispatch and pitfalls.

## Profile settings

| Key | `dev` | `release` | Values |
|---|---|---|---|
| `opt-level` | 0 | 3 | `0`–`3`, `"s"`, `"z"` |
| `debug` | `true` | `false` | `"none"`, `"line-tables-only"`, `"limited"`, `"full"` and numbers |
| `strip` | `"none"` | `"none"` | `"none"`, `"debuginfo"`, `"symbols"` |
| `debug-assertions` | `true` | `false` | |
| `overflow-checks` | `true` | `false` | |
| `lto` | `false` | `false` | `false`, `"thin"`, `"fat"`/`true`, `"off"` |
| `panic` | `"unwind"` | `"unwind"` | `"unwind"`, `"abort"` |
| `incremental` | `true` | `false` | |
| `codegen-units` | 256 | 16 | an integer above 0 |

`test` inherits `dev`, `bench` inherits `release`. A dependency can have its own settings: `[profile.dev.package."*"]` with `opt-level = 3` speeds up debug runs without touching your code.

`lto = false` still performs thin local LTO across the codegen units of one crate.

## The cost of abstractions

| Construct | Cost |
|---|---|
| generics, `impl Trait` | direct calls; code is copied per type, so builds and binaries grow |
| `dyn Trait` | an indirect call, usually without inlining |
| `Box`, `Vec`, `String` | a heap allocation |
| `Rc`, `Arc` | counters; atomic operations for `Arc` |
| `Mutex` | synchronization, waiting under contention |
| bounds check | a compare and branch, unless removed |

`RUSTFLAGS="-C target-cpu=native"` generates code for your own processor; such a binary may not run elsewhere. The next step is profile-guided optimization (PGO).

> ⚠️ Check: `target-cpu`, PGO and the costs in this table were not measured here.

## Pitfalls

- A benchmark without `black_box` may time an empty loop.
- `println!` in a hot loop locks stdout on every call; take `stdout().lock()` and a `BufWriter`.
- Unbuffered byte-by-byte file reading is a system call per byte.
- The default hasher resists collision attacks but is not the fastest.
- Collecting into an intermediate vector between adapters is unnecessary.
- `to_string()` and `clone()` added to calm the borrow checker add up.
- `#[inline(always)]` without measurements often makes things worse.
- `Vec` almost always beats `LinkedList` thanks to memory locality.
- `panic = "abort"` removes unwinding: destructors do not run on panic and `catch_unwind` catches nothing.

> ⚠️ Check: These points come from the `std` and Cargo documentation; they were not run here.

## Interview questions

<details><summary>1. What does `u8` overflow do in release by default?</summary>

It wraps.

→ [basics](basics.en.md#dev-and-release)

</details>

<details><summary>2. Why `with_capacity`?</summary>

To avoid repeated allocations.

→ [basics](basics.en.md#vector-growth)

</details>

<details><summary>3. Does `clear` free memory?</summary>

No.

→ [basics](basics.en.md#reusing-a-buffer)

</details>

<details><summary>4. What does `mem::take` do?</summary>

Takes the value, leaving an empty one.

→ [basics](basics.en.md#capacity)

</details>

<details><summary>5. What is a niche?</summary>

An invalid value usable for `None`.

→ [advanced](advanced.en.md#size-and-alignment)

</details>

<details><summary>6. How big is an `enum`?</summary>

At least its largest variant.

→ [advanced](advanced.en.md#large-variants)

</details>

<details><summary>7. Why `black_box`?</summary>

So the work is not optimized away.

→ [advanced](advanced.en.md#measuring)

</details>

<details><summary>8. Where are profiles configured?</summary>

In the root `Cargo.toml`.

→ [advanced](advanced.en.md#a-custom-profile)

</details>

<details><summary>9. What does `bench` inherit?</summary>

`release`.

→ [expert](expert.en.md#profile-settings)

</details>

<details><summary>10. What do generics cost?</summary>

Build time and size.

→ [expert](expert.en.md#the-cost-of-abstractions)

</details>

<details><summary>11. What does `panic = "abort"` remove?</summary>

Stack unwinding.

→ [expert](expert.en.md#pitfalls)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Collections and strings](../../modules/04-collections-and-strings/overview.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [18 · Unsafe and FFI](../../modules/18-unsafe-and-ffi/overview.en.md)
- [C# performance](../../../csharp/modules/19-performance/overview.en.md)
- [Go performance and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)

## Sources

- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Reference: type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [std::hint::black_box](https://doc.rust-lang.org/std/hint/fn.black_box.html)
- [std::alloc::GlobalAlloc](https://doc.rust-lang.org/std/alloc/trait.GlobalAlloc.html)
- [The Rust Performance Book](https://nnethercote.github.io/perf-book/)
- [rustc: codegen options](https://doc.rust-lang.org/rustc/codegen-options/index.html)
