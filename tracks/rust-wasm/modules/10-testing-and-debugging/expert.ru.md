---
title: "10 · Тестирование и отладка: экспертная теория"
lang: ru
track: rust-wasm
kind: module
doc: expert
slug: 10-testing-and-debugging
part: 3
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# 10 · Тестирование и отладка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## От адреса к строке

В отчёте — смещение внутри файла. Отладочные данные DWARF переводят его в строку Rust. `wasm-bindgen` их обычно убирает, поэтому сборка с `--keep-debug`:

```bash

```

```text
$ wasm-tools addr2line dbg/panics_bg.wasm 0x3f11
0x3f11: expect<&(&str, u32)> /rustc/…/library/core/src/option.rs:971:21
	find_price src/lib.rs:15:73
```

Это строка с `expect`. Смещение верно **только для того же файла**: после `wasm-opt` или новой сборки адреса другие. Хранят пару «файл сайта — файл с отладкой» одной сборки.

В Chrome и Edge расширение *C/C++ DevTools Support (DWARF)* показывает исходники Rust, точки останова и переменные.

## Проверка файла

```bash
wasm-tools validate pkg/panics_bg.wasm && echo valid
wasm-tools strip pkg/panics_bg.wasm -o site.wasm
wc -c pkg/panics_bg.wasm site.wasm | head -2
```

```text
valid
27488 pkg/panics_bg.wasm
27210 site.wasm
```

`validate` ловит повреждённый файл и возможности, которых среда не знает: `--features=-simd` проверит, обойдётся ли файл без SIMD. `strip` убирает всё лишнее.

## Что ещё проверять

| Что | Чем |
|---|---|
| интерфейс для JavaScript не сломан | `.d.ts` в репозитории и сравнение в CI |
| размер | предел из [модуля 09](../09-size-and-performance/overview.ru.md) |
| программа WASI | `runner = "wasmtime run --dir ."` и обычный `cargo test` |
| плагин | тест хозяина с Wasmtime |
| разбор чужих данных | `cargo fuzz` на обычной сборке |
| `unsafe` | Miri на обычной сборке |

## Шаг CI

```yaml
- run: cargo test
- run: cargo clippy --target wasm32-unknown-unknown -- -D warnings
- run: cargo test --target wasm32-unknown-unknown --test web
- run: cargo test --target wasm32-unknown-unknown --test dom   # chromedriver is in the image
  env: { CHROMEDRIVER: /usr/bin/chromedriver }
```

## Подвохи

- **`usize` в тестах** на вашем компьютере 64-битный, в WASM — 32-битный: переполнение `u32::MAX as usize * 2` найдёт только тест на цели.
- **`std::time::Instant`** работает в обычном тесте и паникует в браузере.
- **Тесты WASM идут в одном потоке** и делят страницу: убирайте за собой элементы и хранилище.
- **`#[should_panic]`** для WASM требует поддержки раскрутки: проверяйте ошибку через `Result`.
- **`debug_assert!` и проверка переполнения** отключены в `--release`: прогоняйте тесты и так, и так.
- **Имена в следе** — внутренние: встроенной функции в нём не будет.

## Вопросы с собеседований

<details>
<summary>Как проверять код для WASM?</summary>


Логику — обычными тестами, границу — `wasm-bindgen-test`, путь пользователя — браузером.


</details>

<details>
<summary>Что значит `RuntimeError: unreachable`?</summary>


Сработала ловушка, чаще всего паника.


</details>

<details>
<summary>Как увидеть текст паники?</summary>


`console_error_panic_hook`.


</details>

<details>
<summary>Можно ли работать после паники?</summary>


Не стоит: состояние не убрано.


</details>

<details>
<summary>Зачем `rlib` рядом с `cdylib`?</summary>


Для тестов и других crate на Rust.


</details>

<details>
<summary>Что такое DWARF?</summary>


Формат данных, связывающих машинный код с исходным.


</details>

<details>
<summary>Почему адрес из отчёта показывает не ту строку?</summary>


Отладочный файл от другой сборки.


</details>

<details>
<summary>Чем отличается тест в Node.js от браузера?</summary>


Нет DOM, хранилища и событий.


</details>

<details>
<summary>Какие ошибки не видит обычный тест?</summary>


Перевод типов, 32-битный `usize`, отсутствующие функции `std`.


</details>

<details>
<summary>Как проверить время?</summary>


Передать часы параметром.


</details>

## Чек-лист code review

- В ядре нет `JsValue`, `web_sys` и текущего времени.
- Есть тест на ошибку, дошедшую до JavaScript.
- Обработчик паники установлен.
- После паники модуль перезапускается.
- Файл с отладкой хранится вместе со сборкой.
- CI собирает и проверяет цель `wasm32`.

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [Тесты в Rust](../../../rust/modules/07-testing/overview.ru.md)
- [Miri](../../../rust-systems/modules/05-aliasing-and-miri/overview.ru.md)

## Источники

- [wasm-tools](https://github.com/bytecodealliance/wasm-tools)
- [DWARF for WebAssembly](https://yurydelendik.github.io/webassembly-dwarf/)
- [Chrome: DWARF debugging](https://developer.chrome.com/blog/wasm-debugging-2020)
