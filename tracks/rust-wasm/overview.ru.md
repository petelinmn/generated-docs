---
title: "Rust и WebAssembly"
lang: ru
track: rust-wasm
kind: track
doc: overview
slug: rust-wasm
tags: [rust, webassembly, wasm-bindgen, wasi]
versions: "Rust 1.101, wasm-bindgen 0.2, WASI"
default_level: 4
status: draft
updated: 2027-01-01
---

# Rust и WebAssembly

🌐 **Русский** · [English](overview.en.md)

## Коротко

WebAssembly — переносимый двоичный формат, который выполняется в браузере и в отдельных средах. Трек о том, как компилировать в него [Rust](../rust/overview.ru.md): вызовы между Rust и JavaScript, WASI и компонентная модель.

**Пререквизиты:** Rust: модули 01–08; для браузерной части — основы [JavaScript](../javascript/overview.ru.md).

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — расчёт цен и скидок интернет-магазина, общий для браузера и сервера.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | `rustup target add wasm32-unknown-unknown` или `wasm32-wasip2`; `wasm-bindgen-cli`, Wasmtime |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Модель WebAssembly](modules/01-wasm-model/overview.ru.md) — модуль, линейная память, импорты и экспорты
- [02 · Первый модуль в браузере](modules/02-first-module/overview.ru.md) — `cdylib`, загрузка из JavaScript
- [03 · wasm-bindgen](modules/03-wasm-bindgen/overview.ru.md) — типы через границу, строки и структуры, ошибки
- [04 · Web API](modules/04-web-apis/overview.ru.md) — `web-sys`, `js-sys`, DOM, события, promises

### Часть 2. Продвинутые темы

- [05 · Фреймворки интерфейса](modules/05-frameworks/overview.ru.md) — Leptos и аналоги, сравнение с JavaScript
- [06 · WASI](modules/06-wasi/overview.ru.md) — файлы, переменные, сеть, права доступа
- [07 · Компонентная модель](modules/07-component-model/overview.ru.md) — WIT, компоненты, связывание разных языков
- [08 · Встраивание в приложение](modules/08-embedding/overview.ru.md) — Wasmtime как библиотека, плагины, лимиты

### Часть 3. Темы для опытных

- [09 · Размер и скорость](modules/09-size-and-performance/overview.ru.md) — оптимизация бинарного файла, цена границы, профилирование
- [10 · Тестирование и отладка](modules/10-testing-and-debugging/overview.ru.md) — `wasm-bindgen-test`, отладка в браузере
- [11 · Потоки и ограничения](modules/11-threads-and-limits/overview.ru.md) — Web Workers, общая память, чего нет в WASM

## Связанные треки

- [Rust](../rust/overview.ru.md)
- [JavaScript](../javascript/overview.ru.md)
- [Веб-платформа](../web-platform/overview.ru.md)

## Источники

- [The wasm-bindgen Guide](https://wasm-bindgen.github.io/wasm-bindgen/)
- [The WebAssembly Component Model](https://component-model.bytecodealliance.org/)
