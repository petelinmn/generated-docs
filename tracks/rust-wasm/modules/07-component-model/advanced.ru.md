---
title: "07 · Компонентная модель: продвинутая теория"
lang: ru
track: rust-wasm
kind: module
doc: advanced
slug: 07-component-model
part: 2
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 07 · Компонентная модель: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Компонент, которому нужен другой

Касса не считает скидку сама, а просит её у любого, кто умеет:

`wit/shop.wit`:

```wit
package shop:app@1.0.0;

world checkout {
  import shop:pricing/rules@1.0.0;
  export pay: func(count: u32) -> string;
}
```

Чужое описание лежит в `wit/deps/`:

`wit/deps/pricing/shop.wit`:

```wit
package shop:pricing@1.0.0;

interface rules {
  enum kind { green, black }
  record line { name: string, kind: kind, price: u32, count: u32 }
  variant refusal { empty, too-many(u32) }
  total: func(lines: list<line>) -> result<u32, refusal>;
}
```

`Cargo.toml`:

```toml
[package]
name = "checkout"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wit-bindgen = "0.64.1"
```

`src/lib.rs`:

```rust
wit_bindgen::generate!({ world: "checkout", generate_all });

use shop::pricing::rules::{self, Kind, Line, Refusal};

struct Checkout;

impl Guest for Checkout {
    fn pay(count: u32) -> String {
        let line = Line { name: "sencha".into(), kind: Kind::Green, price: 450, count };
        match rules::total(&[line]) { // a call into another component
            Ok(sum) => format!("to pay: {sum}"),
            Err(Refusal::Empty) => "the cart is empty".into(),
            Err(Refusal::TooMany(n)) => format!("{n} packs is too many"),
        }
    }
}

export!(Checkout);
```

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/checkout.wasm .
wasm-tools component wit checkout.wasm | grep "shop:"
wac plug checkout.wasm --plug discount.wasm -o shop.wasm
wasm-tools component wit shop.wasm | grep -c "shop:" || true
wasmtime run --invoke 'pay(10)' shop.wasm
```

```text
what checkout needs:
  import shop:pricing/rules@1.0.0;
package shop:pricing@1.0.0 {
after linking:
0
"to pay: 3825"
```

`wac plug` вставил один компонент в другой. В готовом файле импорта `shop:` больше нет. Без плагина касса не запустится:

```bash
wasmtime run --invoke 'pay(10)' checkout.wasm
```

```text
Error: failed to run main module `checkout.wasm`

Caused by:
    0: component imports instance `shop:pricing/rules@1.0.0`, but a matching implementation was not found in the linker
    1: instance export `total` has the wrong type
    2: function implementation is missing
```

Это видно сразу при запуске, а не при первой покупке.

## Из JavaScript

`jco` переводит компонент в модуль JavaScript:

```bash
npx jco transpile discount.wasm -o js --quiet
ls js
```

```text
discount.core.wasm
discount.d.ts
discount.js
interfaces
```

`main.mjs`:

```js
import { rules } from './js/discount.js'

console.log(rules.total([{ name: 'sencha', kind: 'green', price: 450, count: 10 }]))
try {
  rules.total([{ name: 'puer', kind: 'black', price: 300, count: 500 }])
} catch (e) {
  console.log(e.payload) // Err became an exception
}
```

```bash
node main.mjs
```

```text
3825
{ tag: 'too-many', val: 500 }
```

Запись стала объектом, `enum` — строкой, `Err` — исключением с полем `payload`. Так же работает браузер.

## Плагин на JavaScript

Тот же договор, другой язык:

`rules.js`:

```js
// The same contract, another language.
export const rules = {
  total(lines) {
    if (lines.length === 0) throw { tag: 'empty' }
    return lines.reduce((sum, l) => sum + l.price * l.count, 0) // no discounts
  },
}
```

```bash
npx jco componentize rules.js --wit ../disc07/wit --world-name plugin --disable all -o rules.wasm
wac plug checkout.wasm --plug rules.wasm -o shop.wasm
wasmtime run --invoke 'pay(10)' shop.wasm
```

```text
OK Successfully written rules.wasm.
"to pay: 4500"
79441 ../disc07/discount.wasm
11310314 rules.wasm
```

Касса не заметила разницы, но файл больше в сотню с лишним раз: внутри лежит целый движок JavaScript.

## Менять интерфейс

- Добавить новую функцию в новый `interface` — безопасно.
- Поменять поле `record` — несовместимо: увеличьте старшую версию `shop:pricing@2.0.0`.
- Компонент может отдавать обе версии сразу.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| вызов на каждую строку заказа | копирование | один вызов со списком |
| нет версии у пакета | непонятные отказы | `package shop:pricing@1.0.0` |
| `wit` скопирован в пять проектов | расходятся | общий пакет через `wkg` |
| `std::process::exit` в компоненте | останавливает всех | вернуть ошибку |

## Связанные материалы

- [WASI](../06-wasi/overview.ru.md)
- [Встраивание](../08-embedding/overview.ru.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [FFI в Rust](../../../rust-systems/modules/04-ffi/overview.ru.md)

## Источники

- [wac](https://github.com/bytecodealliance/wac)
- [jco](https://github.com/bytecodealliance/jco)
- [Composing components](https://component-model.bytecodealliance.org/composing-and-distributing/composing.html)
