---
title: "Упражнения: 01 · Модель WebAssembly"
lang: ru
track: rust-wasm
kind: module
doc: exercises
slug: 01-wasm-model
part: 1
tags: [rust, webassembly, linear-memory, wasm-imports, sandbox]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# Упражнения: 01 · Модель WebAssembly

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Скидка на весь прайс-лист

**Задача:** JavaScript даёт массив цен и процент, модуль меняет цены на месте. Неверные данные не должны ронять экземпляр.

<details>
<summary>Подсказка</summary>


Отдельно сообщите JavaScript, сколько мест есть.


</details>

<details>
<summary>Решение</summary>


`src/lib.rs`:

```rust
/// 256 pairs "name length, price" would be too much: the exercise keeps only prices.
static mut CELLS: [u32; 256] = [0; 256];

#[unsafe(no_mangle)]
pub extern "C" fn cells() -> *mut u32 {
    &raw mut CELLS as *mut u32
}

#[unsafe(no_mangle)]
pub extern "C" fn capacity() -> usize {
    256
}

/// Takes a discount off each price in place. Returns false instead of a trap.
#[unsafe(no_mangle)]
pub extern "C" fn apply(count: usize, percent: u32) -> bool {
    // SAFETY: one thread, JavaScript does not touch the memory during the call.
    let cells = unsafe { &mut *(&raw mut CELLS) };
    let Some(cells) = cells.get_mut(..count).filter(|_| percent <= 100) else { return false };
    for price in cells {
        *price -= *price * percent / 100;
    }
    true
}
```

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('target/wasm32-unknown-unknown/release/ex01.wasm'))
const { cells, capacity, apply, memory } = instance.exports

function discount(prices, percent) {
  if (prices.length > capacity()) throw new RangeError('too many prices')
  const view = new Uint32Array(memory.buffer, cells(), prices.length)
  view.set(prices)
  if (!apply(prices.length, percent)) throw new RangeError('bad discount')
  return [...view] // a copy: the view would change at the next call
}

console.log(discount([450, 900, 300], 10))
try { discount([450], 101) } catch (e) { console.log(e.message) }
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node call.mjs
```

```text
[ 405, 810, 270 ]
bad discount
```

Граница — место для проверок: длина и процент приходят от кода, который Rust не контролирует. `get_mut(..count)` возвращает `None` вместо паники.


</details>

## 2. Кому доверять

**Задача:** партнёр прислал `tax.wasm`. Как узнать, что он может сделать, не запуская? Чего узнать нельзя?

<details>
<summary>Подсказка</summary>


Импорты и экспорты видны сразу.


</details>

<details>
<summary>Решение</summary>

`WebAssembly.Module.imports(module)` или `wasm-tools print`. Если импортов нет, модуль не может ни сети, ни страницы.

Узнать нельзя, остановится ли он: вечный цикл займёт поток. Поэтому чужое выполняют в Web Worker или в среде с ограничением времени.

</details>

## 3. Прочитать WAT

**Задача:** что вычисляет функция?

```wat
(func (param $a i32) (param $b i32) (result i32)
  local.get $a
  local.get $b
  local.get $a
  local.get $b
  i32.gt_u
  select)
```

<details>
<summary>Подсказка</summary>


`select` берёт условие и два значения: если условие не ноль — первое.


</details>

<details>
<summary>Решение</summary>

Максимум из двух без знака: `if a > b { a } else { b }`. Ветвления нет, поэтому процессору нечего угадывать.

</details>
