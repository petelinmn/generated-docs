---
title: "10 · Тестирование и отладка: базовая теория"
lang: ru
track: rust-wasm
kind: module
doc: basics
slug: 10-testing-and-debugging
part: 3
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# 10 · Тестирование и отладка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [wasm-bindgen](../03-wasm-bindgen/overview.ru.md), [тесты в Rust](../../../rust/modules/07-testing/overview.ru.md) · **Время:** ~35 мин

## О чём этот модуль

Корзина выросла, и проверять её щелчками в браузере долго. А `cargo test` не умеет запускать `.wasm`. К концу модуля читатель умеет:

- разделить код так, чтобы почти всё проверялось без браузера;
- запустить тест в Node.js;
- запустить тест в настоящем браузере.

## Модель: ядро и оболочка

Ядро считает и ничего не знает о браузере. Оболочка тонкая: переводит типы и зовёт ядро. Ядро проверяют быстро и много, оболочку — несколькими тестами.

```mermaid
flowchart TB
  A["ядро: price::total<br>cargo test, миллисекунды"] --- B["оболочка: #[wasm_bindgen]<br>Node.js, секунды"] --- C["DOM<br>браузер, секунды"] --- D["вся страница<br>Playwright, дольше"]
```

## Подготовка

`Cargo.toml`:

```toml
[package]
name = "check"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib", "rlib"] # rlib: for the tests in tests/

[dependencies]
js-sys = "0.3.109"
wasm-bindgen = "0.2.132"

[dev-dependencies]
wasm-bindgen-futures = "0.4.82"
wasm-bindgen-test = "0.3.82"
```

`rlib` нужен, чтобы тесты из папки `tests/` увидели crate. Программа `wasm-bindgen-test-runner` приходит вместе с `wasm-bindgen-cli`.

`.cargo/config.toml`:

```toml
[target.wasm32-unknown-unknown]
runner = "wasm-bindgen-test-runner"
```

Теперь Cargo знает, чем запускать тесты для этой цели.

## Ядро

Код — в [обзоре](overview.ru.md). Тест `a_discount_begins_with_ten` выполняется на вашем компьютере, без WebAssembly: модуль `price` не использует ни одного типа JavaScript.

## Граница

`tests/web.rs`:

```rust
use wasm_bindgen::prelude::*;
use wasm_bindgen_test::*;

#[wasm_bindgen_test]
fn an_error_becomes_an_exception() {
    let error: JsValue = check::total(u32::MAX, 2).unwrap_err().into();
    assert_eq!(error.dyn_into::<js_sys::Error>().unwrap().message(), "too much");
}

#[wasm_bindgen_test]
fn objects_without_a_name_are_skipped() {
    let goods = js_sys::JSON::parse(r#"[{"name": "sencha"}, {"price": 1}, {"name": "puer"}]"#).unwrap();
    assert_eq!(check::names(goods.unchecked_ref()), ["sencha", "puer"]);
}

#[wasm_bindgen_test]
async fn promises_too() {
    let promise = js_sys::Promise::resolve(&JsValue::from(450));
    let value = wasm_bindgen_futures::JsFuture::from(promise).await.unwrap();
    assert_eq!(value, 450);
}
```

```bash
cargo test --target wasm32-unknown-unknown --test web
```

```text
running 3 tests
test promises_too ... ok
test objects_without_a_name_are_skipped ... ok
test an_error_becomes_an_exception ... ok

test result: ok. 3 passed; 0 failed; 0 ignored; 0 filtered out; finished in 0.01s
```

- Первый тест проверяет, что ошибка Rust стала исключением с тем же текстом.
- Второй даёт настоящий массив JavaScript, в котором у одного товара нет имени.
- Третий — `async`: тест сам ждёт `Promise`.

Обычный `#[test]` здесь не сработал бы: `js_sys` вне WebAssembly паникует.

## Браузер

`Cargo.toml`:

