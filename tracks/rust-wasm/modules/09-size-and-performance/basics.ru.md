---
title: "09 · Размер и скорость: базовая теория"
lang: ru
track: rust-wasm
kind: module
doc: basics
slug: 09-size-and-performance
part: 3
tags: [rust, webassembly, performance, binary-size, simd]
versions: "Rust 1.101, Binaryen 134"
status: draft
updated: 2027-01-01
---

# 09 · Размер и скорость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [wasm-bindgen](../03-wasm-bindgen/overview.ru.md) · **Время:** ~35 мин

## О чём этот модуль

Покупатель с телефоном ждёт, пока `.wasm` скачается и скомпилируется. Каждые лишние сто килобайтов — заметная доля секунды на слабой сети. К концу модуля читатель умеет:

- посмотреть, что занимает место;
- настроить сборку;
- не тянуть тяжёлое ради мелочи.

## Модель: чемодан

В чемодане не только ваши вещи. Там инструкции на все случаи (тексты паник), походная кухня (`format!` и печать дробей) и аптечка (распределитель памяти). Настройки сборки складывают плотнее, но выложить кухню можете только вы.

```mermaid
flowchart LR
  R["cargo build --release"] --> L["lto, opt-level, panic"] --> B["wasm-bindgen"] --> O["wasm-opt -Oz"] --> G["gzip или brotli на сервере"]
```

## Подготовка

Программа `wasm-opt` входит в [Binaryen](https://github.com/WebAssembly/binaryen/releases). Для поиска тяжёлого — `cargo install twiggy`.

`Cargo.toml`:

```toml
[package]
name = "label"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[features]
small = [] # the same function without format!

[dependencies]
wasm-bindgen = "0.2.132"
```

## Что весит

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[cfg(not(feature = "small"))]
#[wasm_bindgen]
pub fn label(name: &str, price: f64) -> String {
    format!("{name}: {price:.2}")
}

#[cfg(feature = "small")]
#[wasm_bindgen]
pub fn label(name: &str, price: f64) -> String {
    let kopecks = (price * 100.0 + 0.5) as u64;
    let mut text = String::with_capacity(name.len() + 24);
    text.push_str(name);
    text.push_str(": ");
    digits(&mut text, kopecks / 100);
    text.push('.');
    text.push((b'0' + (kopecks / 10 % 10) as u8) as char);
    text.push((b'0' + (kopecks % 10) as u8) as char);
    text
}

#[cfg(feature = "small")]
fn digits(text: &mut String, n: u64) {
    if n >= 10 { digits(text, n / 10); }
    text.push((b'0' + (n % 10) as u8) as char);
}
```

Функция `label` — одна строка кода, а файл такой:

```bash
wasm-tools objdump named.wasm | grep -vE "types|functions|tables|memories|globals|elements"
twiggy top -n 6 named.wasm
```

```text
  imports                                |       0xa2 -      0x194 |       242 bytes | 4 count
  exports                                |      0x245 -     0x1215 |      4048 bytes | 73 count
  code                                   |     0x1240 -     0xb58a |     41802 bytes | 130 count
  data                                   |     0xb58d -     0xca53 |      5318 bytes | 2 count
  custom "__wasm_bindgen_unstable"       |     0xca6e -     0xe8a6 |      7736 bytes | 1 count
  custom "name"                          |     0xe8ae -    0x10dcf |      9505 bytes | 1 count
  custom "producers"                     |    0x10ddb -    0x10e1f |        68 bytes | 1 count
  custom "target_features"               |    0x10e32 -    0x10eb6 |       132 bytes | 1 count
 Shallow Bytes │ Shallow % │ Item
───────────────┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────
          9453 ┊    13.64% ┊ "function names" subsection
          7736 ┊    11.16% ┊ custom section '__wasm_bindgen_unstable'
          6159 ┊     8.89% ┊ core[37adf5fa73ae8b92]::num::imp::flt2dec::strategy::dragon::format_shortest
          5152 ┊     7.43% ┊ <dlmalloc[d8d1c3dc6b5c3288]::dlmalloc::Dlmalloc<dlmalloc[d8d1c3dc6b5c3288]::sys::System>>::malloc
          5084 ┊     7.34% ┊ core[37adf5fa73ae8b92]::num::imp::flt2dec::strategy::dragon::format_exact
          4840 ┊     6.98% ┊ data segment ".rodata"
         30878 ┊    44.56% ┊ ... and 250 more.
         69302 ┊   100.00% ┊ Σ [256 Total Rows]
```

Секция `code` — машинные команды, `data` — тексты сообщений. Среди самых больших функций вашей нет: это печать дробных чисел и распределитель. Имена функций в секции `name` нужны только для отладки.

## Настройки

Таблица в [обзоре](overview.ru.md) получена этими строками, добавленными по одной:

```toml
[profile.release]
lto = true          # all crates are optimised as one
codegen-units = 1   # slower to build, better result
opt-level = "z"     # size is more important than speed
panic = "abort"     # no unwinding
```

После `wasm-bindgen`:

```bash
wasm-opt -Oz --strip-debug --strip-producers pkg/label_bg.wasm -o pkg/label_bg.wasm
```

- `panic = "abort"` ничего не изменил: для этой цели он и так включён.
- Больше всего дали `wasm-opt` и отказ от `format!`.
- Не включайте `strip = true` в профиле: он удаляет и список возможностей файла, нужный `wasm-bindgen` и `wasm-opt`. Имена убирает `--strip-debug` в конце.

`opt-level = "s"` и `"z"` сравнивайте на своём коде: иногда `s` меньше.

## Когда использовать

| Приём | Что даёт | Цена |
|---|---|---|
| профиль сборки | 10–30 % | время сборки |
| `wasm-opt` | ещё 10–30 % | шаг в сборке |
| без `format!` и тяжёлых crate | в разы | свой код |
| сжатие на сервере | в 2–3 раза | ничего |
| загрузка по требованию | не мешает первому экрану | немного JavaScript |

**Не подходит:** гнаться за байтами на сервере или в программе с Wasmtime: там файл лежит на диске.

## Попробуйте сами

<details>
<summary>Верните `opt-level = 3`.</summary>


Файл вырастет, а функция из одной строки быстрее не станет.


</details>

<details>
<summary>Замените `{price:.2}` на целые копейки.</summary>


Печать дробей уйдёт из файла, останется более лёгкая печать целых.


</details>

## Ошибки новичка

- ❌ Мерить отладочную сборку → ✅ `--release`.
- ❌ Смотреть только на размер на диске → ✅ на сжатый: он едет по сети.
- ❌ Искать лишнее наугад → ✅ `twiggy top`.
- ❌ `regex` ради одной проверки → ✅ методы строк или `RegExp` браузера.

## Итоги

- Ваш код обычно меньше того, что он тянет.
- Сборку настраивают один раз, состав следят всегда.
- Важен сжатый размер.

**Дальше:** как всё это проверять и искать ошибки — [модуль 10](../10-testing-and-debugging/overview.ru.md).

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Тестирование и отладка](../10-testing-and-debugging/overview.ru.md)
- [Потоки и ограничения](../11-threads-and-limits/overview.ru.md)
- [Системное программирование на Rust](../../../rust-systems/overview.ru.md)
- [Web Vitals](../../../web-platform/modules/14-web-vitals/overview.ru.md)

## Источники

- [Rust and WebAssembly: shrinking .wasm size](https://rustwasm.github.io/docs/book/reference/code-size.html)
- [Cargo profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Twiggy](https://docs.rs/crate/twiggy/latest)
