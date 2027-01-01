---
title: "11 · Потоки и ограничения: экспертная теория"
lang: ru
track: rust-wasm
kind: module
doc: expert
slug: 11-threads-and-limits
part: 3
tags: [rust, webassembly, web-workers, shared-memory, threads]
versions: "Rust 1.101, Node.js 24"
status: draft
updated: 2027-01-01
---

# 11 · Потоки и ограничения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Rayon в браузере

Потоки Rust поверх Worker и общей памяти. Нужен nightly: стандартную библиотеку пересобирают с атомиками.

`Cargo.toml`:

```toml
[package]
name = "report"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
rayon = "1"
wasm-bindgen = "0.2.132"
wasm-bindgen-rayon = { version = "1.3", features = ["no-bundler"] }
```

`.cargo/config.toml`:

```toml
[build]
target = "wasm32-unknown-unknown"

[target.wasm32-unknown-unknown]
rustflags = [
  "-C", "target-feature=+atomics",
  "-C", "link-arg=--shared-memory",
  "-C", "link-arg=--max-memory=1073741824",
  "-C", "link-arg=--import-memory",
  "-C", "link-arg=--export=__wasm_init_tls",
  "-C", "link-arg=--export=__tls_size",
  "-C", "link-arg=--export=__tls_align",
  "-C", "link-arg=--export=__tls_base",
]

[unstable]
build-std = ["std", "panic_abort"] # std is compiled again, with atomics
```

`src/lib.rs`:

```rust
use rayon::prelude::*;
use wasm_bindgen::prelude::*;

pub use wasm_bindgen_rayon::init_thread_pool; // starts Web Workers with shared memory

fn is_prime(n: u32) -> bool {
    n > 1 && (2..).take_while(|d| d * d <= n).all(|d| n % d != 0)
}

#[wasm_bindgen]
pub fn one_thread(limit: u32) -> usize { (0..limit).filter(|n| is_prime(*n)).count() }

#[wasm_bindgen]
pub fn all_threads(limit: u32) -> usize { (0..limit).into_par_iter().filter(|n| is_prime(*n)).count() }
```

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<script type="module">
  import init, { initThreadPool, one_thread, all_threads } from './pkg/report.js'
  await init()
  await initThreadPool(4)
  const time = (work) => { const s = performance.now(); const a = work(); return [a, performance.now() - s] }
  time(() => all_threads(100_000)) // warm up
  const [a, one] = time(() => one_thread(3_000_000))
  const [b, four] = time(() => all_threads(3_000_000))
  console.log(a === b, 'four threads are at least 2 times faster:', one > four * 2)
</script>
```

Сборка — `cargo +nightly build --release`, затем `wasm-bindgen --target web`. На изолированной странице:

```text
true four threads are at least 2 times faster: true
```

`initThreadPool` запускает Worker, каждый загружает тот же модуль с той же памятью и своим стеком. Версии `wasm-bindgen`, `wasm-bindgen-rayon` и nightly связаны тесно: закрепите все три.

Длинный `into_par_iter` на странице всё равно занимает её поток. Весь расчёт запускают из Worker.

## Потоки в WASI

Цель `wasm32-wasip1-threads` собирается, но запустить файл больше нечем:

`src/main.rs`:

```rust
use std::{sync::atomic::{AtomicU64, Ordering::Relaxed}, thread};

