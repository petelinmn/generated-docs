---
title: "03 · wasm-bindgen"
lang: ru
track: rust-wasm
kind: module
doc: overview
slug: 03-wasm-bindgen
part: 1
levels: [1, 2, 3, 4]
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# 03 · wasm-bindgen

🌐 **Русский** · [English](overview.en.md)

> Пишете `fn add(&mut self, name: &str)`, а в JavaScript появляется обычный класс с методом `add`. Переводчик между ними — `wasm-bindgen`.

## Коротко

`wasm-bindgen` создаёт код на обеих сторонах границы: строки, структуры, ошибки и функции обратного вызова проходят через неё сами.

## Ключевые идеи

- `#[wasm_bindgen]` отмечает то, что видно снаружи.
- Рядом с `.wasm` появляется `.js` и описание типов `.d.ts`.
- Структура остаётся в Rust, JavaScript держит её номер.
- `Result` превращается в исключение.
- Версия программы `wasm-bindgen` должна совпадать с версией crate.

## Минимальный пример

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

/// The cart of the shop: it lives in the memory of Rust, JavaScript holds a handle.
#[wasm_bindgen]
#[derive(Default)]
pub struct Cart {
    lines: Vec<(String, u32, u32)>,
}

#[wasm_bindgen]
impl Cart {
    #[wasm_bindgen(constructor)]
    pub fn new() -> Self {
        Self::default()
    }

    /// Adds packs of tea; the price is in kopecks.
    pub fn add(&mut self, name: &str, price: u32, count: u32) -> Result<(), JsError> {
        if count == 0 {
            return Err(JsError::new(&format!("{name}: the count is zero")));
        }
        self.lines.push((name.to_owned(), price, count));
        Ok(())
    }

    #[wasm_bindgen(getter)]
    pub fn total(&self) -> u32 {
        self.lines.iter().map(|(_, price, count)| price * count).sum()
    }

    pub fn names(&self) -> Vec<String> {
        self.lines.iter().map(|(name, ..)| name.clone()).collect()
    }

    pub fn find(&self, name: &str) -> Option<u32> {
        self.lines.iter().find(|(n, ..)| n == name).map(|(_, _, count)| *count)
    }
}
```

`main.mjs`:

```js
import { Cart } from './pkg/cart.js'

const cart = new Cart()
cart.add('сенча', 45000, 3)
cart.add('улун', 90000, 1)
console.log(cart.names(), cart.total)
console.log(cart.find('улун'), cart.find('пуэр'))

try {
  cart.add('пуэр', 30000, 0)
} catch (e) {
  console.log(e instanceof Error, e.message)
}
```

```bash
node main.mjs
```

```text
[ 'сенча', 'улун' ] 225000
1 undefined
true пуэр: the count is zero
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| Rust для браузера или Node.js | `wasm-bindgen` |
| одна функция с числами | можно без него |
| сервер, плагины, другие языки | компонентная модель |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что он делает, строки, структуры, ошибки |
| [2. Продвинутая теория](advanced.ru.md) | замыкания, serde, сборка для браузера и Node |
| [3. Экспертная теория](expert.ru.md) | что внутри, память объектов, TypeScript, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-wasm 03-wasm-bindgen level 5` |
| 6. Тесты | пока не создан — `/learn rust-wasm 03-wasm-bindgen level 6` |

## Связанные материалы

- [Первый модуль в браузере](../02-first-module/overview.ru.md)
- [Web API из Rust](../04-web-apis/overview.ru.md)
- [serde](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [JavaScript interop в Blazor](../../../blazor/modules/11-js-interop/overview.ru.md)
