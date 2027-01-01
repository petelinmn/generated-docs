---
title: "02 · The first module in a browser: expert"
lang: en
track: rust-wasm
kind: module
doc: expert
slug: 02-first-module
part: 1
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# 02 · The first module in a browser: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~30 min

## Ways to load

`ways.html`:

```html
<!doctype html>
<meta charset="utf-8">
<script type="module">
  const time = async (name, work) => {
    const start = performance.now()
    const result = await work()
    console.log(name, performance.now() - start < 1000 ? 'ok' : 'slow')
    return result
  }
  // 1. Compiled while it is being downloaded.
  const { module } = await time('streaming', () => WebAssembly.instantiateStreaming(fetch('shop.wasm')))

  // 2. One compiled module, many instances, each with a memory of its own.
  const [a, b] = await Promise.all([WebAssembly.instantiate(module), WebAssembly.instantiate(module)])
  console.log('different memories:', a.exports.memory !== b.exports.memory)

  // 3. A wrong Content-Type: streaming refuses.
  const wrong = new Response(await (await fetch('shop.wasm')).arrayBuffer(), { headers: { 'content-type': 'text/plain' } })
  try {
    await WebAssembly.instantiateStreaming(wrong)
  } catch (e) {
    console.log(e.message)
  }
</script>
```

```text
streaming ok
different memories: true
Failed to execute 'compile' on 'WebAssembly': Incorrect response MIME type. Expected 'application/wasm'.
```

| Way | When |
|---|---|
| `instantiateStreaming(fetch(…))` | the main one: does not wait for the end of the download |
| `compileStreaming`, then `instantiate` | one module, many instances |
| `instantiate(bytes)` | the bytes are already there: Node.js, an archive |
| `new WebAssembly.Module(bytes)` | synchronously; in the main thread of Chrome only up to 8 MB |
| `import source` | a proposal, not everywhere yet |

A module can be sent to a Web Worker with `postMessage`: compiled code is not copied and not built again.

## The cache

A browser also keeps compiled code next to the file if the file was loaded by streaming and the answer allows caching. So on the server:

- a name with a fingerprint of the contents: `shop.3f9a1c.wasm`;
- `Cache-Control: public, max-age=31536000, immutable`;
- `Content-Type: application/wasm`;
- Brotli compression: code shrinks 2–3 times.

## The security policy

With a strict CSP compiling WASM is forbidden until allowed explicitly: `script-src 'self' 'wasm-unsafe-eval'`. The words `unsafe-eval` in the name are frightening, but it does not allow JavaScript from strings.

## The life of an instance

- It cannot be freed explicitly: the garbage collector returns the memory when there are no references left, neither to functions nor to `memory` nor to views.
- Linear memory does not shrink. One huge picture, and the tab holds hundreds of megabytes. The cure is a separate instance for a single heavy job.
- `static` and `thread_local!` live while the instance is alive, and every instance has its own.

## A start without main

A `cdylib` has no function `main`. Put the preparation (a panic handler, tables) into an explicit function and call it first. The format has a `start` section, but catching errors in it is awkward: the memory has not been given outside yet.

## Gotchas

- **An old page, a new `.wasm`**: the names match, the signatures do not. A fingerprint in the names of both files saves.
- **Functions with equal bodies** are merged by the linker: a trace shows someone else's name.
- **`#[unsafe(no_mangle)]` in a dependency** also gets into the exports and keeps code from being thrown away.
- **Synchronous compilation of a big file** freezes the page.
- **An answer 200 with a login page** instead of the file looks like "a wrong magic word".

## Interview questions

<details>
<summary>What is good about `instantiateStreaming`?</summary>


It compiles during the download and gets into the code cache.


</details>

<details>
<summary>Why did it refuse?</summary>


A wrong `Content-Type`.


</details>

<details>
<summary>How to pass a string?</summary>


UTF-8 into linear memory, an address and a length.


</details>

<details>
<summary>Who frees a string returned as an answer?</summary>


The one it was given to, by calling a function of the module: the allocator is there.


</details>

<details>
<summary>Why is the length taken in bytes?</summary>


`length` in JavaScript counts UTF-16 units.


</details>

<details>
<summary>How to see the text of a panic?</summary>


A handler that gives it to an imported function.


</details>

<details>
<summary>Why is the `release` file so small?</summary>


Everything unreachable from the exports was thrown away.


</details>

<details>
<summary>What is needed in the CSP?</summary>


`'wasm-unsafe-eval'`.


</details>

<details>
<summary>Can memory be returned to the system?</summary>


Only by getting rid of the instance.


</details>

<details>
<summary>How to use one module in several Workers?</summary>


Compile once and send the `Module`.


</details>

## Code review checklist

- The server gives the right type, compression and a long cache with a fingerprint.
- Input is checked before the call.
- The ownership of every buffer is described.
- A panic handler is installed.
- A loading error is shown to the user.
- Heavy compilation is not synchronous.

## Related materials

- [The WebAssembly model](../01-wasm-model/overview.en.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [HTTP cache](../../../web-platform/modules/16-caching-and-service-workers/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [V8: code caching for WebAssembly](https://v8.dev/blog/wasm-code-caching)
- [MDN: script-src, wasm-unsafe-eval](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Content-Security-Policy/script-src)
- [MDN: WebAssembly.Module](https://developer.mozilla.org/en-US/docs/WebAssembly/Reference/JavaScript_interface/Module)