fn main() {
    let prices: Vec<u64> = (1..=1000).collect();
    let total = AtomicU64::new(0);
    thread::scope(|s| {
        for part in prices.chunks(250) {
            let total = &total;
            s.spawn(move || total.fetch_add(part.iter().sum(), Relaxed));
        }
    });
    println!("{}", total.into_inner());
}
```

```bash
cargo build -q --release --target wasm32-wasip1-threads
wasmtime run -W threads,shared-memory -S threads target/wasm32-wasip1-threads/release/threads.wasm
```

```text
Error: the `-Sthreads` flag is no longer supported
```

Опыт `wasi-threads` закрыт: вместо него разрабатывают потоки внутри самого WebAssembly (shared-everything threads). На сервере параллельность дают несколько экземпляров.

## Пределы

| Что | Значение |
|---|---|
| адрес | 32 бита, до 4 ГБ |
| страница памяти | 64 КБ |
| `memory64` | есть в стандарте 3.0, Rust: цель `wasm64-unknown-unknown`, без готовой `std` |
| стек Rust | 1 МБ по умолчанию, `-C link-arg=-zstack-size=…` |
| освобождение памяти системе | нет |
| динамический код (JIT внутри) | только через новый модуль |

## Что приходит

| Возможность | Что даст |
|---|---|
| обработка исключений | `catch_unwind` и деструкторы при панике |
| JSPI | ждать `Promise` из синхронного кода |
| сборщик мусора (WasmGC) | малые файлы для Kotlin, Dart; Rust он не нужен |
| хвостовые вызовы | быстрые интерпретаторы |
| асинхронные компоненты | параллельный ввод-вывод в WASI |

## Подвохи

- **Переполнение стека** в Rust идёт в начало памяти и ловушкой становится не всегда аккуратной: увеличьте стек для глубокой рекурсии.
- **`usize` в сохранённых данных**: 4 байта здесь, 8 на сервере. Пишите `u32` или `u64`.
- **`Mutex` на странице** при споре потоков пытается ждать и бросает исключение.
- **Число ядер** `hardwareConcurrency` на телефоне обманчиво: половина — медленные.
- **`static mut` и общая память** — те же гонки, что и везде.
- **Скрытая вкладка** замедляет таймеры и кадры, Worker продолжает работу.

## Вопросы с собеседований

<details>
<summary>Есть ли в WebAssembly потоки?</summary>


Есть общая память и атомики; сами потоки создаёт хозяин — в браузере Worker.


</details>

<details>
<summary>Почему страница замирает?</summary>


Расчёт занимает единственный поток.


</details>

<details>
<summary>Поможет ли `async`?</summary>


Нет, если внутри нет ожидания.


</details>

<details>
<summary>Зачем COOP и COEP?</summary>


Изолируют страницу, чтобы общая память не помогала атакам по времени.


</details>

<details>
<summary>Почему `Instant::now()` паникует?</summary>


У цели нет системы, которая дала бы часы.


</details>

<details>
<summary>Почему `usize` 32-битный?</summary>


Адрес линейной памяти — 32 бита.


</details>

<details>
<summary>Как передать большой массив без копии?</summary>


Передачей владения `ArrayBuffer` или общей памятью.


</details>

<details>
<summary>Когда нужен Rayon, а не пул Worker?</summary>


Когда части работают над общими данными.


</details>

<details>
<summary>Можно ли вернуть память системе?</summary>


Только завершив экземпляр.


</details>

<details>
<summary>Как сделать длинную работу без Worker?</summary>


Частями по несколько миллисекунд между кадрами.


</details>

## Чек-лист code review

- Расчёты дольше 10 мс не идут на странице.
- У Worker обработана ошибка и есть завершение.
- Нет `std::time` и `thread` в коде для браузера.
- Сохранённые форматы не зависят от `usize`.
- Изоляция страницы проверена с внешними виджетами.
- Версии nightly и `wasm-bindgen-rayon` закреплены.

## Связанные материалы

- [Web API из Rust](../04-web-apis/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [Атомики](../../../rust-systems/modules/06-atomics/overview.ru.md)
- [Безопасность браузера](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [wasm-bindgen-rayon](https://github.com/RReverser/wasm-bindgen-rayon)
- [Parallel raytracing, wasm-bindgen Guide](https://wasm-bindgen.github.io/wasm-bindgen/examples/raytrace.html)
- [WebAssembly proposals](https://github.com/WebAssembly/proposals)
