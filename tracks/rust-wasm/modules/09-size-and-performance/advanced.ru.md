---
title: "09 · Размер и скорость: продвинутая теория"
lang: ru
track: rust-wasm
kind: module
doc: advanced
slug: 09-size-and-performance
part: 3
tags: [rust, webassembly, performance, binary-size, simd]
versions: "Rust 1.101, Binaryen 134"
status: draft
updated: 2027-01-01
---

# 09 · Размер и скорость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Цена границы

`Cargo.toml`:

```toml
[package]
name = "speed"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wasm-bindgen = "0.2.132"

[profile.release]
lto = true
codegen-units = 1
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
pub fn add(a: u32, b: u32) -> u32 { a + b }

#[wasm_bindgen]
pub fn length(name: &str) -> usize { name.len() }

#[wasm_bindgen]
pub fn sum(prices: &[u32]) -> u32 { prices.iter().sum() }

/// The prices live in the memory of Rust, JavaScript only looks.
#[wasm_bindgen]
pub struct Prices(Vec<u32>);

#[wasm_bindgen]
impl Prices {
    #[wasm_bindgen(constructor)]
    pub fn new(count: usize) -> Self { Self((0..count as u32).collect()) }
    pub fn sum(&self) -> u32 { self.0.iter().sum() }
    pub fn place(&self) -> *const u32 { self.0.as_ptr() }
}

/// FNV-1a: 64-bit multiplications.
#[wasm_bindgen]
pub fn hash(bytes: &[u8]) -> u64 {
    bytes.iter().fold(0xcbf29ce484222325, |h, b| (h ^ u64::from(*b)).wrapping_mul(0x100000001b3))
}
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/speed.wasm
```

`border.mjs`:

```js
import { add, length, sum, Prices } from './pkg/speed.js'

// Nanoseconds for one call: the best of several runs.
export function time(times, work) {
  let best = Infinity
  for (let run = 0; run < 7; run++) {
    const start = process.hrtime.bigint()
    for (let i = 0; i < times; i++) work(i)
    best = Math.min(best, Number(process.hrtime.bigint() - start) / times)
  }
  return best
}

const numbers = time(1e6, (i) => add(i, 1))
const text = time(1e5, () => length('сенча'))
console.log('a call with numbers is under 30 ns:', numbers < 30)
console.log('a string is at least 5 times dearer:', text > numbers * 5)

const js = Uint32Array.from({ length: 1_000_000 }, (_, i) => i)
const inside = new Prices(1_000_000)
const copied = time(20, () => sum(js)) // 4 MB are copied at every call
const kept = time(20, () => inside.sum())
console.log('data that already lie inside are faster:', kept < copied)

const byOne = time(3, () => { let s = 0; for (const p of js) s = add(s, p) })
console.log('a call for each element is at least 3 times slower:', byOne > copied * 3)
```

```bash
node border.mjs
```

```text
a call with numbers is under 30 ns: true
a string is at least 5 times dearer: true
data that already lie inside are faster: true
a call for each element is at least 3 times slower: true
```

- Вызов с числами почти бесплатен: движок знает типы заранее.
- Строка — это выделение памяти, перекодирование и освобождение.
- Массив копируется целиком. Если данные уже живут в Rust, копии нет.
- Вызов на каждый элемент превращает дешёвое в дорогое.

Правило: **один большой вызов вместо многих малых, данные живут там, где их считают**.

## Где Rust быстрее

`versus.mjs`:

```js
import { hash, sum } from './pkg/speed.js'
import { time } from './border.mjs'

const bytes = new Uint8Array(100_000).map((_, i) => i)
const jsHash = () => {
  let h = 0xcbf29ce484222325n
  for (const b of bytes) h = BigInt.asUintN(64, (h ^ BigInt(b)) * 0x100000001b3n)
  return h
}
console.log('the same answer:', jsHash() === hash(bytes))
console.log('64-bit numbers: WASM is at least 20 times faster:', time(3, jsHash) > time(50, () => hash(bytes)) * 20)

const prices = Uint32Array.from({ length: 1000 }, (_, i) => i)
const jsSum = () => { let s = 0; for (let i = 0; i < prices.length; i++) s = (s + prices[i]) >>> 0; return s }
const [a, b] = [time(1e5, jsSum), time(1e5, () => sum(prices))]
console.log('a simple sum of 1000 numbers: the difference is under 5 times:', a < b * 5 && b < a * 5)
```

