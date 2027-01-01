---
title: "10 · Testing and debugging: expert"
lang: en
track: rust-wasm
kind: module
doc: expert
slug: 10-testing-and-debugging
part: 3
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# 10 · Testing and debugging: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## From an address to a line

A report has an offset inside the file. DWARF debug data translate it into a line of Rust. `wasm-bindgen` usually removes them, hence a build with `--keep-debug`:

```bash

```

```text
$ wasm-tools addr2line dbg/panics_bg.wasm 0x3f11
0x3f11: expect<&(&str, u32)> /rustc/…/library/core/src/option.rs:971:21
	find_price src/lib.rs:15:73
```

This is the line with `expect`. An offset is right **only for the same file**: after `wasm-opt` or a new build addresses are different. A pair "the file of the site, the file with debug data" of one build is kept.

In Chrome and Edge the extension *C/C++ DevTools Support (DWARF)* shows Rust sources, breakpoints and variables.

## Checking a file

```bash
wasm-tools validate pkg/panics_bg.wasm && echo valid
wasm-tools strip pkg/panics_bg.wasm -o site.wasm
wc -c pkg/panics_bg.wasm site.wasm | head -2
```

```text
valid
27488 pkg/panics_bg.wasm
27210 site.wasm
```

`validate` catches a damaged file and features that a runtime does not know: `--features=-simd` checks whether the file does without SIMD. `strip` removes everything extra.

## What else to check

| What | With what |
|---|---|
| the interface for JavaScript is not broken | the `.d.ts` in the repository and a comparison in CI |
| size | the limit from [module 09](../09-size-and-performance/overview.en.md) |
| a WASI program | `runner = "wasmtime run --dir ."` and an ordinary `cargo test` |
| a plugin | a test of the host with Wasmtime |
| parsing of foreign data | `cargo fuzz` on an ordinary build |
| `unsafe` | Miri on an ordinary build |

## A CI step

```yaml
- run: cargo test
- run: cargo clippy --target wasm32-unknown-unknown -- -D warnings
- run: cargo test --target wasm32-unknown-unknown --test web
- run: cargo test --target wasm32-unknown-unknown --test dom   # chromedriver is in the image
  env: { CHROMEDRIVER: /usr/bin/chromedriver }
```

## Gotchas

- **`usize` in tests** on your computer is 64-bit, in WASM 32-bit: an overflow of `u32::MAX as usize * 2` is found only by a test on the target.
- **`std::time::Instant`** works in an ordinary test and panics in a browser.
- **WASM tests go in one thread** and share the page: clean up elements and storage after yourself.
- **`#[should_panic]`** for WASM requires support of unwinding: check an error through a `Result`.
- **`debug_assert!` and overflow checks** are off in `--release`: run tests both ways.
- **Names in a trace** are internal: an inlined function is not in it.

## Interview questions

<details>
<summary>How to test code for WASM?</summary>


The logic with ordinary tests, the border with `wasm-bindgen-test`, the path of a user with a browser.


</details>

<details>
<summary>What does `RuntimeError: unreachable` mean?</summary>


A trap went off, most often a panic.


</details>

<details>
<summary>How to see the text of a panic?</summary>


`console_error_panic_hook`.


</details>

<details>
<summary>Can one work after a panic?</summary>


Better not: the state was not cleaned up.


</details>

<details>
<summary>Why `rlib` next to `cdylib`?</summary>


For tests and other Rust crates.


</details>

<details>
<summary>What is DWARF?</summary>


A format of data tying machine code to the source.


</details>

<details>
<summary>Why does an address from a report show a wrong line?</summary>


The debug file is from another build.


</details>

<details>
<summary>How does a test in Node.js differ from a browser?</summary>


There is no DOM, storage and events.


</details>

<details>
<summary>Which mistakes does an ordinary test not see?</summary>


Translation of types, 32-bit `usize`, missing `std` functions.


</details>

<details>
<summary>How to test time?</summary>


Pass a clock as a parameter.


</details>

## Code review checklist

- There is no `JsValue`, `web_sys` or current time in the core.
- There is a test for an error that reached JavaScript.
- A panic handler is installed.
- The module is restarted after a panic.
- The file with debug data is kept together with the build.
- CI builds and checks the `wasm32` target.

## Related materials

- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [Size and speed](../09-size-and-performance/overview.en.md)
- [Tests in Rust](../../../rust/modules/07-testing/overview.en.md)
- [Miri](../../../rust-systems/modules/05-aliasing-and-miri/overview.en.md)

## Sources

- [wasm-tools](https://github.com/bytecodealliance/wasm-tools)
- [DWARF for WebAssembly](https://yurydelendik.github.io/webassembly-dwarf/)
- [Chrome: DWARF debugging](https://developer.chrome.com/blog/wasm-debugging-2020)
