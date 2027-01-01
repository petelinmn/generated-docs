---
title: "Квиз: 10 · SIMD и производительность"
lang: ru
track: rust-systems
kind: module
doc: quiz
slug: 10-simd-and-performance
part: 3
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# Квиз: 10 · SIMD и производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Зачем `black_box` в измерении?

- A) ускоряет
- B) не даёт компилятору выбросить работу
- C) прогревает кэш
- D) считает такты

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Размер строки кэша на x86-64?

- A) 8 байтов
- B) 64 байта
- C) 4 КБ
- D) 32 КБ

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему обход таблицы по столбцам медленнее?

<details>
<summary>Ответ</summary>


Соседние по столбцу ячейки лежат в разных строках кэша. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Нужна сумма одного поля у миллиона больших структур. Что быстрее?

- A) AoS
- B) SoA
- C) `LinkedList`
- D) `HashMap`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему берут лучший из запусков, а не средний?

<details>
<summary>Ответ</summary>


Помехи только добавляют время: лучший ближе к настоящему. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что мешает векторизовать сумму `f32`?

- A) нет таких команд
- B) порядок сложений меняет округление
- C) размер
- D) выравнивание

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Совет: «замени индексы на `get_unchecked`». Что ответить?

<details>
<summary>Ответ</summary>


Сначала измерить: компилятор часто убирает проверки сам. Потом — итераторы и срезы, `unsafe` последним. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему на сортированных данных цикл с `if` быстрее?

- A) меньше сравнений
- B) ветка предсказуема
- C) данные меньше
- D) работает SIMD

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Чем опасен `target-cpu=native` в программе для раздачи?

- A) ничем
- B) «illegal instruction» на другом процессоре
- C) больше файл
- D) медленная сборка

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Где проверять `is_x86_feature_detected!`?

- A) на каждом элементе
- B) один раз перед циклом
- C) при сборке
- D) нигде

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Место занимает 10% времени. Его ускорили бесконечно. Насколько быстрее программа?

<details>
<summary>Ответ</summary>


В 1 / 0,9 ≈ 1,11 раза, на 11%. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 `perf stat` показал 0,4 команды за такт и много промахов. Что поможет?

- A) SIMD
- B) другое размещение данных
- C) `inline(always)`
- D) `panic = "abort"`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
