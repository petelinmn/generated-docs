---
title: "Упражнения: 09 · Размер и скорость"
lang: ru
track: rust-wasm
kind: module
doc: exercises
slug: 09-size-and-performance
part: 3
tags: [rust, webassembly, performance, binary-size, simd]
versions: "Rust 1.101, Binaryen 134"
status: draft
updated: 2027-01-01
---

# Упражнения: 09 · Размер и скорость

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Таблица цен без лишних копий

**Задача:** десять тысяч цен поднимают на процент и рисуют. Одна копия на входе, ни одной на выходе. Покажите, чем опасен быстрый путь.

<details>
<summary>Подсказка</summary>


`js_sys::Float32Array::view` — окно в память.


</details>

<details>
<summary>Решение</summary>


`Cargo.toml`:

```toml
[package]
name = "ex09"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
js-sys = "0.3.109"
wasm-bindgen = "0.2.132"
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

/// The whole work inside: one call for a table instead of a call for a cell.
#[wasm_bindgen]
pub struct Table { prices: Vec<f32> }

#[wasm_bindgen]
impl Table {
    /// Takes the array of JavaScript: one copy.
    #[wasm_bindgen(constructor)]
    pub fn new(prices: Vec<f32>) -> Self { Self { prices } }

    pub fn raise(&mut self, percent: f32) {
        for p in &mut self.prices { *p += *p * percent / 100.0; }
    }

    /// A window into the memory. Invalid after any call that may allocate.
    pub fn view(&self) -> js_sys::Float32Array {
        // SAFETY: JavaScript reads at once and does not keep it.
        unsafe { js_sys::Float32Array::view(&self.prices) }
    }
}
```

`main.mjs`:

```js
import { Table } from './pkg/ex09.js'

const table = new Table(Float32Array.of(450, 900))
table.raise(10)
const view = table.view()
console.log(view.join(' '))

new Table(new Float32Array(10_000_000)) // the memory grew
console.log('the old view has', view.length, 'numbers, a new one', table.view().length)
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/ex09.wasm
node main.mjs
```

```text
495 990
the old view has 0 numbers, a new one 2
```

После роста памяти старое окно пустое: 0 чисел. Поэтому `view()` зовут заново перед каждым чтением и не хранят.


</details>

## 2. Предел размера в CI

**Задача:** размер сайта вырос втрое за год, и никто не заметил. Напишите проверку.

<details>
<summary>Подсказка</summary>


Сжатый размер и предел в репозитории.


</details>

<details>
<summary>Решение</summary>

```bash
size=$(gzip -9 -c pkg/shop_bg.wasm | wc -c)
limit=60000
echo "compressed: $size of $limit"
[ "$size" -le "$limit" ] || { twiggy top -n 15 target/wasm32-unknown-unknown/release/shop.wasm; exit 1; }
```

Предел меняют отдельным изменением с объяснением. При неудаче сразу видно, что выросло.

</details>

## 3. Стоит ли переписывать

**Задача:** оцените три просьбы: а) ускорить список товаров, который дёргается при прокрутке; б) ускорить изменение размера фото перед отправкой; в) ускорить разбор JSON на 2 МБ.

<details>
<summary>Подсказка</summary>


Где проходит время?


</details>

<details>
<summary>Решение</summary>

а) Нет: время уходит на раскладку страницы, помогут виртуальный список и меньше элементов. б) Да: много чисел, SIMD, один вызов; плюс Worker. в) Скорее нет: `JSON.parse` написан на C++ и отдаёт готовые объекты; выигрыш возможен, если данные остаются в Rust и наружу идёт короткий итог. Сначала замер.

</details>