```toml
[package]
name = "dom"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib", "rlib"]

[dependencies]
wasm-bindgen = "0.2.132"
web-sys = { version = "0.3.109", features = ["Document", "Element", "Node", "Window"] }

[dev-dependencies]
wasm-bindgen-test = "0.3.82"
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;
use web_sys::Element;

/// A badge with a price. The text goes in as text, never as HTML.
#[wasm_bindgen]
pub fn badge(name: &str, price: u32) -> Result<Element, JsValue> {
    let document = web_sys::window().ok_or("no window")?.document().ok_or("no document")?;
    let badge = document.create_element("span")?;
    badge.set_class_name(if price == 0 { "badge free" } else { "badge" });
    badge.set_text_content(Some(&format!("{name}: {price}")));
    Ok(badge)
}
```

`tests/dom.rs`:

```rust
use wasm_bindgen_test::*;

wasm_bindgen_test_configure!(run_in_browser); // there is no `document` in Node

#[wasm_bindgen_test]
fn a_name_cannot_bring_html() {
    let badge = dom::badge("<img src=x>", 0).unwrap();
    assert_eq!(badge.child_element_count(), 0);
    assert_eq!(badge.class_name(), "badge free");
}
```

Строка `run_in_browser` отправляет тесты в браузер. Запуск:

```bash
# headless, needs a webdriver: chromedriver, msedgedriver or geckodriver
cargo test --target wasm32-unknown-unknown --test dom

# or open the address in any browser by hand
NO_HEADLESS=1 cargo test --target wasm32-unknown-unknown --test dom
```

На странице появится:

```text
Loading Wasm module...
running 1 test
test a_name_cannot_bring_html ... ok
test result: ok. 1 passed; 0 failed; 0 ignored; 0 filtered out; finished in 0.01s
```

Тест проверил важное: имя с разметкой не создало ни одного элемента.

## Когда использовать

| | `cargo test` | тест в Node.js | тест в браузере | Playwright |
|---|---|---|---|---|
| скорость | миллисекунды | секунды | секунды | десятки секунд |
| видит ошибки перевода типов | нет | да | да | да |
| видит DOM | нет | нет | да | да |
| хрупкость | нет | малая | средняя | высокая |

**Не подходит:** проверять все скидки через страницу. Одна проверка на странице, остальные — в ядре.

## Попробуйте сами

<details>
<summary>Запустите `cargo test` для `tests/web.rs` без `--target`.</summary>


Тесты с `#[wasm_bindgen_test]` на обычной системе не выполнят работу JavaScript: вызов `js_sys` запаникует.


</details>

<details>
<summary>Уберите `run_in_browser` из теста с DOM.</summary>


Тест уйдёт в Node.js, и `window()` вернёт `None`.


</details>

## Ошибки новичка

- ❌ Вся логика внутри `#[wasm_bindgen]` → ✅ обычная функция и тонкая обёртка.
- ❌ `JsError` в ядре → ✅ свой тип ошибки; `JsError` — на границе.
- ❌ Разные версии `wasm-bindgen` и программы → ✅ одинаковые.
- ❌ Только `crate-type = ["cdylib"]` → ✅ добавить `"rlib"`.

## Итоги

- Чем меньше на границе, тем проще проверять.
- Один атрибут — и тест идёт в Node.js или браузере.
- Каждый слой проверяет своё.

**Дальше:** чего в WebAssembly нет совсем и как жить без потоков — [модуль 11](../11-threads-and-limits/overview.ru.md).

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [Тесты в Rust](../../../rust/modules/07-testing/overview.ru.md)
- [Miri](../../../rust-systems/modules/05-aliasing-and-miri/overview.ru.md)

## Источники

- [Testing with wasm-bindgen-test](https://wasm-bindgen.github.io/wasm-bindgen/wasm-bindgen-test/index.html)
- [Testing in headless browsers](https://wasm-bindgen.github.io/wasm-bindgen/wasm-bindgen-test/browsers.html)
- [Crate wasm-bindgen-test](https://docs.rs/wasm-bindgen-test/latest/wasm_bindgen_test/)
