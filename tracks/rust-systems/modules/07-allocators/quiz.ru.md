---
title: "Квиз: 07 · Аллокаторы"
lang: ru
track: rust-systems
kind: module
doc: quiz
slug: 07-allocators
part: 2
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# Квиз: 07 · Аллокаторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько выделений у `Vec::new()` без `push`?

- A) 0
- B) 1
- C) 4
- D) зависит от типа

<details>
<summary>Ответ</summary>


**A.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему 1000 `push` дали всего 9 выделений?

- A) так решила система
- B) ёмкость растёт вдвое
- C) числа малы
- D) из-за `release`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что делает `clear()` у `String`?

- A) отдаёт память
- B) обнуляет длину, память остаётся
- C) создаёт новую строку
- D) ужимает вдвое

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем заменить `format!` в круге?

<details>
<summary>Ответ</summary>


`write!` в один буфер с `clear()` в начале. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Один запрос вырастил буфер до 50 МБ. Что делать?

- A) ничего
- B) `clear`
- C) `shrink_to`
- D) `drop` на каждом запросе

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему `add` в арене требует `T: Copy`?

<details>
<summary>Ответ</summary>


У таких значений нет деструктора, а арена его не вызовет. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что будет с `String`, положенной через `arena.alloc`?

- A) освободится при `reset`
- B) её память в куче утечёт
- C) не соберётся
- D) паника

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Заказы приходят и уходят поодиночке. Что взять?

- A) арену
- B) пул с ключами
- C) `Box::leak`
- D) `static`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Зачем в ключе версия?

- A) для сортировки
- B) старый ключ не должен показать новое содержимое
- C) для потоков
- D) ради выравнивания

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 После `drop` большого `HashMap` занятая память не упала. Утечка?

<details>
<summary>Ответ</summary>


Не обязательно: аллокатор держит страницы в запасе. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Можно ли полагаться, что каждый `Box::new` вызовет `alloc`?

- A) да
- B) нет, компилятор вправе убрать выделение
- C) только в отладке
- D) только с `System`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Длина тела пришла из сети: 64 ТБ. Что правильно?

- A) `with_capacity`
- B) сначала свой предел, потом `try_reserve`
- C) `vec![0; n]`
- D) положиться на систему

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
