---
title: "Квиз: 03 · Структуры, перечисления, шаблоны"
lang: ru
track: rust
kind: module
doc: quiz
slug: 03-structs-enums-and-patterns
part: 1
tags: [rust, struct, enum, pattern-matching, option]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Квиз: 03 · Структуры, перечисления, шаблоны

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `Some(5) + 1`:

- A) Паника
- B) Ошибка компиляции
- C) `Some(6)`
- D) 6

<details><summary>Ответ</summary>

**B.** `Option` — не число.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Добавили вариант в `enum`, а в `match` нет `_`:

- A) Вариант игнорируется
- B) Предупреждение
- C) Ошибка компиляции
- D) Паника при запуске

<details><summary>Ответ</summary>

**C.** Компилятор покажет все такие места.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `let Some(x) = value else { … };` — блок `else`:

- A) Возвращает значение для `x`
- B) Необязателен
- C) Выполняется всегда
- D) Должен покинуть текущий поток

<details><summary>Ответ</summary>

**D.** `return`, `break`, `panic!`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `None::<i32>.unwrap_or_default()`:

- A) 0
- B) Паника
- C) `None`
- D) -1

<details><summary>Ответ</summary>

**A.** Значение по умолчанию для `i32`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `[first, .., last]` совпадёт с `[1]`:

- A) Паника
- B) Нет, нужно минимум два
- C) Да, `first == last`
- D) Да, `last` пуст

<details><summary>Ответ</summary>

**B.** Это два разных элемента.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `if let Some(s) = &user.name` — что с `name`:

- A) Копируется
- B) Обнуляется
- C) Остаётся на месте
- D) Перемещается

<details><summary>Ответ</summary>

**C.** `s` — ссылка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `Some(4).filter(\|n\| *n > 10)`:

- A) `Some(4)`
- B) `false`
- C) Паника
- D) `None`

<details><summary>Ответ</summary>

**D.** Условие не выполнено.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `size_of::<Option<&u8>>()` на 64-битной машине:

- A) 8
- B) 9
- C) 16
- D) 4

<details><summary>Ответ</summary>

**A.** Метка не нужна.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Ветвь с guard при проверке исчерпываемости:

- A) Делает `match` неисчерпывающим всегда
- B) Не учитывается
- C) Учитывается полностью
- D) Запрещает `_`

<details><summary>Ответ</summary>

**B.** Условие может быть ложным.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `#[non_exhaustive]` на публичном `enum`:

- A) Скрывает варианты
- B) Действует только внутри крейта
- C) Внешние крейты обязаны иметь `_`
- D) Запрещает `match`

<details><summary>Ответ</summary>

**C.** Новые варианты не будут ломающими.
→ [Экспертная теория](expert.ru.md)

</details>
