---
title: "07 · Компонентная модель: базовая теория"
lang: ru
track: rust-wasm
kind: module
doc: basics
slug: 07-component-model
part: 2
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 07 · Компонентная модель: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [WASI](../06-wasi/overview.ru.md) · **Время:** ~40 мин

## О чём этот модуль

Обычный модуль WebAssembly умеет передавать числа. Договорённость «адрес, длина, кто освобождает» у каждой пары языков своя. Компонентная модель записывает её один раз для всех. К концу модуля читатель умеет:

- описать интерфейс скидки на WIT;
- написать компонент на Rust;
- вызвать его из командной строки.

## Модель: разъём и вилка

WIT — чертёж разъёма. По нему одна мастерская делает розетку, другая — вилку, и они подходят, хотя мастера не знакомы. Из чего сделана вилка внутри, розетке всё равно.

```mermaid
flowchart LR
  W["shop.wit"] --> A["плагин на Rust<br>export rules"]
  W --> B["магазин<br>import rules"]
  A --- B
```

**Экспорт** — что компонент умеет, **импорт** — что ему нужно.

## Подготовка

Цель `wasm32-wasip2` и Wasmtime — из прошлого модуля. Ещё нужен `wasm-tools`:

```bash
cargo install wasm-tools
```

`Cargo.toml`:

```toml
[package]
name = "discount"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wit-bindgen = "0.64.1"
```

## Описание

Файл `wit/shop.wit` показан в [обзоре](overview.ru.md).

| WIT | Rust |
|---|---|
| `enum kind { green, black }` | `enum Kind { Green, Black }` |
| `record line { … }` | `struct Line` |
| `variant refusal { too-many(u32) }` | `enum Refusal { TooMany(u32) }` |
| `list<line>` | `Vec<Line>` |
| `option<u32>`, `result<u32, refusal>` | `Option<u32>`, `Result<u32, Refusal>` |
| `string` | `String` |

`interface` собирает типы и функции, `world` говорит, что компонент отдаёт и чего просит.

## Реализация

`generate!` читает папку `wit/` и создаёт трейт `Guest` — список того, что надо написать. Забыли функцию или перепутали тип — не соберётся. `export!` подключает реализацию.

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/discount.wasm .
wasm-tools component wit discount.wasm | head -12
```

```text
package root:component;

world root {
  import wasi:io/poll@0.2.12;
  import wasi:clocks/monotonic-clock@0.2.12;
  import wasi:clocks/wall-clock@0.2.12;
  import wasi:io/error@0.2.12;
  import wasi:io/streams@0.2.12;
  import wasi:cli/stdout@0.2.12;
  import wasi:cli/stderr@0.2.12;
  import wasi:cli/stdin@0.2.12;
  import wasi:cli/environment@0.2.12;
```

Интерфейс читается из готового файла: документация не потеряется.

Команда `--invoke` в [обзоре](overview.ru.md) вызвала функцию с настоящим списком записей и показала ответы трёх видов.

## Когда использовать

| | компоненты | `wasm-bindgen` | C ABI |
|---|---|---|---|
| языки | Rust, C, Go, JS, Python, C# | Rust и JavaScript | почти все |
| типы | записи, варианты, списки | классы, объекты JS | числа и указатели |
| изоляция | своя память у каждого | своя память | нет |
| браузер | через `jco` | да | нет |

**Не подходит:** горячий цикл с миллионами мелких вызовов. Каждая строка и список копируются.

## Попробуйте сами

<details>
<summary>Добавьте в `kind` значение `white`, не меняя Rust.</summary>


Соберётся: в коде нет `match` по всем видам. С `match` компилятор потребовал бы ветвь.


</details>

<details>
<summary>Вызовите `total` с `kind: red`.</summary>


Wasmtime откажет до вызова: такого значения нет в описании.


</details>

## Ошибки новичка

- ❌ `too_many` в WIT → ✅ `too-many`: слова через дефис.
- ❌ Собирать для `wasm32-unknown-unknown` → ✅ `wasm32-wasip2`, он сразу даёт компонент.
- ❌ `bin` вместо `cdylib` → ✅ `crate-type = ["cdylib"]`.
- ❌ Ошибка строкой на все случаи → ✅ `variant`, чтобы вызывающий различал.

## Итоги

- WIT — договор, понятный всем языкам.
- Компонент несёт описание с собой.
- В Rust договор становится трейтом.

**Дальше:** запуск чужих плагинов внутри своей программы — [модуль 08](../08-embedding/overview.ru.md).

## Связанные материалы

- [WASI](../06-wasi/overview.ru.md)
- [Встраивание](../08-embedding/overview.ru.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [FFI в Rust](../../../rust-systems/modules/04-ffi/overview.ru.md)

## Источники

- [Component Model](https://component-model.bytecodealliance.org/)
- [WIT](https://component-model.bytecodealliance.org/design/wit.html)
- [wit-bindgen](https://docs.rs/wit-bindgen/latest/wit_bindgen/)
