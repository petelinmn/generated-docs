---
title: "Квиз: 04 · Коллекции и строки"
lang: ru
track: rust
kind: module
doc: quiz
slug: 04-collections-and-strings
part: 1
tags: [rust, collections, vector, hashmap, strings, utf-8]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Квиз: 04 · Коллекции и строки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `let c = s[0];` для `s: String`:

- A) Паника
- B) Ошибка компиляции
- C) Первый символ
- D) Первый байт

<details><summary>Ответ</summary>

**B.** Строки не индексируются числом.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `vec![1].get(5)`:

- A) 0
- B) `Some(0)`
- C) `None`
- D) Паника

<details><summary>Ответ</summary>

**C.** `get` не паникует.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `a + &b` для двух `String`:

- A) Обе копируются
- B) `b` перемещается
- C) Ошибка компиляции
- D) `a` перемещается

<details><summary>Ответ</summary>

**D.** `+` берёт левый операнд по значению.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `[1,2,1].dedup()` даёт:

- A) `[1,2,1]`
- B) `[1,2]`
- C) `[2]`
- D) `[1]`

<details><summary>Ответ</summary>

**A.** Удаляются только соседние.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `counts.entry(k).or_insert(0)` возвращает:

- A) `bool`
- B) `&mut` на значение
- C) Копию значения
- D) `Option`

<details><summary>Ответ</summary>

**B.** Поэтому пишут `*… += 1`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `BinaryHeap::pop` возвращает:

- A) Первый вставленный
- B) Последний вставленный
- C) Наибольший элемент
- D) Наименьший

<details><summary>Ответ</summary>

**C.** Для минимума — `Reverse`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `binary_search` не нашёл значение:

- A) `None`
- B) `Ok(0)`
- C) Паника
- D) `Err(позиция вставки)`

<details><summary>Ответ</summary>

**D.** Это `Result`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Вывести `HashMap` в одинаковом порядке:

- A) Отсортировать или взять `BTreeMap`
- B) Он и так стабилен
- C) `shrink_to_fit`
- D) Порядок вставки сохраняется

<details><summary>Ответ</summary>

**A.** Порядок `HashMap` не определён.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `HashMap<f64, i32>`:

- A) Паникует на `NaN`
- B) Вставить нельзя: нет `Eq` и `Hash`
- C) Работает как обычно
- D) Работает только без `NaN`

<details><summary>Ответ</summary>

**B.** `NaN != NaN`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Срез строки внутри многобайтового символа:

- A) Пустая строка
- B) Округление до границы
- C) Паника
- D) Испорченный символ

<details><summary>Ответ</summary>

**C.** Инвариант UTF-8 сохраняется.
→ [Экспертная теория](expert.ru.md)

</details>
