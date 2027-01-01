---
title: "02 · The first module in a browser: basics"
lang: en
track: rust-wasm
kind: module
doc: basics
slug: 02-first-module
part: 1
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# 02 · The first module in a browser: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the WebAssembly model](../01-wasm-model/overview.en.md), [how a page works](../../../web-platform/modules/01-how-a-page-works/overview.en.md) · **Time:** ~35 min

## What this module is about

A buyer changes the number of packs and sees the price at once, the same one the server will compute. By the end of the module the reader can:

- build a file and put it next to a page;
- load it and tie it to an input field;
- find out why the page is silent.

## Model: a parcel with a device

The browser receives a parcel (`.wasm`), checks it and assembles a device (an instance). The device has buttons, the exports. The page itself decides when to press them.

```mermaid
sequenceDiagram
  participant P as page
  participant S as server
  participant W as instance
  P->>S: fetch shop.wasm
  S-->>P: bytes, application/wasm
  Note over P,W: compilation goes during the download
  P->>W: total(450, 10)
  W-->>P: 3825
```

## Preparation

`Cargo.toml`:

```toml
[package]
name = "shop"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]
```

The build and a copy next to the page:

```bash
cargo build -q --release --target wasm32-unknown-unknown
cp target/wasm32-unknown-unknown/release/shop.wasm .
```

`index.html` cannot be opened with a double click: with the `file://` scheme a browser does not allow `fetch`. Any local server is needed, for example:

```bash
npx serve .
```

## What happens on the page

The code is in the [overview](overview.en.md).

1. `fetch` requests the file, `instantiateStreaming` compiles it on the way.
2. `await` right in `<script type="module">` waits until it is ready. Before that there are no functions.
3. `valueAsNumber` gives a number and not a string.
4. `total` returns kopecks: integers do not lose precision, and JavaScript divides into roubles.

10 packs: 4500 minus 15% is 3825 kopecks, 38.25 on the page.

## When the page is silent

| In the console | The reason |
|---|---|
| `Incorrect response MIME type` | the server does not know `.wasm` |
| `Failed to fetch`, `CORS` | the page was opened as a file |
| `expected magic word 00 61 73 6d` | a 404 page came instead of the file |
| `function import requires a callable` | the module needs imports |
| `total is not a function` | `no_mangle` or `cdylib` was forgotten |

The Network tab shows what really came.

## When to use

- One function with numbers: a calculator, a check, a game with a ready canvas.
- The smallest file is needed.

**Does not fit:** as soon as strings and structures appear, manual code grows. It is useful to write it once for understanding: this is the [advanced theory](advanced.en.md).

## Try it yourself

<details>
<summary>Enter −1 into the field.</summary>


`u32` reads −1 as 4,294,967,295, the multiplication overflows, the price becomes senseless. Input has to be checked before the call.


</details>

<details>
<summary>Clear the field.</summary>


`valueAsNumber` becomes `NaN`, and at the border it turns into 0.


</details>

## Beginner mistakes

- ❌ Calling a function before `await` → ✅ after it is ready.
- ❌ A double click on the file → ✅ a local server.
- ❌ A debug build on a site → ✅ `--release`.
- ❌ Roubles in `f32` → ✅ kopecks in integers.

## Summary

- Three things are needed: a `.wasm`, a page and a server with the right type.
- Downloading and compiling go together.
- The console and the Network tab explain almost everything.

**Next:** strings and structures without manual work are in [module 03](../03-wasm-bindgen/overview.en.md).

## Related materials

- [The WebAssembly model](../01-wasm-model/overview.en.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [HTTP cache](../../../web-platform/modules/16-caching-and-service-workers/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [MDN: instantiateStreaming](https://developer.mozilla.org/en-US/docs/WebAssembly/Reference/JavaScript_interface/instantiateStreaming_static)
- [MDN: Loading and running WebAssembly](https://developer.mozilla.org/en-US/docs/WebAssembly/Guides/Loading_and_running)
- [Reference: linkage, cdylib](https://doc.rust-lang.org/reference/linkage.html)
