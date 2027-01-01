---
title: "Упражнения: 02 · Первый модуль в браузере"
lang: ru
track: rust-wasm
kind: module
doc: exercises
slug: 02-first-module
part: 1
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# Упражнения: 02 · Первый модуль в браузере

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Без упаковки в число

**Задача:** функция находит самое длинное имя в списке через запятую. Верните строку, не упаковывая адрес и длину в `u64` и не заставляя JavaScript освобождать память.

<details>
<summary>Подсказка</summary>


Пусть ответ живёт внутри модуля до следующего вызова.


</details>

<details>
<summary>Решение</summary>


`src/lib.rs`:

```rust
/// Two functions instead of a packed number: the answer is kept inside until the next call.
use std::cell::RefCell;

thread_local! {
    static INPUT: RefCell<Vec<u8>> = RefCell::default();
    static ANSWER: RefCell<String> = RefCell::default();
}

#[unsafe(no_mangle)]
pub extern "C" fn input(size: usize) -> *mut u8 {
    INPUT.with_borrow_mut(|input| {
        input.clear();
        input.resize(size, 0);
        input.as_mut_ptr()
    })
}

/// How many names there are in a list separated by commas; the longest one is the answer.
#[unsafe(no_mangle)]
pub extern "C" fn longest() -> usize {
    let text = INPUT.with_borrow(|input| String::from_utf8_lossy(input).into_owned());
    let name = text.split(',').map(str::trim).max_by_key(|n| n.chars().count()).unwrap_or("");
    ANSWER.set(name.to_owned());
    name.len()
}

#[unsafe(no_mangle)]
pub extern "C" fn answer() -> *const u8 {
    ANSWER.with_borrow(|answer| answer.as_ptr())
}
```

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('target/wasm32-unknown-unknown/release/ex02.wasm'))
const wasm = instance.exports

function longest(names) {
  const bytes = new TextEncoder().encode(names)
  const place = wasm.input(bytes.length) // before memory.buffer: the memory may grow
  new Uint8Array(wasm.memory.buffer, place, bytes.length).set(bytes)
  const size = wasm.longest()
  return new TextDecoder().decode(new Uint8Array(wasm.memory.buffer, wasm.answer(), size))
}

console.log(longest('улун, сенча, пуэр'))
console.log(longest(''))
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node call.mjs
```

```text
сенча
```

Буферы используются снова, утечки быть не может. Цена: ответ надо прочитать до следующего вызова, и одновременно живёт только один.


</details>

## 2. Почему не работает

**Задача:** на сервере файл есть, но в консоли `Incorrect response MIME type. Expected 'application/wasm'`. Назовите два решения и лучшее.

<details>
<summary>Подсказка</summary>


Одно — на сервере, другое — в коде.


</details>

<details>
<summary>Решение</summary>

Лучшее — настроить сервер: в nginx `application/wasm wasm;` в `mime.types`. Тогда работают потоковая компиляция и кэш кода.

Запасное — `const bytes = await (await fetch(url)).arrayBuffer(); await WebAssembly.instantiate(bytes)`: тип не важен, но компиляция начнётся после скачивания.

</details>

## 3. Найти утечку

**Задача:** вкладка растёт с каждым вызовом. Где ошибка?

```js
const place = wasm.take(bytes.length)
new Uint8Array(wasm.memory.buffer, place, bytes.length).set(bytes)
const ok = wasm.check(place, bytes.length) // extern "C" fn check(place: *const u8, size: usize) -> bool
return ok
```

<details>
<summary>Подсказка</summary>


Посмотрите на тип первого аргумента `check`.


</details>

<details>
<summary>Решение</summary>

`check` принимает `*const u8` и читает через `slice::from_raw_parts`: владения не берёт. Значит, вернуть место должен JavaScript: `wasm.give(place, bytes.length)` после вызова, лучше в `finally`.

Полезное правило для имён: функции, которые забирают буфер, и функции, которые его читают, должны различаться по названию.

</details>
