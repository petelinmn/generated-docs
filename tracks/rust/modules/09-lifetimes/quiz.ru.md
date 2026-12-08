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
updated: 2026-12-08
---

# Квиз: 09 · Времена жизни

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `fn f(a: &str, b: &str) -> &str` без аннотаций:

- A) Компилируется с копированием
- B) Не компилируется
- C) Берёт время жизни `a`
- D) Берёт `'static`

<details><summary>Ответ</summary>

**B.** Правила не выбирают источник.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `fn f(s: &str) -> &str`:

- A) Ошибка
- B) Результат владеет данными
- C) Результат связан с `s`
- D) Результат `'static`

<details><summary>Ответ</summary>

**C.** Второе правило опускания.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Тип строкового литерала:

- A) `String`
- B) `&str` с временем жизни функции
- C) `char[]`
- D) `&'static str`

<details><summary>Ответ</summary>

**D.** Он лежит в бинарном файле.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `String` удовлетворяет `T: 'static`?

- A) Да
- B) Нет
- C) Только константы
- D) Только в `Box`

<details><summary>Ответ</summary>

**A.** Она ничего не заимствует.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Метод `fn peek(&mut self) -> &str` у `Parser<'a>`:

- A) Не компилируется само объявление
- B) Результат держит `self` заимствованным
- C) Результат живёт `'a`
- D) Результат `'static`

<details><summary>Ответ</summary>

**B.** Опускание берёт `self`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Поток должен читать локальный `Vec` без копии:

- A) `'static` на переменной
- B) `unsafe` обязателен
- C) `thread::scope`
- D) `thread::spawn` с `&`

<details><summary>Ответ</summary>

**C.** Область гарантирует завершение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Структура с полем `&'a str`:

- A) Копирует строку
- B) Продлевает жизнь строки
- C) Требует `Rc`
- D) Не переживёт строку

<details><summary>Ответ</summary>

**D.** Это заимствование.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Положить временную ссылку в `Vec<&'static str>` через `&mut`:

- A) Запрещено инвариантностью
- B) Разрешено
- C) Копируется в вечную память
- D) Паника при чтении

<details><summary>Ответ</summary>

**A.** Иначе появилась бы висячая ссылка.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `'long: 'short` означает:

- A) Это наследование типов
- B) `'long` переживает `'short`
- C) `'short` переживает `'long`
- D) Они равны

<details><summary>Ответ</summary>

**B.** Читается слева направо.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Структуру со ссылкой на своё же поле:

- A) Достаточно `'static`
- B) Делается через `derive`
- C) Обычными ссылками не выразить
- D) Достаточно `'a`

<details><summary>Ответ</summary>

**C.** Перемещение сделало бы ссылку недействительной.
→ [Экспертная теория](expert.ru.md)

</details>
