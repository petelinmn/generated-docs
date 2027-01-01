---
title: "Квиз: 02 · Первый модуль в браузере"
lang: ru
track: rust-wasm
kind: module
doc: quiz
slug: 02-first-module
part: 1
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# Квиз: 02 · Первый модуль в браузере

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему страницу нельзя открыть двойным щелчком?

- A) нужен интернет
- B) `fetch` не работает со схемой `file://`
- C) нужен Rust
- D) нужен HTTPS

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Какой тип должен отдать сервер?

- A) `text/javascript`
- B) `application/octet-stream`
- C) `application/wasm`
- D) любой

<details>
<summary>Ответ</summary>


**C.** Иначе `instantiateStreaming` откажет. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему цену считают в копейках?

<details>
<summary>Ответ</summary>


Целые числа складываются точно, дробные — с ошибкой округления. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 В консоли: «expected magic word». Что пришло?

- A) старая версия
- B) не файл WASM, например страница 404
- C) пустой модуль
- D) отладочная сборка

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Когда можно звать `total`?

- A) сразу
- B) после `await instantiateStreaming`
- C) после события `click`
- D) после `load`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Чем опасно `name.length` при передаче строки?

<details>
<summary>Ответ</summary>


Считает единицы UTF-16, а нужны байты UTF-8: кириллица обрежется. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Кто освобождает ответ-строку в примере?

- A) сборщик мусора
- B) JavaScript, вызвав `give`
- C) Rust при следующем вызове
- D) никто

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему текст паники не виден?

- A) его нет
- B) его некуда вывести: нет импортированной функции
- C) `release` его убирает
- D) нужен `unsafe`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Функция с числами занимает сотни байтов, а с `format!` — десятки килобайтов. Почему?

<details>
<summary>Ответ</summary>


Вместе с ней приходит форматирование, аллокатор и паника. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Строгая CSP запретила WASM. Что добавить?

- A) `'unsafe-inline'`
- B) `'wasm-unsafe-eval'`
- C) `'unsafe-eval'` обязательно
- D) `connect-src`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Вкладка держит 800 МБ после одной картинки. Почему?

<details>
<summary>Ответ</summary>


Линейная память не уменьшается, пока жив экземпляр. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Как дать один скомпилированный модуль пяти Worker?

- A) скачать пять раз
- B) послать `WebAssembly.Module` через `postMessage`
- C) нельзя
- D) через `localStorage`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
