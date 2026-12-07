---
title: "Квиз: 10 · Замыкания и итераторы"
lang: ru
track: rust
kind: module
doc: quiz
slug: 10-closures-and-iterators
part: 2
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Квиз: 10 · Замыкания и итераторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `into_iter()` у `Vec<String>` даёт:

- A) `&str`
- B) `String`
- C) `&String`
- D) `&mut String`

<details><summary>Ответ</summary>

**B.** Вектор поглощается.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `(1..4).sum::<i32>()`:

- A) 3
- B) 24
- C) 6
- D) 10

<details><summary>Ответ</summary>

**C.** 1 + 2 + 3.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Замыкание отдаёт захваченную `String`:

- A) `Fn`
- B) `FnMut`
- C) Не компилируется
- D) Только `FnOnce`

<details><summary>Ответ</summary>

**D.** Второй раз отдавать нечего.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `move`-замыкание, которое только читает:

- A) Реализует `Fn`
- B) Только `FnOnce`
- C) Только `FnMut`
- D) Ничего

<details><summary>Ответ</summary>

**A.** Трейт определяется телом.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `collect::<BTreeMap<_,_>>()` с повторным ключом:

- A) Обе пары
- B) Остаётся последнее значение
- C) Остаётся первое
- D) Паника

<details><summary>Ответ</summary>

**B.** Вставка перезаписывает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Две разные ветви возвращают разные замыкания:

- A) Нужен `unsafe`
- B) Это невозможно
- C) Нужен `Box<dyn Fn>`
- D) Хватит `impl Fn`

<details><summary>Ответ</summary>

**C.** `impl Fn` — один тип.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `size_of` замыкания, захватившего по значению два `u64`:

- A) 8
- B) 0
- C) 24
- D) 16

<details><summary>Ответ</summary>

**D.** Два поля по 8 байт.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `zip` из 6 и 3 элементов даёт:

- A) 3 пары
- B) 6 пар
- C) 9 пар
- D) Паника

<details><summary>Ответ</summary>

**A.** До конца короткого.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Замыкание меняет `job.runs`, а читается `job.name`:

- A) Нужен `move`
- B) Разрешено
- C) Ошибка заимствования
- D) Нужен `RefCell`

<details><summary>Ответ</summary>

**B.** Захвачено только поле.
→ [Экспертная теория](expert.ru.md)

</details>
