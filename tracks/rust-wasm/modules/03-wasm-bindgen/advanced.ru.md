---
title: "03 · wasm-bindgen: продвинутая теория"
lang: ru
track: rust-wasm
kind: module
doc: advanced
slug: 03-wasm-bindgen
part: 1
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# 03 · wasm-bindgen: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Функции JavaScript в Rust и целые объекты

Расчёт счёта: заказ приходит объектом, ставка налога — из функции на JavaScript, ответ — снова объект.

`Cargo.toml`:

```toml
[package]
name = "rules"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
js-sys = "0.3.109"
serde = { version = "1", features = ["derive"] }
serde-wasm-bindgen = "0.6.5"
wasm-bindgen = "0.2.132"
```

`src/lib.rs`:

```rust
use serde::{Deserialize, Serialize};
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
extern "C" {
    #[wasm_bindgen(js_namespace = console)]
    fn log(text: &str);
}

#[wasm_bindgen(module = "/js/tax.js")]
extern "C" {
    #[wasm_bindgen(catch)] // the function may throw: get a Result
    fn tax(country: &str) -> Result<f64, JsValue>;
}

#[derive(Deserialize)]
#[serde(rename_all = "camelCase")]
struct Order {
    country: String,
    price_list: Vec<u32>,
    coupon: Option<String>,
}

#[derive(Serialize)]
#[serde(rename_all = "camelCase")]
struct Bill {
    goods: u32,
    with_tax: f64,
}

/// Takes an ordinary JavaScript object and returns one.
#[wasm_bindgen]
pub fn bill(order: JsValue) -> Result<JsValue, JsValue> {
    let order: Order = serde_wasm_bindgen::from_value(order)?;
    let mut goods: u32 = order.price_list.iter().sum();
    if order.coupon.as_deref() == Some("TEA") {
        goods -= goods / 10;
    }
    let rate = tax(&order.country)?;
    log(&format!("{}: {goods} + {rate}%", order.country));
    Ok(serde_wasm_bindgen::to_value(&Bill { goods, with_tax: f64::from(goods) * (1.0 + rate / 100.0) })?)
}

/// Calls a JavaScript function for each price.
#[wasm_bindgen]
pub fn change(prices: &mut [u32], rule: &js_sys::Function) -> Result<(), JsValue> {
    for price in prices {
        let new = rule.call1(&JsValue::NULL, &JsValue::from(*price))?;
        *price = new.as_f64().ok_or("the rule must return a number")? as u32;
    }
    Ok(())
}
```

`js/tax.js`:

```js
const rates = { DE: 19, FR: 20 }

export function tax(country) {
  if (!(country in rates)) throw new Error(`no tax for ${country}`)
  return rates[country]
}
```

`main.mjs`:

```js
import { bill, change } from './pkg/rules.js'

console.log(bill({ country: 'DE', priceList: [450, 900], coupon: 'TEA' }))

for (const bad of [{ country: 'XX', priceList: [1] }, { country: 'DE', priceList: 'free' }]) {
  try { bill(bad) } catch (e) { console.log(e.message) }
}

const prices = new Uint32Array([450, 900])
change(prices, (p) => p * 2)
console.log(prices) // the array was copied in and back
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/rules.wasm
node main.mjs
```

```text
DE: 1215 + 19%
{ goods: 1215, withTax: 1445.85 }
no tax for XX
Reflect.get called on non-object
Uint32Array(2) [ 900, 1800 ]
```

**Импорт.** Блок `extern "C"` описывает чужие функции: `js_namespace` — объект, `module` — файл (путь от корня crate, файл попадёт в пакет). `catch` нужен, если функция может бросить исключение: без него оно пройдёт сквозь Rust, не вызвав деструкторов.

**Объекты.** `serde-wasm-bindgen` читает поля прямо из объекта, без JSON. `rename_all = "camelCase"` переводит имена. Сообщение о неверном типе не слишком понятное: проверяйте важное сами.

**Массивы.** `&mut [u32]` копируется внутрь и обратно. `Vec<u32>` — только внутрь, насовсем.

**Функции.** `&js_sys::Function` вызывают через `call1`. Ответ — `JsValue`, его проверяют.

## Кто освобождает

`free.mjs`:

```js
import { Cart } from './pkg/cart.js'

const cart = new Cart()
cart.add('sencha', 45000, 1)
cart.free() // the memory of Rust is returned
try {
  cart.total
} catch (e) {
  console.log('after free:', e.message)
}
{
  using short = new Cart() // freed at the end of the block
  short.add('oolong', 90000, 1)
  console.log(short.total)
}
```

```bash
node free.mjs
```

```text
after free: null pointer passed to rust
90000
```

`wasm-bindgen` просит сборщик мусора освободить забытый объект (`FinalizationRegistry`), но когда это случится — неизвестно, и случится ли вообще. Для больших данных — `free()` или `using`.

## Цели сборки

| `--target` | Для чего |
|---|---|
| `web` | страница без сборщика, нужен `init()` |
| `bundler` | Vite, webpack с поддержкой WASM |
| `nodejs` | CommonJS для Node.js |
| `deno` | Deno |
| `no-modules` | старый `<script>`, Worker без модулей |

## Асинхронность

`async fn` с пометкой возвращает `Promise`, а `JsFuture` ждёт чужой `Promise`. Примеры — в [модуле 04](../04-web-apis/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| импорт без `catch` | исключение сквозь Rust | `Result<_, JsValue>` |
| `u64` на границе | `BigInt`, не складывается с числом | `f64` или `u32` |
| `JsValue` повсюду в логике | не проверить тестом | перевести на границе |
| поле `pub name: String` | не соберётся: нет `Copy` | `getter` или `getter_with_clone` |
| структура в `&JsValue` из `serde` при миллионах записей | медленно | массивы чисел |

## Связанные материалы

- [Первый модуль в браузере](../02-first-module/overview.ru.md)
- [Web API из Rust](../04-web-apis/overview.ru.md)
- [serde](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [JavaScript interop в Blazor](../../../blazor/modules/11-js-interop/overview.ru.md)

## Источники

- [Importing functions from JS](https://wasm-bindgen.github.io/wasm-bindgen/reference/attributes/on-js-imports/index.html)
- [serde-wasm-bindgen](https://docs.rs/serde-wasm-bindgen/latest/serde_wasm_bindgen/)
- [JS snippets](https://wasm-bindgen.github.io/wasm-bindgen/reference/js-snippets.html)
