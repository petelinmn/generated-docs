---
title: "01 · The WebAssembly model: expert"
lang: en
track: rust-wasm
kind: module
doc: expert
slug: 01-wasm-model
part: 1
tags: [rust, webassembly, linear-memory, wasm-imports, sandbox]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# 01 · The WebAssembly model: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## A stack machine

WASM also has a text notation, WAT. Instructions take arguments from a stack and put the answer back:

`total.wat`:

```wat
(module
  (import "shop" "discount" (func $discount (param i32) (result i32)))
  (memory (export "memory") 1)            ;; one page: 64 KB
  (data (i32.const 16) "sencha")          ;; bytes at address 16

  (func (export "total") (param $price i32) (param $count i32) (result i32)
    (local $full i32)
    local.get $price      ;; stack: price
    local.get $count      ;; stack: price count
    i32.mul               ;; stack: full
    local.set $full       ;; stack: empty
    local.get $full
    local.get $full
    local.get $count
    call $discount        ;; stack: full full percent
    i32.mul
    i32.const 100
    i32.div_u             ;; stack: full, what is taken off
    i32.sub))
```

```bash
wasm-tools parse total.wat -o total.wasm
wc -c < total.wasm
wasm-tools objdump total.wasm
```

```text
158
  types                                  |        0xa -       0x16 |        12 bytes | 2 count
  imports                                |       0x18 -       0x29 |        17 bytes | 1 count
  functions                              |       0x2b -       0x2d |         2 bytes | 1 count
  memories                               |       0x2f -       0x32 |         3 bytes | 1 count
  exports                                |       0x34 -       0x46 |        18 bytes | 2 count
  code                                   |       0x48 -       0x63 |        27 bytes | 1 count
  data                                   |       0x65 -       0x71 |        12 bytes | 1 count
  custom "name"                          |       0x78 -       0x9e |        38 bytes | 1 count
```

158 bytes for the whole module. The file is divided into **sections**:

| Section | What is in it |
|---|---|
| types | kinds of functions |
| imports, exports | the tie with the world |
| functions, code | which functions and their bodies |
| memories, data | memory and initial bytes |
| tables, elements | tables of functions: for `dyn Trait` and function pointers |
| custom | names, debugging, versions of tools |

Sections go in a fixed order, so a browser compiles functions while the file is still being downloaded.

The function `total` from Rust looks just as simple:

```bash
wasm-tools print price.wasm | sed -n '/^  (func \$total/,/^  )/p'
```

```text
  (func $total (;2;) (type 2) (param i32 i32) (result i32)
    local.get 1
    local.get 0
    i32.mul
  )
```

## A check before the start

```bash
echo '(module (func (result i32) i32.const 1 i64.const 2 i32.add))' > bad.wat
wasm-tools parse bad.wat -o bad.wasm && wasm-tools validate bad.wasm
```

```text
error: func 0 failed to validate

Caused by:
    0: type mismatch: expected i32, found i64 (at offset 0x1c)
```

**Validation** goes through the code once and watches the types on the stack. After it a jump into the middle of an instruction, spoiling a return address, reading someone else's local variable are impossible. Only memory, tables and division are left to check at work.

What it does **not** check: logic inside linear memory. A buffer overflow in C code still spoils neighbouring data of the module, but not the host.

## Why it is fast

- Types are known, nothing is guessed: the speed is steady from the first call.
- Engines compile in two passes: fast and simple, then the hot part with optimisation.
- The processor itself checks memory borders: 4 GB of addresses are reserved, and going out hits a protected page.

## Features

The format is extended by separate proposals. The target `wasm32-unknown-unknown` turns on those that have long been everywhere.

| Feature | On by default |
|---|---|
| mutable globals, sign extension, bulk memory, several results, reference types | yes |
| SIMD (`simd128`) | no: `-C target-feature=+simd128` |
| threads and atomics | no, see [module 11](../11-threads-and-limits/overview.en.md) |
| tail calls, exceptions | no |
| a garbage collector (WasmGC) | not for Rust: for Kotlin, Dart, Java |
| 64-bit memory | the target `wasm64-unknown-unknown`, without a ready `std` |

## Gotchas

- **Address 0 is ordinary memory**: reading it does not crash. Rust gives no null references, and C code errs silently.
- **The stack of Rust** lies in linear memory (1 MB) and is seen from outside. The second stack, that of the engine itself, is not.
- **4 GB** is the limit of 32-bit addresses, and browsers sometimes give less.
- **`usize` is 32 bits**: `as usize` of a `u64` cuts the high part off.
- **NaN** may differ in bits on different machines, the only uncertainty in the basic set.
- **`u128` and structures by value** in `extern "C"` are not passed the way it seems: take pointers.

## Interview questions

<details>
<summary>How does a module differ from an instance?</summary>


Code against code with memory and a state.


</details>

<details>
<summary>Which types pass through the border?</summary>


`i32`, `i64`, `f32`, `f64`, also `v128` and references; not strings.


</details>

<details>
<summary>How to pass an array?</summary>


Write it into linear memory and pass an address with a length.


</details>

<details>
<summary>Can a module read a file?</summary>


Only if it was given such a function.


</details>

<details>
<summary>What is a trap?</summary>


A stop of a call: for JavaScript it is a `RuntimeError`.


</details>

<details>
<summary>Why did a view of memory become empty?</summary>


The memory grew, the former buffer is detached.


</details>

<details>
<summary>Why did a `u32` come negative?</summary>


An `i32` has no sign of its own, JavaScript reads it as signed.


</details>

<details>
<summary>What does validation give?</summary>


A guarantee of types and jumps before the start.


</details>

<details>
<summary>Is WASM faster than JavaScript?</summary>


In computing often, but DOM calls go through JavaScript. Measure.


</details>

<details>
<summary>Can a key be hidden in it?</summary>


No, the file can be taken apart.


</details>

## Code review checklist

- Addresses and lengths from the other side are checked.
- Views of memory are created after calls.
- A `u32` is read through `>>> 0`.
- After a trap the instance is replaced.
- There are as many imports as needed.
- There are no secrets in the file.

## Related materials

- [The first module in a browser](../02-first-module/overview.en.md)
- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)
- [The border with another language](../../../rust-systems/modules/04-ffi/overview.en.md)
- [WebAssembly in Blazor](../../../blazor/modules/16-webassembly-in-depth/overview.en.md)

## Sources

- [WebAssembly: binary format](https://webassembly.github.io/spec/core/binary/modules.html)
- [WebAssembly features](https://webassembly.org/features/)
- [wasm-tools](https://github.com/bytecodealliance/wasm-tools)
