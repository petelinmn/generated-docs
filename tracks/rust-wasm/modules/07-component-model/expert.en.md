---
title: "07 · The component model: expert"
lang: en
track: rust-wasm
kind: module
doc: expert
slug: 07-component-model
part: 2
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 07 · The component model: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Resources

It is a bad deal to copy a cart with a thousand lines at every call. There is `resource` for such things: a number goes outside.

`wit/cart.wit`:

```wit
package shop:cart@1.0.0;

interface carts {
  /// A handle: the contents stay inside the component.
  resource cart {
    constructor(owner: string);
    add: func(name: string, price: u32);
    total: func() -> u32;
    merge: static func(a: cart, b: cart) -> cart;
  }
}

world store {
  export carts;
}
```

`src/lib.rs`:

```rust
wit_bindgen::generate!({ world: "store" });

use exports::shop::cart::carts::{Cart, Guest, GuestCart};
use std::cell::RefCell;

struct Store;

struct MyCart { owner: String, lines: RefCell<Vec<(String, u32)>> }

impl Guest for Store { type Cart = MyCart; }

impl GuestCart for MyCart {
    fn new(owner: String) -> Self {
        Self { owner, lines: RefCell::default() }
    }
    fn add(&self, name: String, price: u32) { // always &self: several handles may exist
        self.lines.borrow_mut().push((name, price));
    }
    fn total(&self) -> u32 {
        self.lines.borrow().iter().map(|(_, price)| price).sum()
    }
    fn merge(a: Cart, b: Cart) -> Cart { // both handles are taken away from the caller
        let (a, b) = (a.into_inner::<MyCart>(), b.into_inner::<MyCart>());
        a.lines.borrow_mut().append(&mut b.lines.borrow_mut());
        Cart::new(MyCart { owner: format!("{} and {}", a.owner, b.owner), lines: a.lines.take().into() })
    }
}

impl Drop for MyCart {
    fn drop(&mut self) { println!("the cart of {} is gone", self.owner); }
}

export!(Store);
```

`main.mjs`:

```js
import { carts } from './js/store.js'

const ann = new carts.Cart('Ann')
const bob = new carts.Cart('Bob')
ann.add('sencha', 450)
bob.add('oolong', 900)
const both = carts.Cart.merge(ann, bob)
console.log(both.total())
try { ann.total() } catch (e) { console.log(e.constructor.name + ':', e.message) }
both[Symbol.dispose]()
```

```bash
cargo build -q --release --target wasm32-wasip2
npx jco transpile target/wasm32-wasip2/release/store.wasm -o js --quiet
node main.mjs
```

```text
the cart of Bob is gone
the cart of Ann is gone
1350
TypeError: Resource error: Not a valid "Cart" resource.
the cart of Ann and Bob is gone
```

- `merge` takes a `cart` by value: **ownership** went into the component, and the old number does not work any more. A `borrow<cart>` would only lend it.
- Methods get `&self`: there can be several numbers, hence the `RefCell` inside.
- Destructors ran in the component: two at merging, the third at the request of JavaScript.

This is ownership and borrowing from Rust, but at the border of languages, and the runtime checks them.

## The canonical ABI

Inside a component lies an ordinary module, which still knows only numbers. The translation is described in the **canonical ABI**:

| Type | How it is passed |
|---|---|
| numbers, `bool`, `char`, `enum` | as a number |
| `string`, `list<T>` | an address and a length |
| `record` | fields in a row |
| `variant`, `option`, `result` | the number of a branch and data |
| `resource` | a number in a table |

If there are many fields, they go through memory. The place is asked from the receiver with a function `cabi_realloc`, a string is checked to be valid UTF-8. The sender does not see the memory of the receiver: the runtime copies.

## WIT reference

| Notation | Meaning |
|---|---|
| `package name:package@1.0.0;` | a name and a version |
| `use types.{line};` | take a type from another interface |
| `include wasi:cli/imports@0.2.0;` | add someone else's `world` |
| `flags rights { read, write }` | a set of bits |
| `tuple<u32, string>` | a tuple |
| `type price = u32;` | another name |
| `own<cart>`, `borrow<cart>` | ownership, a loan |
| `async func`, `stream<T>`, `future<T>` | asynchrony (the third generation of WASI) |

## Gotchas

- **There are no generics**: `list<T>` is built in, a `page<T>` of your own cannot be described.
- **There are no recursive types**: a tree is passed as a list with numbers or as a resource.
- **An `enum` in `--invoke`** is written by its name without quotes; a string is in quotes.
- **`std` brings WASI imports** even if they are not needed: the runtime has to give them, or `no_std` is needed.
- **Re-entering is forbidden**: while a component waits for the answer of a foreign function, it cannot be called again.
- **A panic** breaks the whole instance: the caller gets a trap and not an `Err`.

## Interview questions

<details>
<summary>How does a component differ from a module?</summary>


In a description of types and a border through which memory is not seen.


</details>

<details>
<summary>What is WIT?</summary>


A language describing interfaces between components.


</details>

<details>
<summary>How does an `interface` differ from a `world`?</summary>


A set of functions and types against the full list of imports and exports.


</details>

<details>
<summary>Do components share memory?</summary>


No, data are copied.


</details>

<details>
<summary>Why `resource`?</summary>


To keep something big inside and pass a number.


</details>

<details>
<summary>What does the canonical ABI do?</summary>


Defines how types are translated into numbers and memory.


</details>

<details>
<summary>How to run a component in a browser?</summary>


Translate it with `jco`.


</details>

<details>
<summary>When is `wasm-bindgen` better?</summary>


When only JavaScript and access to the DOM are needed.


</details>

<details>
<summary>How to develop an interface?</summary>


With the version of the package, incompatible things get a new major one.


</details>

<details>
<summary>Why is a plugin in JavaScript so big?</summary>


The engine of the language is inside.


</details>

## Code review checklist

- The WIT package has a version.
- Calls are big, large data go as a resource.
- Errors are a `variant` and not a string.
- There is no panic on input data.
- The list of imports of the ready file was looked through.
- The WIT description is taken from one place.

## Related materials

- [WASI](../06-wasi/overview.en.md)
- [Embedding](../08-embedding/overview.en.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [FFI in Rust](../../../rust-systems/modules/04-ffi/overview.en.md)

## Sources

- [Canonical ABI](https://github.com/WebAssembly/component-model/blob/main/design/mvp/CanonicalABI.md)
- [WIT specification](https://github.com/WebAssembly/component-model/blob/main/design/mvp/WIT.md)
- [Crate wit-bindgen](https://github.com/bytecodealliance/wit-bindgen)
