---
title: "Упражнения: 10 · Тестирование и отладка"
lang: ru
track: rust-wasm
kind: module
doc: exercises
slug: 10-testing-and-debugging
part: 3
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# Упражнения: 10 · Тестирование и отладка

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Часы распродажи

**Задача:** функция пишет, сколько осталось до конца распродажи. Проверьте её без браузера и без ожидания.

<details>
<summary>Подсказка</summary>


Откуда берётся время — параметр.


</details>

<details>
<summary>Решение</summary>


`Cargo.toml`:

```toml
[package]
name = "ex10"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib", "rlib"]

[dependencies]
wasm-bindgen = "0.2.132"
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
extern "C" {
    #[wasm_bindgen(js_namespace = Date, js_name = now)]
    fn date_now() -> f64;
}

/// Where the time comes from: a test gives its own.
pub trait Clock { fn now_ms(&self) -> f64; }

struct Browser;
impl Clock for Browser { fn now_ms(&self) -> f64 { date_now() } }

pub fn sale_ends_in(clock: &impl Clock, end_ms: f64) -> String {
    let left = ((end_ms - clock.now_ms()) / 1000.0).max(0.0) as u64;
    if left == 0 { return "the sale is over".into(); }
    format!("{}:{:02}:{:02}", left / 3600, left / 60 % 60, left % 60)
}

#[wasm_bindgen]
pub fn sale_timer(end_ms: f64) -> String { sale_ends_in(&Browser, end_ms) }

#[cfg(test)]
mod tests {
    use super::*;

    struct Stopped(f64);
    impl Clock for Stopped { fn now_ms(&self) -> f64 { self.0 } }

    #[test]
    fn counts_down_and_stops() {
        assert_eq!(sale_ends_in(&Stopped(0.0), 3_661_000.0), "1:01:01");
        assert_eq!(sale_ends_in(&Stopped(5_000.0), 5_000.0), "the sale is over");
        assert_eq!(sale_ends_in(&Stopped(9_000.0), 5_000.0), "the sale is over");
    }
}
```

```bash
cargo test -q
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s

running 0 tests

test result: ok. 0 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

`Date.now()` вызывается только в `Browser`. Тест даёт остановленные часы и проверяет, в том числе, что время не уходит в минус.


</details>

## 2. Найти строку

**Задача:** пришёл отчёт: `unreachable at shop_bg-3f2a.wasm:0x1a2b`. На сайте — файл после `wasm-opt`. Опишите, что должно быть сохранено при сборке и какие шаги сделать.

<details>
<summary>Подсказка</summary>


Адрес относится к точно этому файлу.


</details>

<details>
<summary>Решение</summary>

При сборке: `wasm-opt -Oz -g` делает файл с отладочными данными, его кладут в хранилище под хешем `3f2a`; затем `wasm-tools strip` даёт файл для сайта.

Отладочные данные лежат в отдельных секциях в конце, поэтому команды кода остаются на тех же местах. Дальше `wasm-tools addr2line shop-3f2a.debug.wasm 0x1a2b`. Проверьте однажды на нарочной панике, что строка верна.

</details>

## 3. Разделить функцию

**Задача:** эту функцию нельзя проверить без браузера. Перепишите.

```rust
#[wasm_bindgen]
pub fn checkout() -> Result<(), JsValue> {
    let count: u32 = find::<HtmlInputElement>("#count")?.value().parse().map_err(|_| "bad")?;
    let total = if count >= 10 { 450 * count * 85 / 100 } else { 450 * count };
    find::<HtmlElement>("#total")?.set_inner_text(&total.to_string());
    Ok(())
}
```

<details>
<summary>Подсказка</summary>


Три части: прочитать, посчитать, показать.


</details>

<details>
<summary>Решение</summary>

```rust
pub fn total_for(text: &str) -> Result<u32, String> {
    let count: u32 = text.trim().parse().map_err(|_| format!("not a count: {text}"))?;
    price::total(450, count)
}

#[wasm_bindgen]
pub fn checkout() -> Result<(), JsValue> {
    let total = total_for(&find::<HtmlInputElement>("#count")?.value())?;
    find::<HtmlElement>("#total")?.set_inner_text(&total.to_string());
    Ok(())
}
```

Пустое поле, буквы, переполнение и скидка проверяются обычными тестами.

</details>
