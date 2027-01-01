---
title: "Квиз: 06 · WASI"
lang: ru
track: rust-wasm
kind: module
doc: quiz
slug: 06-wasi
part: 2
tags: [rust, webassembly, wasi, wasmtime, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# Квиз: 06 · WASI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Запуск без флагов. Что программа прочитает?

- A) любой файл пользователя
- B) файлы текущей папки
- C) только стандартный ввод
- D) ничего, не запустится

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает `--dir data::/in`?

- A) копирует папку
- B) показывает программе папку `data` под именем `/in`
- C) меняет текущую папку
- D) создаёт `/in` на диске

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `env::var("HOME")` вернул ошибку. Почему?

<details>
<summary>Ответ</summary>


Переменные системы не передаются, нужен `--env`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Нужно ли пересобирать `.wasm` для ARM?

- A) да
- B) нет, машинный код создаёт среда
- C) только для macOS
- D) только с SIMD

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что меняется в коде программы для WASI?

- A) нужен `no_std`
- B) обычно ничего, меняется цель
- C) все функции с `extern "C"`
- D) нужен `wasm-bindgen`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 `thread::spawn` в WASI?

- A) работает
- B) паника: потоков нет
- C) работает последовательно
- D) не соберётся

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Счётчик в `static` у обработчика `wasmtime serve` всегда 1. Почему?

<details>
<summary>Ответ</summary>


Каждый запрос получает новый экземпляр с чистой памятью. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `PermissionDenied` и `ConnectionRefused` при соединении. В чём разница?

- A) её нет
- B) первое — запрет среды, второе — никто не слушает
- C) наоборот
- D) зависит от системы

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Программа партнёра может зациклиться. Что добавить?

<details>
<summary>Ответ</summary>


Предел времени или топлива: `-W timeout=5s`. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Как узнать без запуска, просит ли компонент сеть?

- A) никак
- B) посмотреть импорты через `wasm-tools component wit`
- C) прочитать `.js`
- D) по размеру

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Почему `data/../secret` не откроется, хотя путь верный?

<details>
<summary>Ответ</summary>


Среда открывает файлы только внутри выданной папки и сама разбирает `..`. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Чем файл `wasip2` отличается от `wasip1`?

- A) размером
- B) это компонент, а не модуль
- C) он 64-битный
- D) ничем

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
