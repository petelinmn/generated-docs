---
title: "02 · Первый модуль в браузере: базовая теория"
lang: ru
track: rust-wasm
kind: module
doc: basics
slug: 02-first-module
part: 1
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# 02 · Первый модуль в браузере: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модель WebAssembly](../01-wasm-model/overview.ru.md), [как работает страница](../../../web-platform/modules/01-how-a-page-works/overview.ru.md) · **Время:** ~35 мин

## О чём этот модуль

Покупатель меняет число пачек и сразу видит цену, ту же, что посчитает сервер. К концу модуля читатель умеет:

- собрать файл и положить его рядом со страницей;
- загрузить его и связать с полем ввода;
- разобраться, почему страница молчит.

## Модель: посылка с прибором

Браузер получает посылку (`.wasm`), проверяет и собирает прибор (экземпляр). На приборе кнопки — экспорты. Страница сама решает, когда их нажимать.

```mermaid
sequenceDiagram
  participant P as страница
  participant S as сервер
  participant W as экземпляр
  P->>S: fetch shop.wasm
  S-->>P: байты, application/wasm
  Note over P,W: компиляция идёт во время загрузки
  P->>W: total(450, 10)
  W-->>P: 3825
```

## Подготовка

`Cargo.toml`:

```toml
[package]
name = "shop"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]
```

Сборка и копия рядом со страницей:

```bash
cargo build -q --release --target wasm32-unknown-unknown
cp target/wasm32-unknown-unknown/release/shop.wasm .
```

Открыть `index.html` двойным щелчком нельзя: со схемой `file://` браузер не даст `fetch`. Нужен любой локальный сервер, например:

```bash
npx serve .
```

## Что происходит на странице

Код — в [обзоре](overview.ru.md).

1. `fetch` запрашивает файл, `instantiateStreaming` компилирует его на ходу.
2. `await` прямо в `<script type="module">` ждёт готовности. До этого функций нет.
3. `valueAsNumber` даёт число, а не строку.
4. `total` возвращает копейки: целые числа не теряют точность, на рубли делит уже JavaScript.

10 пачек: 4500 минус 15% — 3825 копеек, на странице 38.25.

## Когда страница молчит

| В консоли | Причина |
|---|---|
| `Incorrect response MIME type` | сервер не знает `.wasm` |
| `Failed to fetch`, `CORS` | страница открыта как файл |
| `expected magic word 00 61 73 6d` | вместо файла пришла страница 404 |
| `function import requires a callable` | модулю нужны импорты |
| `total is not a function` | забыт `no_mangle` или `cdylib` |

Вкладка Network покажет, что пришло на самом деле.

## Когда использовать

- Одна функция с числами: калькулятор, проверка, игра с готовым холстом.
- Нужен самый маленький файл.

**Не подходит:** как только появляются строки и структуры, ручной код разрастается. Ради понимания его полезно написать один раз — это [продвинутая теория](advanced.ru.md).

## Попробуйте сами

<details>
<summary>Введите в поле −1.</summary>


`u32` прочитает −1 как 4 294 967 295, умножение переполнится, цена станет бессмысленной. Проверять ввод нужно до вызова.


</details>

<details>
<summary>Очистите поле.</summary>


`valueAsNumber` станет `NaN`, на границе он превратится в 0.


</details>

## Ошибки новичка

- ❌ Вызвать функцию до `await` → ✅ после готовности.
- ❌ Двойной щелчок по файлу → ✅ локальный сервер.
- ❌ Отладочная сборка на сайте → ✅ `--release`.
- ❌ Рубли в `f32` → ✅ копейки в целых.

## Итоги

- Нужны три файла: `.wasm`, страница и сервер с верным типом.
- Загрузка и компиляция идут вместе.
- Консоль и вкладка Network объясняют почти всё.

**Дальше:** строки и структуры без ручной работы — [модуль 03](../03-wasm-bindgen/overview.ru.md).

## Связанные материалы

- [Модель WebAssembly](../01-wasm-model/overview.ru.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [HTTP-кэш](../../../web-platform/modules/16-caching-and-service-workers/overview.ru.md)
- [Безопасность в браузере](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [MDN: instantiateStreaming](https://developer.mozilla.org/en-US/docs/WebAssembly/Reference/JavaScript_interface/instantiateStreaming_static)
- [MDN: Loading and running WebAssembly](https://developer.mozilla.org/en-US/docs/WebAssembly/Guides/Loading_and_running)
- [Reference: linkage, cdylib](https://doc.rust-lang.org/reference/linkage.html)
