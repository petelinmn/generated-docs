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
updated: 2026-12-08
---

# Квиз: 04 · Коллекции и строки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `"héllo".len()`:

- A) 10
- B) 6
- C) 5
- D) 4

<details><summary>Ответ</summary>

**B.** `é` занимает 2 байта.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `let c = s[0];` для `s: String`:

- A) Первый байт
- B) Паника
- C) Ошибка компиляции
- D) Первый символ

<details><summary>Ответ</summary>

**C.** Строки не индексируются числом.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `vec![1].get(5)`:

- A) Паника
- B) 0
- C) `Some(0)`
- D) `None`

<details><summary>Ответ</summary>

**D.** `get` не паникует.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `a + &b` для двух `String`:

- A) `a` перемещается
- B) Обе копируются
- C) `b` перемещается
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**A.** `+` берёт левый операнд по значению.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `[1,2,1].dedup()` даёт:

- A) `[1]`
- B) `[1,2,1]`
- C) `[1,2]`
- D) `[2]`

<details><summary>Ответ</summary>

**B.** Удаляются только соседние.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `counts.entry(k).or_insert(0)` возвращает:

- A) `Option`
- B) `bool`
- C) `&mut` на значение
- D) Копию значения

<details><summary>Ответ</summary>

**C.** Поэтому пишут `*… += 1`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `BinaryHeap::pop` возвращает:

- A) Наименьший
- B) Первый вставленный
- C) Последний вставленный
- D) Наибольший элемент

<details><summary>Ответ</summary>

**D.** Для минимума — `Reverse`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `binary_search` не нашёл значение:

- A) `Err(позиция вставки)`
- B) `None`
- C) `Ok(0)`
- D) Паника

<details><summary>Ответ</summary>

**A.** Это `Result`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Вывести `HashMap` в одинаковом порядке:

- A) Порядок вставки сохраняется
- B) Отсортировать или взять `BTreeMap`
- C) Он и так стабилен
- D) `shrink_to_fit`

<details><summary>Ответ</summary>

**B.** Порядок `HashMap` не определён.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `HashMap<f64, i32>`:

- A) Работает только без `NaN`
- B) Паникует на `NaN`
- C) Вставить нельзя: нет `Eq` и `Hash`
- D) Работает как обычно

<details><summary>Ответ</summary>

**C.** `NaN != NaN`.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Срез строки внутри многобайтового символа:

- A) Испорченный символ
- B) Пустая строка
- C) Округление до границы
- D) Паника

<details><summary>Ответ</summary>

**D.** Инвариант UTF-8 сохраняется.
→ [Экспертная теория](expert.ru.md)

</details>
