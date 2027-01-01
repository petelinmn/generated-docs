---
title: "03 · wasm-bindgen: expert"
lang: en
track: rust-wasm
kind: module
doc: expert
slug: 03-wasm-bindgen
part: 1
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# 03 · wasm-bindgen: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## What is inside

```bash
wasm-tools print pkg/cart_bg.wasm | grep -E "^  \((export|import)" | cut -c1-90
sed -n '/^    find(name)/,/^    }/p' pkg/cart.js
```

```text
  (import "./cart_bg.js" "__wbg___wbindgen_throw_5fdf39e2e70b75b3" (func $"wasm_bindgen[5f
  (import "./cart_bg.js" "__wbg_Error_02b8ce375795f720" (func $"wasm_bindgen[5f6e513666b6a
  (import "./cart_bg.js" "__wbindgen_init_externref_table" (func (;2;) (type 0)))
  (import "./cart_bg.js" "__wbindgen_generic_0000000000000001" (func $"Ref(String) -> Exte
  (export "memory" (memory 0))
  (export "__wbg_cart_free" (func $__wbg_cart_free))
  (export "cart_add" (func $"cart_add multivalue shim"))
  (export "cart_find" (func $cart_find))
  (export "cart_names" (func $"cart_names multivalue shim"))
  (export "cart_new" (func $cart_new))
  (export "cart_total" (func $cart_total))
  (export "__instance_terminated" (global 1))
  (export "__abort_handler" (global 2))
  (export "__wbindgen_externrefs" (table $__wbindgen_externrefs))
  (export "__wbindgen_malloc" (func $__wbindgen_malloc))
  (export "__wbindgen_realloc" (func $__wbindgen_realloc))
  (export "__wbindgen_free" (func $__wbindgen_free))
  (export "__externref_table_dealloc" (func $__externref_table_dealloc))
  (export "__externref_drop_slice" (func $__externref_drop_slice))
  (export "__wbindgen_start" (func 2))
    find(name) {
        const ptr0 = passStringToWasm0(name, wasm.__wbindgen_malloc, wasm.__wbindgen_realloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.cart_find(this.__wbg_ptr, ptr0, len0);
        return ret === Number.MAX_SAFE_INTEGER ? undefined : ret;
    }
```

- `cart_add`, `cart_find` are your methods, they take numbers.
- `__wbindgen_malloc`, `__wbindgen_free` are a place for strings, like `take` and `give` from the previous module.
- `__wbindgen_externrefs` is a table where JavaScript objects lie. A `JsValue` in Rust is a number in it.
- `wasm_bindgen` writes a description of types into the file, and the program reads it, creates the `.js` and removes it. That is why the versions have to match.

`Option<u32>` came back as a number: "nothing" is encoded with a value that a `u32` never has.

## A borrow across the border

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
pub struct Cart { total: u32 }

#[wasm_bindgen]
impl Cart {
    #[wasm_bindgen(constructor)]
    pub fn new() -> Self { Self { total: 450 } }

    #[wasm_bindgen(getter)]
    pub fn total(&self) -> u32 { self.total }

    /// Calls JavaScript while `self` is borrowed for changes.
    pub fn update(&mut self, rule: &js_sys::Function) {
        if let Ok(new) = rule.call0(&JsValue::NULL) {
            self.total = new.as_f64().unwrap_or(0.0) as u32;
        }
    }

    /// Takes the cart away from JavaScript.
    pub fn pay(self) -> u32 { self.total }
}
```

`main.mjs`:

```js
import { Cart } from './pkg/again.js'

const cart = new Cart()
cart.update(() => {
  try {
    return cart.total // Rust is still inside update(&mut self)
  } catch (e) {
    console.log(e.message)
    return 0
  }
})
console.log(cart.pay())
try { cart.pay() } catch (e) { console.log(e.message) }
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/again.wasm
node main.mjs
```

```text
recursive use of an object detected which would lead to unsafe aliasing in rust
0
null pointer passed to rust
```

The rule "one `&mut`" works here too but is checked **at the call**: inside the ticket there is a counter as in `RefCell`. While Rust is inside `update(&mut self)`, a callback cannot read the same cart.

`pay(self)` takes the object away: the ticket in JavaScript becomes empty.

## Reference of attributes

| Attribute | What it does |
|---|---|
| `constructor`, `getter`, `setter` | the kind of a method |
| `js_name = total`, `js_class` | another name |
| `start` | call at loading |
| `skip` | do not show a field or a method |
| `getter_with_clone` | `String`, `Vec` fields are read as copies |
| `catch`, `method`, `structural`, `extends` | description of imports |
| `typescript_custom_section`, `unchecked_param_type` | your own types in `.d.ts` |
| `inspectable` | fields are seen in `console.log` |
| `variadic` | a function with any number of arguments |

Enums without data (they become numbers) and enums of strings are supported. Generics and lifetimes in marked structures are not: JavaScript does not know which variant is needed.

## Gotchas

- **`JsValue` is not `Send`**: an object lives in one thread.
- **`Clone` of a `JsValue`** copies the reference and not the object.
- **An exception without `catch`** and a panic **do not free** memory and do not remove the mark of a borrow: the next call answers "recursive use".
- **`f64` instead of an integer**: 2.5 silently becomes 2 in a `u32`.
- **A string with an unpaired surrogate** of UTF-16 is spoiled when translated into UTF-8.
- **Returning a `Vec<Cart>`** creates a separate ticket for every element, and each has to be freed.

## Interview questions

<details>
<summary>What does `wasm-bindgen` do?</summary>


Creates code that translates types on both sides.


</details>

<details>
<summary>Where does a structure live?</summary>


In linear memory, JavaScript has a pointer.


</details>

<details>
<summary>Why do equal versions matter?</summary>


The program reads a description left by the crate; its format changes.


</details>

<details>
<summary>What is a `JsValue`?</summary>


The number of a JavaScript object in a table of references.


</details>

<details>
<summary>How does an error get into JavaScript?</summary>


`Result::Err` becomes an exception.


</details>

<details>
<summary>Who frees an object?</summary>


`free()`, `using` or, perhaps, the garbage collector.


</details>

<details>
<summary>Why "recursive use of an object"?</summary>


Entering again while the object is busy through `&mut`.


</details>

<details>
<summary>How does `--target web` differ from `bundler`?</summary>


It loads the `.wasm` itself through `init()`.


</details>

<details>
<summary>How to pass an object?</summary>


`serde-wasm-bindgen` or a typed import.


</details>

<details>
<summary>What is bad about an import without `catch`?</summary>


An exception goes past destructors.


</details>

## Code review checklist

- There are few functions at the border, and they are big.
- The logic does not know about `JsValue`.
- Imports that may throw have `catch`.
- Big objects are freed explicitly.
- A callback is not made from `&mut self`.
- Versions are fixed in `Cargo.lock` and in CI.

## Related materials

- [The first module in a browser](../02-first-module/overview.en.md)
- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [serde](../../../rust/modules/14-io-and-serde/overview.en.md)
- [JavaScript interop in Blazor](../../../blazor/modules/11-js-interop/overview.en.md)

## Sources

- [What does wasm-bindgen generate](https://wasm-bindgen.github.io/wasm-bindgen/contributing/design/index.html)
- [Attributes on exports](https://wasm-bindgen.github.io/wasm-bindgen/reference/attributes/on-rust-exports/index.html)
- [Weak references](https://wasm-bindgen.github.io/wasm-bindgen/reference/weak-references.html)
