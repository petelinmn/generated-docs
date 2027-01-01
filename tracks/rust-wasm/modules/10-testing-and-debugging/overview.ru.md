---
title: "10 · Тестирование и отладка"
lang: ru
track: rust-wasm
kind: module
doc: overview
slug: 10-testing-and-debugging
part: 3
levels: [1, 2, 3, 4]
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# 10 · Тестирование и отладка

🌐 **Русский** · [English](overview.en.md)

> «RuntimeError: unreachable» — всё, что скажет паника без подготовки. С одной строкой настройки она назовёт файл, строку и причину.

## Коротко

Модуль показывает, как проверять код для WebAssembly обычными тестами, тестами в Node.js и в браузере, и как понять ошибку по следу.

## Ключевые идеи

- Логика — в обычном Rust, проверяется `cargo test`.
- Граница с JavaScript — `#[wasm_bindgen_test]` в Node.js.
- DOM — те же тесты в браузере.
- `console_error_panic_hook` выводит текст паники.
- Имена и строки живут в отладочных данных файла.

## Минимальный пример

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

pub mod price {
    /// Plain Rust: knows nothing about a browser.
    pub fn total(price: u32, count: u32) -> Result<u32, String> {
        let full = price.checked_mul(count).ok_or("too much")?;
        Ok(if count >= 10 { full - full * 15 / 100 } else { full })
    }

    #[cfg(test)]
    mod tests {
        #[test]
        fn a_discount_begins_with_ten() {
            assert_eq!(super::total(450, 9), Ok(4050));
            assert_eq!(super::total(450, 10), Ok(3825));
            assert!(super::total(u32::MAX, 2).is_err());
        }
    }
}

/// A thin layer: only turns types.
#[wasm_bindgen]
pub fn total(price: u32, count: u32) -> Result<u32, JsError> {
    price::total(price, count).map_err(|text| JsError::new(&text))
}

#[wasm_bindgen]
pub fn names(goods: &js_sys::Array) -> Vec<String> {
    goods.iter().filter_map(|g| js_sys::Reflect::get(&g, &"name".into()).ok()?.as_string()).collect()
}
```

```bash
cargo test -q --lib
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| расчёты и проверки | обычные тесты |
| перевод типов, `Promise` | `wasm-bindgen-test` в Node.js |
| элементы, хранилище | `wasm-bindgen-test` в браузере |
| путь покупателя целиком | Playwright |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | логика отдельно, тесты в Node и браузере |
| [2. Продвинутая теория](advanced.ru.md) | сообщения о панике, имена функций, журнал |
| [3. Экспертная теория](expert.ru.md) | DWARF, проверка файла, CI, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-wasm 10-testing-and-debugging level 5` |
| 6. Тесты | пока не создан — `/learn rust-wasm 10-testing-and-debugging level 6` |

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [Тесты в Rust](../../../rust/modules/07-testing/overview.ru.md)
- [Miri](../../../rust-systems/modules/05-aliasing-and-miri/overview.ru.md)
