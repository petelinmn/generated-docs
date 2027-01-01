---
title: "Словарь терминов: Rust и WebAssembly"
lang: ru
track: rust-wasm
kind: track
doc: glossary
slug: rust-wasm
tags: [rust-wasm, glossary]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# Словарь терминов: Rust и WebAssembly

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## WebAssembly

<!-- match: WebAssembly, WASM -->

Переносимый двоичный формат кода, который выполняют браузеры и отдельные среды. [Подробнее](modules/01-wasm-model/basics.ru.md)

## Линейная память

<!-- match: линейная память, линейной памяти, линейную память -->

Сплошной массив байтов модуля, который видят и он, и хозяин. [Подробнее](modules/01-wasm-model/basics.ru.md)

## Экземпляр модуля

<!-- match: экземпляр, экземпляра, экземпляры -->

Модуль с собственной памятью и состоянием. [Подробнее](modules/01-wasm-model/basics.ru.md)

## Ловушка

<!-- match: ловушка, ловушки, ловушку -->

Аварийная остановка вызова WASM; в JavaScript видна как `RuntimeError`. [Подробнее](modules/01-wasm-model/basics.ru.md)

## Импорт WASM

<!-- match: импорты, импортов, импорт -->

Функция, которую модуль получает от того, кто его загружает. [Подробнее](modules/01-wasm-model/advanced.ru.md)

## WAT

<!-- match: WAT -->

Текстовая запись WebAssembly. [Подробнее](modules/01-wasm-model/expert.ru.md)

## cdylib

<!-- match: `cdylib` -->

Вид сборки Rust: библиотека, которую загружает чужая программа; даёт файл `.wasm`. [Подробнее](modules/02-first-module/basics.ru.md)

## instantiateStreaming

<!-- match: `instantiateStreaming` -->

Функция браузера, которая компилирует модуль во время скачивания. [Подробнее](modules/02-first-module/basics.ru.md)

## wasm-opt

<!-- match: `wasm-opt`, Binaryen -->

Программа, которая ещё раз оптимизирует готовый файл `.wasm`. [Подробнее](modules/02-first-module/advanced.ru.md)

## wasm-bindgen

<!-- match: wasm-bindgen, `wasm_bindgen` -->

Инструмент, который создаёт код перевода типов между Rust и JavaScript. [Подробнее](modules/03-wasm-bindgen/basics.ru.md)

## JsValue

<!-- match: `JsValue` -->

Любое значение JavaScript, на которое есть ссылка из Rust. [Подробнее](modules/03-wasm-bindgen/advanced.ru.md)

## JsError

<!-- match: `JsError` -->

Ошибка Rust, которая в JavaScript становится исключением `Error`. [Подробнее](modules/03-wasm-bindgen/basics.ru.md)

## web-sys

<!-- match: web-sys, `web_sys` -->

Crate с функциями и типами браузера. [Подробнее](modules/04-web-apis/basics.ru.md)

## js-sys

<!-- match: js-sys, `js_sys` -->

Crate с объектами самого JavaScript: `Date`, `Promise`, `Array`. [Подробнее](modules/04-web-apis/basics.ru.md)

## Closure

<!-- match: `Closure` -->

Замыкание Rust, которое может вызвать JavaScript; живёт, пока живо значение. [Подробнее](modules/04-web-apis/basics.ru.md)

## JsFuture

<!-- match: `JsFuture` -->

Обёртка, которая позволяет ждать `Promise` через `.await`. [Подробнее](modules/04-web-apis/advanced.ru.md)

## WASI

<!-- match: =WASI -->

Стандартные системные интерфейсы WebAssembly вне браузера: файлы, часы, сеть. [Подробнее](modules/06-wasi/basics.ru.md)

## Wasmtime

<!-- match: Wasmtime, `wasmtime` -->

Среда, которая выполняет WebAssembly вне браузера: программа и библиотека. [Подробнее](modules/06-wasi/basics.ru.md)

## права по возможностям

<!-- match: права по возможностям, прав по возможностям, capabilities -->

Модель прав, где программа может только то, на что получила дескриптор. [Подробнее](modules/06-wasi/expert.ru.md)

## сигнал

<!-- match: сигнал, сигнала, сигналу, сигналом, сигнале, сигналы, сигналов, сигналами, `RwSignal` -->

