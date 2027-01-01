---
title: "02 · The first module in a browser"
lang: en
track: rust-wasm
kind: module
doc: overview
slug: 02-first-module
part: 1
levels: [1, 2, 3, 4]
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# 02 · The first module in a browser

🌐 [Русский](overview.ru.md) · **English**

> A page downloads a `.wasm` like a picture and calls its functions like ordinary ones.

## In brief

The module brings a Rust function to a real page without helper libraries: building, loading, strings by hand, panic messages.

## Key ideas

- `instantiateStreaming` compiles a file while it is being downloaded.
- The server must give `application/wasm`.
- A string is UTF-8 bytes in memory: an address and a length.
- Whoever took memory agrees on who returns it.
- A `--release` build is thousands of times smaller than a debug one.

## Minimal example

`src/lib.rs`:

```rust
#[unsafe(no_mangle)]
pub extern "C" fn total(price: u32, count: u32) -> u32 {
    let full = price * count;
    if count >= 10 { full - full * 15 / 100 } else { full }
}
```

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<title>Tea shop</title>
<label>Packs: <input id="count" type="number" value="3"></label>
<p>Total: <output id="total"></output></p>

<script type="module">
  const { instance } = await WebAssembly.instantiateStreaming(fetch('shop.wasm'))
  const { total } = instance.exports

  const count = document.querySelector('#count')
  const show = () => {
    document.querySelector('#total').textContent = total(450, count.valueAsNumber) / 100
  }
  count.addEventListener('input', show)
  show()
  console.log('loaded, exports:', Object.keys(instance.exports).join(', '))
</script>
```

```text
loaded, exports: memory, total
3 packs: 13.5
10 packs: 38.25
```

## When to use it and when not

| Case | Means |
|---|---|
| one or two functions with numbers | as here, without libraries |
| strings, structures, errors | [wasm-bindgen](../../overview.en.md#roadmap) |
| a plugin for several languages | the component model |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | building, loading on a page, calling from JavaScript |
| [2. Advanced](advanced.en.md) | strings and structures by hand, a panic, the size |
| [3. Expert](expert.en.md) | ways to load, the life of an instance, the cache, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-wasm 02-first-module level 5` |
| 6. Tests | not created yet — `/learn rust-wasm 02-first-module level 6` |

## Related materials

- [The WebAssembly model](../01-wasm-model/overview.en.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [HTTP cache](../../../web-platform/modules/16-caching-and-service-workers/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)
