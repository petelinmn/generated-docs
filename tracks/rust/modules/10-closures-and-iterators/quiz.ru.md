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
updated: 2026-12-08
---

# Квиз: 10 · Замыкания и итераторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `v.iter().map(|x| x * 2);` без потребителя:

- A) Паникует
- B) Ничего не вычисляет
- C) Меняет `v`
- D) Возвращает `Vec`

<details><summary>Ответ</summary>

**B.** Адаптеры ленивы.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `into_iter()` у `Vec<String>` даёт:

- A) `&mut String`
- B) `&str`
- C) `String`
- D) `&String`

<details><summary>Ответ</summary>

**C.** Вектор поглощается.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `(1..4).sum::<i32>()`:

- A) 10
- B) 3
- C) 24
- D) 6

<details><summary>Ответ</summary>

**D.** 1 + 2 + 3.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Замыкание отдаёт захваченную `String`:

- A) Только `FnOnce`
- B) `Fn`
- C) `FnMut`
- D) Не компилируется

<details><summary>Ответ</summary>

**A.** Второй раз отдавать нечего.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `move`-замыкание, которое только читает:

- A) Ничего
- B) Реализует `Fn`
- C) Только `FnOnce`
- D) Только `FnMut`

<details><summary>Ответ</summary>

**B.** Трейт определяется телом.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `collect::<BTreeMap<_,_>>()` с повторным ключом:

- A) Паника
- B) Обе пары
- C) Остаётся последнее значение
- D) Остаётся первое

<details><summary>Ответ</summary>

**C.** Вставка перезаписывает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Две разные ветви возвращают разные замыкания:

- A) Хватит `impl Fn`
- B) Нужен `unsafe`
- C) Это невозможно
- D) Нужен `Box<dyn Fn>`

<details><summary>Ответ</summary>

**D.** `impl Fn` — один тип.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `size_of` замыкания, захватившего по значению два `u64`:

- A) 16
- B) 8
- C) 0
- D) 24

<details><summary>Ответ</summary>

**A.** Два поля по 8 байт.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `zip` из 6 и 3 элементов даёт:

- A) Паника
- B) 3 пары
- C) 6 пар
- D) 9 пар

<details><summary>Ответ</summary>

**B.** До конца короткого.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Замыкание меняет `job.runs`, а читается `job.name`:

- A) Нужен `RefCell`
- B) Нужен `move`
- C) Разрешено
- D) Ошибка заимствования

<details><summary>Ответ</summary>

**C.** Захвачено только поле.
→ [Экспертная теория](expert.ru.md)

</details>
