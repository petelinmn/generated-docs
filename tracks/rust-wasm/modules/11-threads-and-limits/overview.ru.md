---
title: "11 · Потоки и ограничения"
lang: ru
track: rust-wasm
kind: module
doc: overview
slug: 11-threads-and-limits
part: 3
levels: [1, 2, 3, 4]
tags: [rust, webassembly, web-workers, shared-memory, threads]
versions: "Rust 1.101, Node.js 24"
status: draft
updated: 2027-01-01
---

# 11 · Потоки и ограничения

🌐 **Русский** · [English](overview.en.md)

> Страница замерла на полсекунды, пока Rust считал. В Web Worker та же работа не задержала ни одного кадра.

## Коротко

Модуль собирает ограничения WebAssembly и показывает, как с ними жить: работа в Worker, общая память, пул, параллельный Rayon.

## Ключевые идеи

- `std` собирается целиком, но файлы, сеть и потоки отвечают `Unsupported`.
- Долгая работа — в Web Worker.
- Worker получает данные сообщениями, у каждого своя память.
- Общая память есть, но требует заголовков сайта и особой сборки Rust.
- `usize` 32-битный, памяти до 4 ГБ.

## Минимальный пример

`src/lib.rs`:

```rust
use std::{fs, net::TcpStream, thread};
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
pub fn ask() -> Vec<String> {
    vec![
        format!("file: {:?}", fs::read("price.txt").map_err(|e| e.kind())),
        format!("network: {:?}", TcpStream::connect("127.0.0.1:80").map(|_| ()).map_err(|e| e.kind())),
        format!("thread: {:?}", thread::Builder::new().spawn(|| ()).map(|_| ()).map_err(|e| e.kind())),
        format!("usize: {} bits", usize::BITS),
    ]
}

#[wasm_bindgen]
pub fn clock() -> bool {
    std::time::Instant::now().elapsed().is_zero() // there is no clock: a panic
}

#[wasm_bindgen]
pub fn good_clock() -> bool {
    web_time::Instant::now().elapsed().as_secs() < 1 // asks performance.now()
}
```

`main.mjs`:

```js
import { ask, clock, good_clock } from './pkg/lack.js'

console.log(ask().join('\n'))
try { clock() } catch (e) { console.log('std::time::Instant:', e.message) }
console.log('web_time::Instant:', good_clock())
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/lack.wasm
node main.mjs
```

```text
file: Err(Unsupported)
network: Err(Unsupported)
thread: Err(Unsupported)
usize: 32 bits
std::time::Instant: unreachable
web_time::Instant: true
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| расчёт дольше 10–20 мс | Web Worker |
| независимые части | пул Worker |
| много потоков над одними данными | общая память, Rayon |
| короткий расчёт | прямо на странице |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | чего нет в WASM, долгая работа и Web Worker |
| [2. Продвинутая теория](advanced.ru.md) | общая память, атомики, пул рабочих |
| [3. Экспертная теория](expert.ru.md) | заголовки изоляции, WASI-потоки, будущее, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-wasm 11-threads-and-limits level 5` |
| 6. Тесты | пока не создан — `/learn rust-wasm 11-threads-and-limits level 6` |

## Связанные материалы

- [Web API из Rust](../04-web-apis/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [Атомики](../../../rust-systems/modules/06-atomics/overview.ru.md)
- [Безопасность браузера](../../../web-platform/modules/17-browser-security/overview.ru.md)
- [01 · Программа без операционной системы (Rust embedded)](../../../rust-embedded/modules/01-no-std/overview.ru.md)