```bash
node versus.mjs | tail -3
```

```text
the same answer: true
64-bit numbers: WASM is at least 20 times faster: false
a simple sum of 1000 numbers: the difference is under 5 times: true
```

64-битные числа в JavaScript — это `BigInt`, объект в куче. Здесь разница огромна. Простую сумму V8 сам превращает в хороший машинный код, и выигрыша почти нет.

| Обычно выигрывает Rust | Обычно вровень |
|---|---|
| хеши, сжатие, криптография | простые циклы по числам |
| разбор двоичных форматов | работа с DOM |
| картинки и звук, SIMD | короткие функции со строками |
| предсказуемое время без сборщика мусора | `JSON.parse` |

## SIMD

Обработка сразу 16 байтов:

`Cargo.toml`:

```toml
[package]
name = "simd"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[profile.release]
lto = true
```

`src/lib.rs`:

```rust
use std::cell::RefCell;

thread_local! {
    static TEXT: RefCell<Vec<u8>> = RefCell::new("sencha;450\n".repeat(200_000).into_bytes());
}

/// Lines of the price list: byte after byte.
#[unsafe(no_mangle)]
pub extern "C" fn lines() -> usize {
    TEXT.with_borrow(|text| {
        let mut n = 0;
        for b in text { if std::hint::black_box(*b) == b'\n' { n += 1; } }
        n
    })
}

/// The same by 16 bytes.
#[cfg(target_feature = "simd128")]
#[unsafe(no_mangle)]
pub extern "C" fn lines_simd() -> usize {
    use core::arch::wasm32::*;
    TEXT.with_borrow(|text| {
        let (blocks, rest) = text.as_chunks::<16>();
        let wanted = u8x16_splat(b'\n');
        let mut n = 0;
        for block in blocks {
            // SAFETY: the block has 16 bytes; v128_load needs no alignment.
            let bytes = unsafe { v128_load(block.as_ptr().cast()) };
            n += u8x16_bitmask(u8x16_eq(bytes, wanted)).count_ones() as usize;
        }
        n + rest.iter().filter(|b| **b == b'\n').count()
    })
}
```

`main.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('target/wasm32-unknown-unknown/release/simd.wasm'))
const { lines, lines_simd } = instance.exports
const best = (work) => Math.min(...Array.from({ length: 20 }, () => {
  const start = performance.now()
  work()
  return performance.now() - start
}))
console.log(lines(), lines_simd())
console.log('at least 4 times faster:', best(lines) > best(lines_simd) * 4)
```

```bash
RUSTFLAGS="-C target-feature=+simd128" cargo build -q --release --target wasm32-unknown-unknown
node main.mjs
```

```text
200000 200000
at least 4 times faster: true
```

`black_box` в первой функции запрещает компилятору сделать то же самое самому. Без него он часто справляется сам, стоит включить `+simd128`: сначала включите флаг, потом пишите руками.

Флаг действует на весь файл: в браузере без SIMD он не загрузится вовсе. Все современные его поддерживают; для старых собирают второй файл.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| замер первого вызова | меряется компиляция | прогреть |
| замер в отладочной сборке | неверный вывод | `--release` |
| `serde` для миллиона чисел | медленно | массив чисел |
| сравнение с плохим JavaScript | ложный выигрыш | сравнивать лучшее с лучшим |

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Тестирование и отладка](../10-testing-and-debugging/overview.ru.md)
- [Потоки и ограничения](../11-threads-and-limits/overview.ru.md)
- [Системное программирование на Rust](../../../rust-systems/overview.ru.md)
- [Web Vitals](../../../web-platform/modules/14-web-vitals/overview.ru.md)

## Источники

- [core::arch::wasm32](https://doc.rust-lang.org/core/arch/wasm32/index.html)
- [V8: Liftoff and TurboFan](https://v8.dev/docs/wasm-compilation-pipeline)
- [WebAssembly feature status](https://webassembly.org/features/)
