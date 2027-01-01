---
title: "02 · Первый модуль в браузере: продвинутая теория"
lang: ru
track: rust-wasm
kind: module
doc: advanced
slug: 02-first-module
part: 1
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# 02 · Первый модуль в браузере: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Строка туда и обратно

Строка в JavaScript — UTF-16 в памяти браузера, в Rust — UTF-8 в линейной памяти. Её перекодируют и копируют:

`src/lib.rs`:

```rust
use std::alloc::{Layout, alloc, dealloc};

/// JavaScript asks for a place where it will write its bytes.
#[unsafe(no_mangle)]
pub extern "C" fn take(size: usize) -> *mut u8 {
    let Ok(layout) = Layout::array::<u8>(size.max(1)) else { return std::ptr::null_mut() };
    unsafe { alloc(layout) } // SAFETY: the size is not zero
}

/// # Safety
/// `place` came from `take(size)` and is given back once.
#[unsafe(no_mangle)]
pub unsafe extern "C" fn give(place: *mut u8, size: usize) {
    unsafe { dealloc(place, Layout::array::<u8>(size.max(1)).unwrap()) }
}

/// Takes ownership of the text. Returns the address and the length packed into one number.
///
/// # Safety
/// `place` came from `take(size)`, all `size` bytes are written.
#[unsafe(no_mangle)]
pub unsafe extern "C" fn label(place: *mut u8, size: usize, price: u32) -> u64 {
    let bytes = unsafe { Vec::from_raw_parts(place, size, size.max(1)) };
    let name = String::from_utf8_lossy(&bytes);
    let answer = format!("{}: {}.{:02}", name.to_uppercase(), price / 100, price % 100).into_boxed_str();
    let size = answer.len() as u64;
    let place = Box::into_raw(answer) as *mut u8 as u64; // JavaScript frees it with `give`
    place << 32 | size
}
```

`label.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('target/wasm32-unknown-unknown/release/text.wasm'))
const wasm = instance.exports

export function label(name, price) {
  const bytes = new TextEncoder().encode(name) // UTF-8, as in Rust
  const place = wasm.take(bytes.length)
  new Uint8Array(wasm.memory.buffer, place, bytes.length).set(bytes)

  const packed = wasm.label(place, bytes.length, price) // the name now belongs to Rust
  const [at, size] = [Number(packed >> 32n), Number(packed & 0xffffffffn)]
  const answer = new TextDecoder().decode(new Uint8Array(wasm.memory.buffer, at, size))
  wasm.give(at, size) // the answer belongs to us: give it back
  return answer
}

console.log(label('сенча', 45000))
const before = wasm.memory.buffer.byteLength
for (let i = 0; i < 100_000; i++) label('oolong', i)
console.log('the memory has not grown:', wasm.memory.buffer.byteLength === before)
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node label.mjs
```

```text
СЕНЧА: 450.00
the memory has not grown: true
```

По шагам:

1. JavaScript просит место: `take(10)`.
2. Кладёт байты. `TextEncoder` даёт UTF-8.
3. `label` забирает это место во владение: `Vec::from_raw_parts`. Освободит Rust.
4. Ответ — новая строка. Её отдают через `Box::into_raw`: теперь она ничья.
5. JavaScript читает её и возвращает место через `give`.

Договор о владении нигде не записан в типах, только в комментариях. Ошибка — утечка или двойное освобождение **внутри** модуля. Проверка на сто тысяч вызовов показывает, что утечки нет.

`from_utf8_lossy` вместо `unchecked`: байты пришли снаружи.

Ровно этот код пишет за вас `wasm-bindgen`.

## Два ответа сразу

Функция с `extern "C"` возвращает одно число. Здесь адрес и длина упакованы в `u64`. Другие способы: оставить ответ внутри и отдать двумя функциями (см. [упражнение](exercises.ru.md)) или записать пару по адресу, который дал JavaScript.

## Сообщение о панике

`RuntimeError: unreachable` не говорит ничего. Текст паники есть, но его некуда вывести. Даём функцию:

`src/lib.rs`:

```rust
use std::panic;

#[link(wasm_import_module = "env")]
unsafe extern "C" {
    fn report(text: *const u8, size: usize);
}

#[unsafe(no_mangle)]
pub extern "C" fn start() {
    panic::set_hook(Box::new(|info| {
        let text = info.to_string();
        unsafe { report(text.as_ptr(), text.len()) } // SAFETY: the text lives during the call
    }));
}

#[unsafe(no_mangle)]
pub extern "C" fn price(index: usize) -> u32 {
    [450, 900, 300][index]
}
```

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

let memory
const env = {
  report: (at, size) => console.log('Rust says:', new TextDecoder().decode(new Uint8Array(memory.buffer, at, size))),
}
const { instance } = await WebAssembly.instantiate(
  await readFile('target/wasm32-unknown-unknown/release/shop.wasm'), { env })
memory = instance.exports.memory
instance.exports.start()

try {
  instance.exports.price(7)
} catch (e) {
  console.log(e.name + ':', e.message)
}
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node call.mjs
```

```text
Rust says: panicked at src/lib.rs:18:5:
index out of bounds: the len is 3 but the index is 7
RuntimeError: unreachable
```

Импорт попадает в объект раньше, чем известна память, поэтому `memory` заполняется после создания экземпляра.

## Размер

`Cargo.toml`:

```toml
[package]
name = "shop"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[profile.release]
opt-level = "z"     # smaller, even if slower
lto = true
codegen-units = 1
panic = "abort"
```

```bash
cargo build -q --target wasm32-unknown-unknown
cargo build -q --release --target wasm32-unknown-unknown
wc -c target/wasm32-unknown-unknown/{debug,release}/shop.wasm | head -2
wasm-opt -Oz --strip-debug --strip-producers --strip-target-features target/wasm32-unknown-unknown/release/shop.wasm -o shop.wasm && wc -c shop.wasm
```

```text
1665787 target/wasm32-unknown-unknown/debug/shop.wasm
    352 target/wasm32-unknown-unknown/release/shop.wasm
79 shop.wasm
```

- Отладочная сборка несёт `std`, имена и сведения для отладчика.
- В `release` от функции с числами почти ничего не остаётся: паники в ней нет, и обработчик выброшен.
- Как только появятся `format!` или индексы, добавятся десятки килобайтов. Подробно — в [модуле 09](../09-size-and-performance/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `name.length` вместо длины байтов | обрезанная кириллица | `bytes.length` |
| `memory.buffer` до `take` | отсоединённый буфер | после |
| `dealloc` с другим размером | испорченная куча | тот же размер |
| `CString` для передачи | ноль внутри текста | адрес и длина |

## Связанные материалы

- [Модель WebAssembly](../01-wasm-model/overview.ru.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [HTTP-кэш](../../../web-platform/modules/16-caching-and-service-workers/overview.ru.md)
- [Безопасность в браузере](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [MDN: TextEncoder](https://developer.mozilla.org/en-US/docs/Web/API/TextEncoder)
- [std::panic::set_hook](https://doc.rust-lang.org/std/panic/fn.set_hook.html)
- [Binaryen: wasm-opt](https://github.com/WebAssembly/binaryen)
