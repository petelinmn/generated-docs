---
title: "09 · Size and speed: basics"
lang: en
track: rust-wasm
kind: module
doc: basics
slug: 09-size-and-performance
part: 3
tags: [rust, webassembly, performance, binary-size, simd]
versions: "Rust 1.101, Binaryen 134"
status: draft
updated: 2027-01-01
---

# 09 · Size and speed: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [wasm-bindgen](../03-wasm-bindgen/overview.en.md) · **Time:** ~35 min

## What this module is about

A buyer with a phone waits while the `.wasm` is downloaded and compiled. Every extra hundred kilobytes is a noticeable part of a second on a weak network. By the end of the module the reader can:

- see what takes space;
- set the build up;
- avoid bringing heavy things for a trifle.

## Model: a suitcase

There are not only your things in the suitcase. There are instructions for all cases (texts of panics), a camp kitchen (`format!` and printing of fractions) and a first-aid kit (the memory allocator). Build settings pack tighter, but only you can take the kitchen out.

```mermaid
flowchart LR
  R["cargo build --release"] --> L["lto, opt-level, panic"] --> B["wasm-bindgen"] --> O["wasm-opt -Oz"] --> G["gzip or brotli on the server"]
```

## Preparation

The program `wasm-opt` is a part of [Binaryen](https://github.com/WebAssembly/binaryen/releases). To search for heavy things use `cargo install twiggy`.

`Cargo.toml`:

```toml
[package]
name = "label"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[features]
small = [] # the same function without format!

[dependencies]
wasm-bindgen = "0.2.132"
```

## What weighs

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[cfg(not(feature = "small"))]
#[wasm_bindgen]
pub fn label(name: &str, price: f64) -> String {
    format!("{name}: {price:.2}")
}

#[cfg(feature = "small")]
#[wasm_bindgen]
pub fn label(name: &str, price: f64) -> String {
    let kopecks = (price * 100.0 + 0.5) as u64;
    let mut text = String::with_capacity(name.len() + 24);
    text.push_str(name);
    text.push_str(": ");
    digits(&mut text, kopecks / 100);
    text.push('.');
    text.push((b'0' + (kopecks / 10 % 10) as u8) as char);
    text.push((b'0' + (kopecks % 10) as u8) as char);
    text
}

#[cfg(feature = "small")]
fn digits(text: &mut String, n: u64) {
    if n >= 10 { digits(text, n / 10); }
    text.push((b'0' + (n % 10) as u8) as char);
}
```

The function `label` is one line of code, and the file is like this:

```bash
wasm-tools objdump named.wasm | grep -vE "types|functions|tables|memories|globals|elements"
twiggy top -n 6 named.wasm
```

```text
  imports                                |       0xa2 -      0x194 |       242 bytes | 4 count
  exports                                |      0x245 -     0x1215 |      4048 bytes | 73 count
  code                                   |     0x1240 -     0xb58a |     41802 bytes | 130 count
  data                                   |     0xb58d -     0xca53 |      5318 bytes | 2 count
  custom "__wasm_bindgen_unstable"       |     0xca6e -     0xe8a6 |      7736 bytes | 1 count
  custom "name"                          |     0xe8ae -    0x10dcf |      9505 bytes | 1 count
  custom "producers"                     |    0x10ddb -    0x10e1f |        68 bytes | 1 count
  custom "target_features"               |    0x10e32 -    0x10eb6 |       132 bytes | 1 count
 Shallow Bytes │ Shallow % │ Item
───────────────┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────
          9453 ┊    13.64% ┊ "function names" subsection
          7736 ┊    11.16% ┊ custom section '__wasm_bindgen_unstable'
          6159 ┊     8.89% ┊ core[37adf5fa73ae8b92]::num::imp::flt2dec::strategy::dragon::format_shortest
          5152 ┊     7.43% ┊ <dlmalloc[d8d1c3dc6b5c3288]::dlmalloc::Dlmalloc<dlmalloc[d8d1c3dc6b5c3288]::sys::System>>::malloc
          5084 ┊     7.34% ┊ core[37adf5fa73ae8b92]::num::imp::flt2dec::strategy::dragon::format_exact
          4840 ┊     6.98% ┊ data segment ".rodata"
         30878 ┊    44.56% ┊ ... and 250 more.
         69302 ┊   100.00% ┊ Σ [256 Total Rows]
```

The section `code` is instructions, `data` is texts of messages. Your function is not among the biggest: these are printing of fractions and the allocator. Names of functions in the section `name` are needed only for debugging.

## Settings

The table in the [overview](overview.en.md) was made with these lines added one by one:

```toml
[profile.release]
lto = true          # all crates are optimised as one
codegen-units = 1   # slower to build, better result
opt-level = "z"     # size is more important than speed
panic = "abort"     # no unwinding
```

After `wasm-bindgen`:

```bash
wasm-opt -Oz --strip-debug --strip-producers pkg/label_bg.wasm -o pkg/label_bg.wasm
```

- `panic = "abort"` changed nothing: it is already on for this target.
- `wasm-opt` and giving up `format!` gave the most.
- Do not turn on `strip = true` in the profile: it also removes the list of features of the file, which `wasm-bindgen` and `wasm-opt` need. Names are removed by `--strip-debug` at the end.

Compare `opt-level = "s"` and `"z"` on your own code: sometimes `s` is smaller.

## When to use

| Technique | What it gives | Price |
|---|---|---|
| the build profile | 10–30 % | build time |
| `wasm-opt` | 10–30 % more | a step in the build |
| without `format!` and heavy crates | several times | code of your own |
| compression on the server | 2–3 times | nothing |
| loading on demand | does not hinder the first screen | a little JavaScript |

**Does not fit:** chasing bytes on a server or in a program with Wasmtime: the file lies on a disk there.

## Try it yourself

<details>
<summary>Return `opt-level = 3`.</summary>


The file grows, and a function of one line does not become faster.


</details>

<details>
<summary>Replace `{price:.2}` with whole kopecks.</summary>


Printing of fractions leaves the file, the lighter printing of whole numbers stays.


</details>

## Beginner mistakes

- ❌ Measuring a debug build → ✅ `--release`.
- ❌ Looking only at the size on disk → ✅ at the compressed one: it travels over the network.
- ❌ Searching for extras at random → ✅ `twiggy top`.
- ❌ `regex` for one check → ✅ string methods or `RegExp` of the browser.

## Summary

- Your code is usually smaller than what it brings.
- The build is set up once, the contents are watched always.
- The compressed size matters.

**Next:** how to test all this and search for mistakes is in [module 10](../10-testing-and-debugging/overview.en.md).

## Related materials

- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [Testing and debugging](../10-testing-and-debugging/overview.en.md)
- [Threads and limits](../11-threads-and-limits/overview.en.md)
- [Systems programming in Rust](../../../rust-systems/overview.en.md)
- [Web Vitals](../../../web-platform/modules/14-web-vitals/overview.en.md)

## Sources

- [Rust and WebAssembly: shrinking .wasm size](https://rustwasm.github.io/docs/book/reference/code-size.html)
- [Cargo profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Twiggy](https://docs.rs/crate/twiggy/latest)
