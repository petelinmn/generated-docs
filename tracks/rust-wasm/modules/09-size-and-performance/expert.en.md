---
title: "09 · Size and speed: expert"
lang: en
track: rust-wasm
kind: module
doc: expert
slug: 09-size-and-performance
part: 3
tags: [rust, webassembly, performance, binary-size, simd]
versions: "Rust 1.101, Binaryen 134"
status: draft
updated: 2027-01-01
---

# 09 · Size and speed: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## What the engine does

V8 compiles WebAssembly twice: first quickly and simply (Liftoff), then functions that are called often with optimisation (TurboFan). Therefore:

- the first call does not show the speed;
- a measurement must last longer than the warm-up;
- the code is steadier than that of JavaScript: types are known, there is no return to the slow path because of a changed type.

Every access to memory checks bounds. On 64-bit systems the engine manages without an explicit check: it reserves address space and catches a miss with hardware. Index checks of Rust itself stay, iterators help against them.

## Loading

| Technique | Why |
|---|---|
| `Content-Type: application/wasm` | `instantiateStreaming` compiles while loading |
| brotli, a file name with a hash, a long cache | the second visit without a network; the engine caches machine code too |
| `<link rel="modulepreload">`, an early `fetch` | to remove waiting |
| `import()` at the first need | not to pay on the first screen |
| splitting into two `.wasm` | rare things apart, but `std` is repeated |

## Profiling

1. The Performance tab of a browser shows WASM functions by name if the section `name` is left. Build with `debug = 1` and `wasm-bindgen --keep-debug`.
2. A mark of your own: `performance.mark` and `measure` through `web-sys`.
3. The algorithm itself: `criterion` on an ordinary build. It is faster and more exact but does not see the price of the border.

## Memory

- Linear memory only grows. One peak of 500 MB stays until the page is closed. Big work is moved into a Worker that is terminated afterwards.
- The default allocator is dlmalloc, about 6–10 KB. Small replacements save a few kilobytes at the price of speed.
- `Vec::with_capacity` is doubly useful: fewer copies and a lower peak.

## Gotchas

- **`memory.grow`** detaches all views in JavaScript.
- **`wasm-opt` on a file before `wasm-bindgen`** may remove descriptions: first `wasm-bindgen`.
- **`-O3` of `wasm-opt`** after `opt-level = "z"` makes the file bigger.
- **`u64` in a signature** is `BigInt` on the side of JavaScript: the border eats a part of the gain.
- **Strings with source paths** in `data` come from panic messages; they are shortened by `--remap-path-prefix` or `-Zlocation-detail=none` on nightly.
- **Relaxed SIMD** may give different answers on different processors.

## Interview questions

<details>
<summary>Is WASM always faster than JavaScript?</summary>


No: simple code is level, and the border costs.


</details>

<details>
<summary>What does the size consist of?</summary>


Code, data, names; often formatting and panics.


</details>

<details>
<summary>What does `wasm-opt` do?</summary>


Optimises a ready `.wasm` where LLVM did not.


</details>

<details>
<summary>Why is `format!` heavy?</summary>


It brings general printing, fractions and alignment.


</details>

<details>
<summary>Why are strings dearer than numbers?</summary>


Memory, recoding, freeing.


</details>

<details>
<summary>How to avoid a copy of an array?</summary>


Keep the data in WASM, give a view.


</details>

<details>
<summary>What is the danger of a view?</summary>


It is detached when memory grows.


</details>

<details>
<summary>What does LTO give?</summary>


Common optimisation and removal of extras across crates.


</details>

<details>
<summary>How to turn SIMD on?</summary>


`-C target-feature=+simd128`.


</details>

<details>
<summary>Can used memory be reduced?</summary>


No, only by creating an instance anew.


</details>

## Code review checklist

- The size of the compressed file is checked in CI.
- There are no calls in a loop at the border.
- The speed-up is confirmed by a measurement against good JavaScript.
- Heavy crates are justified.
- Views are not kept.
- The `.wasm` is served with the right type and compression.

## Related materials

- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [Testing and debugging](../10-testing-and-debugging/overview.en.md)
- [Threads and limits](../11-threads-and-limits/overview.en.md)
- [Systems programming in Rust](../../../rust-systems/overview.en.md)
- [Web Vitals](../../../web-platform/modules/14-web-vitals/overview.en.md)

## Sources

- [V8: code caching for WebAssembly](https://v8.dev/blog/wasm-code-caching)
- [Binaryen: optimizer](https://github.com/WebAssembly/binaryen/wiki/Optimizer-Cookbook)
- [min-sized-rust](https://github.com/johnthagen/min-sized-rust)
