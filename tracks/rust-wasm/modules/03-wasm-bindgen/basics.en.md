---
title: "03 · wasm-bindgen: basics"
lang: en
track: rust-wasm
kind: module
doc: basics
slug: 03-wasm-bindgen
part: 1
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# 03 · wasm-bindgen: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the first module in a browser](../02-first-module/overview.en.md) · **Time:** ~40 min

## What this module is about

A string passed by hand took forty lines of code and a contract in comments. A shop cart is strings, a list and errors at once. By the end of the module the reader can:

- give JavaScript a structure with methods;
- return a list, "nothing there" and an error;
- build a package for Node.js and for a page.

## Model: a cloakroom

The cart stays in Rust like a coat in a cloakroom. JavaScript gets a ticket, a small object with a number inside. Every method shows the ticket. The coat is not carried out, so there is no copying.

```mermaid
flowchart LR
  J["JavaScript<br>cart = a ticket"] -->|"cart.add('sencha', …)"| G["cart.js<br>recodes the string"]
  G -->|"address, length, numbers"| R["cart_bg.wasm<br>struct Cart"]
```

`cart.js` is the very code that was written by hand in the previous module.

## Preparation

`Cargo.toml`:

```toml
[package]
name = "cart"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib", "rlib"]

[dependencies]
wasm-bindgen = "0.2.132"
```

The program is installed in **the same version** as the crate:

```bash
cargo install wasm-bindgen-cli --version 0.2.132
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/cart.wasm
ls pkg
```

```text
cart.d.ts
cart.js
cart_bg.wasm
cart_bg.wasm.d.ts
```

`cart_bg.wasm` is the Rust code, `cart.js` is the translator, `.d.ts` are types for an editor and TypeScript.

Often `wasm-pack build` is taken instead of the two commands: it does the same and adds a `package.json`.

## What turns into what

The code is in the [overview](overview.en.md). By the lines of the output:

| Rust | JavaScript |
|---|---|
| `#[wasm_bindgen(constructor)] new()` | `new Cart()` |
| `&str` | a string copied into the memory of Rust |
| `#[wasm_bindgen(getter)] total()` | `cart.total`, without brackets |
| `Vec<String>` | an array of strings |
| `Option<u32>` | a number or `undefined` |
| `Result<(), JsError>` | an ordinary call or an exception `Error` |

The description of types is made from the same code:

```bash
sed -n '/export class Cart/,/^}/p' pkg/cart.d.ts
```

```text
export class Cart {
    free(): void;
    [Symbol.dispose](): void;
    /**
     * Adds packs of tea; the price is in kopecks.
     */
    add(name: string, price: number, count: number): void;
    find(name: string): number | undefined;
    names(): string[];
    constructor();
    readonly total: number;
}
```

Comments `///` became hints in the editor.

## On a page

```bash
wasm-bindgen --target web --out-dir web target/wasm32-unknown-unknown/release/cart.wasm
```

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<ul id="lines"></ul>
<script type="module">
  import init, { Cart } from './web/cart.js'

  await init() // loads cart_bg.wasm
  const cart = new Cart()
  cart.add('sencha', 45000, 3)
  for (const name of cart.names()) {
    document.querySelector('#lines').append(Object.assign(document.createElement('li'), { textContent: name }))
  }
  console.log('total:', cart.total)
</script>
```

```text
total: 135000
on the page: sencha
```

There is one difference: `init()` has to be awaited. It downloads `cart_bg.wasm`, which lies next to `cart.js`.

## When to use

| | by hand | `wasm-bindgen` | the component model |
|---|---|---|---|
| strings, structures | yourself | ready | ready |
| the other side | any | JavaScript | any language |
| a browser | yes | yes | through translation into JavaScript |
| extra code | none | a few KB | more |

**Does not fit:** giving the whole program outside. The fewer functions at the border, the better: one `checkout(order)` instead of twenty small ones.

## Try it yourself

<details>
<summary>Call `cart.add('sencha', -1, 1)`.</summary>


A negative number becomes a huge `u32`. Checking the range is your concern.


</details>

<details>
<summary>Remove `pub` from `total`.</summary>


The build refuses: only public things can be given outside.


</details>

## Beginner mistakes

- ❌ Different versions of the program and the crate → ✅ equal ones, the message suggests the command.
- ❌ Editing `cart.js` → ✅ it is created anew.
- ❌ `panic!` for input errors → ✅ `Result<_, JsError>`.
- ❌ Forgetting `await init()` on a page → ✅ before the first call.

## Summary

- One mark, and a type is seen from the other side.
- Structures are not copied, strings are.
- Errors turn into exceptions.

**Next:** buttons, fields and requests right from Rust are in [module 04](../04-web-apis/overview.en.md).

## Related materials

- [The first module in a browser](../02-first-module/overview.en.md)
- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [serde](../../../rust/modules/14-io-and-serde/overview.en.md)
- [JavaScript interop in Blazor](../../../blazor/modules/11-js-interop/overview.en.md)

## Sources

- [The wasm-bindgen Guide](https://wasm-bindgen.github.io/wasm-bindgen/)
- [Supported types](https://wasm-bindgen.github.io/wasm-bindgen/reference/types.html)
- [Deployment targets](https://wasm-bindgen.github.io/wasm-bindgen/reference/deployment.html)
