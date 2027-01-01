---
title: "07 · Компонентная модель"
lang: ru
track: rust-wasm
kind: module
doc: overview
slug: 07-component-model
part: 2
levels: [1, 2, 3, 4]
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 07 · Компонентная модель

🌐 **Русский** · [English](overview.en.md)

> Плагин на Rust, приложение на JavaScript, проверка на Python — и между ними обычные строки, записи и ошибки.

## Коротко

Компонент — файл WebAssembly с описанием типов. Модуль показывает, как описать интерфейс на языке WIT, написать компонент и соединить его с другим.

## Ключевые идеи

- WIT описывает функции и типы, не зная языка.
- `wit-bindgen` превращает описание в типы Rust.
- Компонент виден снаружи без документации: описание внутри.
- `wac` соединяет компоненты в один файл.
- Память у каждого своя, данные копируются.

## Минимальный пример

`wit/shop.wit`:

```wit
package shop:pricing@1.0.0;

/// Counts the price of an order.
interface rules {
  enum kind { green, black }

  record line {
    name: string,
    kind: kind,
    price: u32,
    count: u32,
  }

  variant refusal {
    empty,
    too-many(u32),
  }

  total: func(lines: list<line>) -> result<u32, refusal>;
}

world plugin {
  export rules;
}
```

`src/lib.rs`:

```rust
wit_bindgen::generate!({ world: "plugin" }); // reads the folder wit/

use exports::shop::pricing::rules::{Guest, Kind, Line, Refusal};

struct Discount;

impl Guest for Discount {
    fn total(lines: Vec<Line>) -> Result<u32, Refusal> {
        if lines.is_empty() {
            return Err(Refusal::Empty);
        }
        if let Some(line) = lines.iter().find(|l| l.count > 100) {
            return Err(Refusal::TooMany(line.count));
        }
        Ok(lines.iter().map(|l| {
            let full = l.price * l.count;
            if l.kind == Kind::Green && l.count >= 10 { full - full * 15 / 100 } else { full }
        }).sum())
    }
}

export!(Discount);
```

```bash
wasmtime run --invoke 'total([{name: "sencha", kind: green, price: 450, count: 10}])' discount.wasm
wasmtime run --invoke 'total([])' discount.wasm
wasmtime run --invoke 'total([{name: "puer", kind: black, price: 300, count: 500}])' discount.wasm
```

```text
ok(3825)
err(empty)
err(too-many(500))
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| плагины на разных языках | компоненты |
| WASI второго поколения | компоненты |
| только браузер и JavaScript | [`wasm-bindgen`](../03-wasm-bindgen/overview.ru.md) |
| одна программа на Rust | обычный crate |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | WIT, свой компонент, вызов |
| [2. Продвинутая теория](advanced.ru.md) | импорты, связывание компонентов, другие языки |
| [3. Экспертная теория](expert.ru.md) | ресурсы, канонический ABI, версии, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-wasm 07-component-model level 5` |
| 6. Тесты | пока не создан — `/learn rust-wasm 07-component-model level 6` |

## Связанные материалы

- [WASI](../06-wasi/overview.ru.md)
- [Встраивание](../08-embedding/overview.ru.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [FFI в Rust](../../../rust-systems/modules/04-ffi/overview.ru.md)
