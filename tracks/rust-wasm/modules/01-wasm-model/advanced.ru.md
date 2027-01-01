---
title: "01 · Модель WebAssembly: продвинутая теория"
lang: ru
track: rust-wasm
kind: module
doc: advanced
slug: 01-wasm-model
part: 1
tags: [rust, webassembly, linear-memory, wasm-imports, sandbox]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# 01 · Модель WebAssembly: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Импорты

Модуль не умеет узнать время, послать запрос или прочитать файл. Он может только объявить, какие функции ему нужны:

`src/lib.rs`:

```rust
// Functions that the one who loads the module must give.
#[link(wasm_import_module = "shop")]
unsafe extern "C" {
    safe fn discount(count: u32) -> u32; // percent
    safe fn now() -> f64;
}

#[unsafe(no_mangle)]
pub extern "C" fn total(price: u64, count: u32) -> u64 {
    let full = price * u64::from(count);
    full - full * u64::from(discount(count)) / 100
}

#[unsafe(no_mangle)]
pub extern "C" fn hour() -> u32 {
    (now() / 3_600_000.0) as u32 % 24
}
```

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

const bytes = await readFile('target/wasm32-unknown-unknown/release/journal.wasm')
const module = await WebAssembly.compile(bytes)
console.log(WebAssembly.Module.imports(module))

const shop = { discount: (count) => (count >= 10 ? 15 : 0), now: () => 15 * 3_600_000 }
const { exports } = await WebAssembly.instantiate(module, { shop })
console.log(exports.total(450n, 2), exports.total(450n, 10), exports.hour()) // u64 is a BigInt

try {
  await WebAssembly.instantiate(module, { shop: { now: shop.now } })
} catch (e) {
  console.log(e.name + ': ' + e.message)
}
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node call.mjs
```

```text
[
  { module: 'shop', name: 'now', kind: 'function' },
  { module: 'shop', name: 'discount', kind: 'function' }
]
900n 3825n 15
LinkError: WebAssembly.instantiate(): Import #1 "shop" "discount": function import requires a callable
```

- Список нужного виден **до** запуска: `Module.imports`. Чужой модуль можно проверить, ничего не выполняя.
- Чего-то не дали — экземпляр не создаётся.
- `u64` приходит в JavaScript как `BigInt`.
- `safe fn` внутри `unsafe extern` — обещание, что вызов безвреден при любых аргументах.

## Числа на границе

`traps.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('price.wasm'))
const { total, sum } = instance.exports

console.log(total('450', 2.9)) // JavaScript converts arguments to i32
console.log(total(3_000_000_000, 1)) // u32 comes back as a signed number
console.log(total(3_000_000_000, 1) >>> 0) // the cure

try {
  sum(101) // out of the array: a panic in Rust
} catch (e) {
  console.log(e.name + ': ' + e.message)
}
console.log(total(450, 3)) // the instance is still alive
```

```bash
node traps.mjs
```

```text
900
-1294967296
3000000000
RuntimeError: unreachable
1350
```

| Rust | WASM | JavaScript |
|---|---|---|
| `i32`, `u32`, `bool`, `char`, указатель, `usize` | `i32` | число **со знаком** |
| `i64`, `u64` | `i64` | `BigInt` |
| `f32`, `f64` | `f32`, `f64` | число |
| структура, `&str`, `Vec` | адрес и длина | — |

- Дробь `2.9` молча стала двойкой.
- `u32` больше 2³¹ вернулся отрицательным. `>>> 0` возвращает его как беззнаковый. `wasm-bindgen` делает это сам.

## Ловушки

Паника в Rust заканчивается командой `unreachable`, и это **ловушка** (trap). Другие ловушки: выход за пределы памяти, деление на ноль, переполнение стека.

После ловушки экземпляр **жив**: последняя строка это показывает. Но функция прервана посередине, и данные могли остаться наполовину изменёнными. Деструкторы не сработали. Надёжно — создать новый экземпляр.

## Память растёт

`src/lib.rs`:

```rust
use std::{cell::RefCell, collections::HashMap};

thread_local! { // the module has one thread: an ordinary way to keep a state
    static ORDERS: RefCell<HashMap<u32, Vec<u8>>> = RefCell::default();
}

/// Takes `size` bytes of memory for an order.
#[unsafe(no_mangle)]
pub extern "C" fn keep(id: u32, size: usize) -> *mut u8 {
    ORDERS.with_borrow_mut(|orders| {
        let note = orders.entry(id).or_default();
        note.resize(size, b'.');
        note.as_mut_ptr()
    })
}
```

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('target/wasm32-unknown-unknown/release/grow.wasm'))
const { keep, memory } = instance.exports

const pages = () => memory.buffer.byteLength / 65536
const address = keep(1, 10) // first the call, then `memory.buffer`
const view = new Uint8Array(memory.buffer, address, 10)
console.log(pages(), 'pages, the view has', view.length, 'bytes')

keep(2, 10_000_000) // the memory has to grow
console.log(pages() > 150, 'the old view has', view.length, 'bytes')
console.log(new TextDecoder().decode(new Uint8Array(memory.buffer, address, 10))) // a new view
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node call.mjs
```

```text
18 pages, the view has 10 bytes
true the old view has 0 bytes
..........
```

Память растёт страницами по 64 КБ и обратно не уменьшается. При росте прежний `ArrayBuffer` **отсоединяется**: длина старых видов становится нулём.

Отсюда порядок: сначала вызов, который может просить память, потом `memory.buffer`. Запись в одну строку `new Uint8Array(memory.buffer, keep(1, 10), 10)` упадёт: `memory.buffer` прочитан раньше, чем память выросла.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| хранить вид между вызовами | нулевая длина | создавать заново |
| читать `u32` как есть | отрицательное число | `>>> 0` |
| пользоваться экземпляром после ловушки | испорченное состояние | новый экземпляр |
| доверять длине от другой стороны | чтение чужих данных модуля | проверять срезом |

## Связанные материалы

- [Первый модуль в браузере](../02-first-module/overview.ru.md)
- [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md)
- [Граница с другим языком](../../../rust-systems/modules/04-ffi/overview.ru.md)
- [WebAssembly в Blazor](../../../blazor/modules/16-webassembly-in-depth/overview.ru.md)

## Источники

- [MDN: WebAssembly.Memory](https://developer.mozilla.org/en-US/docs/WebAssembly/Reference/JavaScript_interface/Memory)
- [MDN: exported functions](https://developer.mozilla.org/en-US/docs/WebAssembly/Guides/Exported_functions)
- [Reference: link attribute, wasm_import_module](https://doc.rust-lang.org/reference/items/external-blocks.html#the-wasm_import_module-key)
