---
title: "Квиз: 04 · FFI"
lang: ru
track: rust-systems
kind: module
doc: quiz
slug: 04-ffi
part: 1
tags: [rust, ffi, c-interop, bindgen, abi]
versions: "Rust 1.101, cc 1, bindgen 0.73"
status: draft
updated: 2027-01-01
---

# Квиз: 04 · FFI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чем строка C отличается от `&str`?

- A) кодировкой
- B) кончается нулём, длина не хранится
- C) всегда в куче
- D) ничем

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что проверит компилятор в блоке `extern "C"`?

- A) что функция есть в библиотеке
- B) что типы верны
- C) ничего из этого
- D) всё

<details>
<summary>Ответ</summary>


**C.** Отсутствие функции заметит компоновщик, неверные типы — никто. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `tea_open` вернула указатель. Кто его освободит?

<details>
<summary>Ответ</summary>


`tea_close`, вызванная из `Drop` обёртки. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 `CString::new("sen\0cha")`. Результат?

- A) обрежет
- B) ошибка
- C) паника
- D) уберёт ноль

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем обёртка, если можно вызывать функции прямо?

<details>
<summary>Ответ</summary>


`unsafe` остаётся в одном месте, владение и ошибки выражены типами Rust. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему `bindgen` сделал из enum константы?

- A) так короче
- B) C может вернуть число вне списка
- C) enum в C нет
- D) ради скорости

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 C запомнила указатель на замыкание и вызовет позже. Что нужно?

<details>
<summary>Ответ</summary>


`Box`, живущий до конца работы C, замыкание `'static`, при другом потоке — `Send`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Паника внутри `extern "C" fn`. Что будет?

- A) раскрутка стека C
- B) остановка процесса
- C) вернётся 0
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Какого размера `long` языка C?

- A) всегда 8
- B) всегда 4
- C) зависит от системы
- D) 16

<details>
<summary>Ответ</summary>


**C.** В 64-битном Linux 8, в Windows 4. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Почему нельзя передать `Vec` между библиотеками, собранными разными версиями Rust?

<details>
<summary>Ответ</summary>


Размещение и ABI Rust не обещаны; нужны `repr(C)` и `extern "C"`. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `let p = CString::new("a").unwrap().as_ptr();` Что не так?

- A) ничего
- B) строка уже уничтожена
- C) нет нуля
- D) утечка

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Чем проверить обёртку над C, если Miri не исполняет C?

<details>
<summary>Ответ</summary>


AddressSanitizer или Valgrind на тестах. → [Экспертная теория](expert.ru.md)


</details>
