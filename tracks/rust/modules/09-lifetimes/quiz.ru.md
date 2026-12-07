---
title: "Квиз: 09 · Времена жизни"
lang: ru
track: rust
kind: module
doc: quiz
slug: 09-lifetimes
part: 2
tags: [rust, lifetimes, borrowing, references]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Квиз: 09 · Времена жизни

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `fn f(s: &str) -> &str`:

- A) Результат владеет данными
- B) Результат связан с `s`
- C) Результат `'static`
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Второе правило опускания.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Тип строкового литерала:

- A) `&str` с временем жизни функции
- B) `char[]`
- C) `&'static str`
- D) `String`

<details><summary>Ответ</summary>

**C.** Он лежит в бинарном файле.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `String` удовлетворяет `T: 'static`?

- A) Нет
- B) Только константы
- C) Только в `Box`
- D) Да

<details><summary>Ответ</summary>

**D.** Она ничего не заимствует.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Метод `fn peek(&mut self) -> &str` у `Parser<'a>`:

- A) Результат держит `self` заимствованным
- B) Результат живёт `'a`
- C) Результат `'static`
- D) Не компилируется само объявление

<details><summary>Ответ</summary>

**A.** Опускание берёт `self`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Поток должен читать локальный `Vec` без копии:

- A) `unsafe` обязателен
- B) `thread::scope`
- C) `thread::spawn` с `&`
- D) `'static` на переменной

<details><summary>Ответ</summary>

**B.** Область гарантирует завершение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Структура с полем `&'a str`:

- A) Продлевает жизнь строки
- B) Требует `Rc`
- C) Не переживёт строку
- D) Копирует строку

<details><summary>Ответ</summary>

**C.** Это заимствование.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Положить временную ссылку в `Vec<&'static str>` через `&mut`:

- A) Разрешено
- B) Копируется в вечную память
- C) Паника при чтении
- D) Запрещено инвариантностью

<details><summary>Ответ</summary>

**D.** Иначе появилась бы висячая ссылка.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `'long: 'short` означает:

- A) `'long` переживает `'short`
- B) `'short` переживает `'long`
- C) Они равны
- D) Это наследование типов

<details><summary>Ответ</summary>

**A.** Читается слева направо.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Структуру со ссылкой на своё же поле:

- A) Делается через `derive`
- B) Обычными ссылками не выразить
- C) Достаточно `'a`
- D) Достаточно `'static`

<details><summary>Ответ</summary>

**B.** Перемещение сделало бы ссылку недействительной.
→ [Экспертная теория](expert.ru.md)

</details>
