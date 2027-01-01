---
title: "10 · Тестирование и отладка: продвинутая теория"
lang: ru
track: rust-wasm
kind: module
doc: advanced
slug: 10-testing-and-debugging
part: 3
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# 10 · Тестирование и отладка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Паника, которую можно прочесть

`Cargo.toml`:

```toml
[package]
name = "panics"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
console_error_panic_hook = "0.1.7"
wasm-bindgen = "0.2.132"

[profile.release]
debug = "line-tables-only" # line numbers in the file
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[wasm_bindgen(start)]
fn start() {
    console_error_panic_hook::set_once();
}

#[wasm_bindgen]
pub fn price_of(name: &str) -> u32 {
    find_price(name)
}

#[inline(never)]
fn find_price(name: &str) -> u32 {
    [("sencha", 450), ("oolong", 900)].iter().find(|(n, _)| *n == name).expect("the name is in the list").1
}
```

`main.mjs`:

```js
import { price_of } from './pkg/panics.js'

console.error = (text) => console.log(text.split('\n\nStack')[0]) // only the message
console.log(price_of('sencha'))
try {
  price_of('milk')
} catch (e) {
  console.log(e.name + ':', e.message)
  const frames = e.stack.split('\n').filter((l) => l.includes('wasm'))
  console.log(frames.slice(0, 20).find((l) => /find_price/.test(l))?.trim().replace(/wasm:\S+wasm-function/, 'wasm-function'))
}
console.log(price_of('oolong')) // works, but is the state still right?
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/panics.wasm
node main.mjs
```

```text
450
panicked at src/lib.rs:15:73:
the name is in the list
RuntimeError: unreachable
at panics.wasm.panics[31e8cebd890bd9ee]::find_price (wasm-function[37]:0x3f11)
900
```

- Без `set_once()` осталась бы только строка `RuntimeError: unreachable`.
- С ним в `console.error` приходят файл, строка и текст `expect`.
- В следе видно имя `find_price`: `wasm-bindgen` сохранил секцию `name`.

Последняя строка — ловушка. После паники функции ещё работают, но деструкторы не выполнились: замки заняты, изменения сделаны наполовину. Покажите сообщение и перезагрузите модуль.

## Журнал

| Crate | Что даёт |
|---|---|
| `web_sys::console::log_1` | одна запись |
| `console_log` + `log` | уровни и место в коде |
| `tracing-wasm`, `tracing-web` | отрезки на вкладке Performance |

Выводите `JsValue` целиком: консоль покажет объект, который можно раскрыть.

## Ошибки покупателей

Свой обработчик паники отправляет отчёт на сервер:

```rust
std::panic::set_hook(Box::new(|info| {
    console_error_panic_hook::hook(info);
    send_report(&info.to_string()); // navigator.sendBeacon
}));
```

Имена функций на сайте обычно удалены ради размера. Сохраните файл с отладочными данными рядом со сборкой: по смещению из отчёта найдётся строка — как, показано на [экспертном уровне](expert.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `unwrap` на данных страницы | всё приложение сломано | `Result` на границе |
| продолжать после паники | испорченное состояние | перезапуск |
| `strip` без сохранения копии | нечитаемые отчёты | хранить файл с именами |
| `sleep` в тесте | случайные падения | ждать события или `Promise` |

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [Тесты в Rust](../../../rust/modules/07-testing/overview.ru.md)
- [Miri](../../../rust-systems/modules/05-aliasing-and-miri/overview.ru.md)

## Источники

- [console_error_panic_hook](https://docs.rs/console_error_panic_hook/latest/console_error_panic_hook/)
- [Debugging, wasm-bindgen Guide](https://wasm-bindgen.github.io/wasm-bindgen/reference/cli.html)
- [Chrome: debugging WebAssembly](https://developer.chrome.com/docs/devtools/wasm)