Значение, которое помнит, кто его читал, и сообщает им об изменении. [Подробнее](modules/05-frameworks/basics.ru.md)

## Leptos

<!-- match: Leptos, `leptos` -->

Фреймворк интерфейса на Rust, основанный на сигналах. [Подробнее](modules/05-frameworks/basics.ru.md)

## Trunk

<!-- match: =Trunk, `trunk` -->

Сборщик и учебный сервер для страниц на Rust и WASM. [Подробнее](modules/05-frameworks/basics.ru.md)

## hydration

<!-- match: hydration -->

Присоединение обработчиков к HTML, который пришёл с сервера. [Подробнее](modules/05-frameworks/advanced.ru.md)

## компонент

<!-- match: компонентная модель, компонентной модели, компонентную модель, компонентной моделью -->

Стандарт WebAssembly, по которому части на разных языках обмениваются типами, а не только числами. [Подробнее](modules/07-component-model/basics.ru.md)

## WIT

<!-- match: =WIT, `wit` -->

Язык описания интерфейсов компонентов. [Подробнее](modules/07-component-model/basics.ru.md)

## wit-bindgen

<!-- match: wit-bindgen, `wit_bindgen` -->

Генератор типов и трейтов по описанию WIT. [Подробнее](modules/07-component-model/basics.ru.md)

## канонический ABI

<!-- match: канонический ABI, каноническом ABI, канонического ABI -->

Правила, по которым типы WIT переводятся в числа и память. [Подробнее](modules/07-component-model/expert.ru.md)

## twiggy

<!-- match: twiggy, `twiggy` -->

Показывает, какие функции и данные занимают место в `.wasm`. [Подробнее](modules/09-size-and-performance/basics.ru.md)

## LTO

<!-- match: =LTO, `lto` -->

Оптимизация всех crate вместе при сборке. [Подробнее](modules/09-size-and-performance/basics.ru.md)

## simd128

<!-- match: `simd128`, `+simd128` -->

Возможность WebAssembly обрабатывать 16 байтов одной командой. [Подробнее](modules/09-size-and-performance/advanced.ru.md)

## Engine

<!-- match: `Engine` -->

Компилятор Wasmtime с настройками; один на программу. [Подробнее](modules/08-embedding/basics.ru.md)

## Store

<!-- match: `Store` -->

Память и состояние одного запуска гостя в Wasmtime. [Подробнее](modules/08-embedding/basics.ru.md)

## Linker

<!-- match: `Linker` -->

Набор функций хозяина, которые получит гость. [Подробнее](modules/08-embedding/basics.ru.md)

## топливо

<!-- match: топливо, топлива, топливом, `consume_fuel` -->

Счётчик команд гостя: когда он кончается, выполнение прерывается. [Подробнее](modules/08-embedding/advanced.ru.md)

## wasm-bindgen-test

<!-- match: wasm-bindgen-test, `wasm_bindgen_test` -->

Тесты Rust, которые выполняются внутри WebAssembly: в Node.js или браузере. [Подробнее](modules/10-testing-and-debugging/basics.ru.md)

## обработчик паники

<!-- match: обработчик паники, обработчика паники, `console_error_panic_hook` -->

Функция, которая вызывается при панике и может вывести её текст. [Подробнее](modules/10-testing-and-debugging/advanced.ru.md)

## DWARF

<!-- match: =DWARF -->

Отладочные данные, которые связывают команды со строками исходного кода. [Подробнее](modules/10-testing-and-debugging/expert.ru.md)

## Web Worker

<!-- match: Web Worker, Worker -->

Отдельный поток браузера без доступа к странице; общается сообщениями. [Подробнее](modules/11-threads-and-limits/basics.ru.md)

## SharedArrayBuffer

<!-- match: `SharedArrayBuffer` -->

Память, которую видят сразу несколько потоков браузера. [Подробнее](modules/11-threads-and-limits/advanced.ru.md)

## COOP и COEP

<!-- match: =COOP, =COEP -->

Заголовки ответа, которые изолируют страницу и разрешают общую память. [Подробнее](modules/11-threads-and-limits/advanced.ru.md)

## Rayon

<!-- match: =Rayon, `rayon` -->

Библиотека Rust для параллельной обработки коллекций. [Подробнее](modules/11-threads-and-limits/expert.ru.md)
