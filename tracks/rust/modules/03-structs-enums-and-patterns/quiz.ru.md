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
updated: 2026-12-08
---

# Квиз: 03 · Структуры, перечисления, шаблоны

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Метод, изменяющий структуру, принимает:

- A) Ничего
- B) `&mut self`
- C) `&self`
- D) `self: &str`

<details><summary>Ответ</summary>

**B.** Нужна исключительная ссылка.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `Some(5) + 1`:

- A) 6
- B) Паника
- C) Ошибка компиляции
- D) `Some(6)`

<details><summary>Ответ</summary>

**C.** `Option` — не число.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Добавили вариант в `enum`, а в `match` нет `_`:

- A) Паника при запуске
- B) Вариант игнорируется
- C) Предупреждение
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**D.** Компилятор покажет все такие места.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `let Some(x) = value else { … };` — блок `else`:

- A) Должен покинуть текущий поток
- B) Возвращает значение для `x`
- C) Необязателен
- D) Выполняется всегда

<details><summary>Ответ</summary>

**A.** `return`, `break`, `panic!`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `None::<i32>.unwrap_or_default()`:

- A) -1
- B) 0
- C) Паника
- D) `None`

<details><summary>Ответ</summary>

**B.** Значение по умолчанию для `i32`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `[first, .., last]` совпадёт с `[1]`:

- A) Да, `last` пуст
- B) Паника
- C) Нет, нужно минимум два
- D) Да, `first == last`

<details><summary>Ответ</summary>

**C.** Это два разных элемента.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `if let Some(s) = &user.name` — что с `name`:

- A) Перемещается
- B) Копируется
- C) Обнуляется
- D) Остаётся на месте

<details><summary>Ответ</summary>

**D.** `s` — ссылка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `Some(4).filter(|n| *n > 10)`:

- A) `None`
- B) `Some(4)`
- C) `false`
- D) Паника

<details><summary>Ответ</summary>

**A.** Условие не выполнено.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `size_of::<Option<&u8>>()` на 64-битной машине:

- A) 4
- B) 8
- C) 9
- D) 16

<details><summary>Ответ</summary>

**B.** Метка не нужна.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Ветвь с guard при проверке исчерпываемости:

- A) Запрещает `_`
- B) Делает `match` неисчерпывающим всегда
- C) Не учитывается
- D) Учитывается полностью

<details><summary>Ответ</summary>

**C.** Условие может быть ложным.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 `#[non_exhaustive]` на публичном `enum`:

- A) Запрещает `match`
- B) Скрывает варианты
- C) Действует только внутри крейта
- D) Внешние крейты обязаны иметь `_`

<details><summary>Ответ</summary>

**D.** Новые варианты не будут ломающими.
→ [Экспертная теория](expert.ru.md)

</details>
