---
title: "Квиз: 11 · Без стандартной библиотеки"
lang: ru
track: rust-systems
kind: module
doc: quiz
slug: 11-no-std-and-runtime
part: 3
tags: [rust, no-std, alloc, panic-handler, runtime]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Квиз: 11 · Без стандартной библиотеки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где живёт `Vec`?

- A) `core`
- B) `alloc`
- C) только `std`
- D) отдельный crate

<details>
<summary>Ответ</summary>


**B.** `std` лишь показывает его. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Чего нет без операционной системы?

- A) `Option`
- B) итераторов
- C) `std::fs`
- D) атомиков

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как назвать возможность, включающую файлы?

- A) `no_std`
- B) `std`
- C) `embedded`
- D) `core`

<details>
<summary>Ответ</summary>


**B.** Возможности только добавляют. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему сборка на своей машине не докажет `no_std`?

<details>
<summary>Ответ</summary>


Там `std` есть, и зависимость незаметно её возьмёт. Нужна цель `none`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Чем заменить `HashMap` в `no_std`?

<details>
<summary>Ответ</summary>


`BTreeMap` из `alloc` или crate `hashbrown`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что обязана иметь программа без `std`?

- A) аллокатор
- B) точку входа и обработчик паники
- C) libc
- D) `main`

<details>
<summary>Ответ</summary>


**B.** Аллокатор нужен только для `alloc`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему `_start` помечена `naked`?

- A) ради размера
- B) пролог сдвинул бы стек, который дало ядро
- C) иначе не видно имени
- D) для отладки

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что нужно, чтобы работал `write!`?

<details>
<summary>Ответ</summary>


Реализовать `core::fmt::Write`: одну функцию `write_str`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Где писать тесты для `no_std`-программы?

- A) рядом с `_start`
- B) в библиотеке с логикой, на обычной машине
- C) нигде
- D) в обработчике паники

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Почему нельзя `options(nomem)` у `write`?

- A) не соберётся
- B) ядро читает память, и компилятор мог бы отложить запись в неё
- C) медленнее
- D) можно

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Кто выключает `SIGPIPE`?

- A) ядро
- B) `lang_start` из `std`
- C) компилятор
- D) `println!`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Библиотека собрана с `default-features = false`, но `std` включена. Почему?

<details>
<summary>Ответ</summary>


Другой crate в дереве её включил: возможности сливаются. → [Экспертная теория](expert.ru.md)


</details>
