---
title: "09 · Size and speed"
lang: en
track: rust-wasm
kind: module
doc: overview
slug: 09-size-and-performance
part: 3
levels: [1, 2, 3, 4]
tags: [rust, webassembly, performance, binary-size, simd]
versions: "Rust 1.101, Binaryen 134"
status: draft
updated: 2027-01-01
---

# 09 · Size and speed

🌐 [Русский](overview.ru.md) · **English**

> 50 kilobytes for one line "tea: price", and 14 after five settings and giving up `format!`.

## In brief

The module shows what the size of a `.wasm` consists of, how to reduce it and when Rust code is really faster than JavaScript.

## Key ideas

- First measure, then change.
- Size: `opt-level`, `lto`, `panic`, then `wasm-opt`.
- `format!` and a panic with text weigh more than your logic.
- A call with numbers is cheap, strings and small calls are not.
- The gain comes from big computing inside, 64-bit numbers and SIMD.

## Minimal example

```bash

```

```text
                                               bytes    gzip
release                                        50234   19728
+ lto, codegen-units = 1                       46348   18134
+ opt-level = z                                41233   17204
+ panic = "abort"                              41233   17204
+ wasm-opt -Oz --strip-debug                   31900   15103
+ without format!                              13775    6278
```

Every line adds one setting to the previous ones.

## When to use it and when not

| Case | What to do |
|---|---|
| a page for buyers | reduce, compress, load on demand |
| computing on a server | `opt-level = 3`, size does not matter |
| working with the DOM | Rust does not speed it up |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what the size consists of, build settings |
| [2. Advanced](advanced.en.md) | the cost of the boundary, measuring, SIMD |
| [3. Expert](expert.en.md) | a comparison with JavaScript, profiling, loading, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-wasm 09-size-and-performance level 5` |
| 6. Tests | not created yet — `/learn rust-wasm 09-size-and-performance level 6` |

## Related materials

- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [Testing and debugging](../10-testing-and-debugging/overview.en.md)
- [Threads and limits](../11-threads-and-limits/overview.en.md)
- [Systems programming in Rust](../../../rust-systems/overview.en.md)
- [Web Vitals](../../../web-platform/modules/14-web-vitals/overview.en.md)
