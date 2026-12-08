---
title: "Квиз: 20 · Проектирование и идиомы"
lang: ru
track: rust
kind: module
doc: quiz
slug: 20-design-and-idioms
part: 3
tags: [rust, api-design, idioms, semver, builder]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Квиз: 20 · Проектирование и идиомы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Лучший тип параметра для чтения списка чисел:

- A) `&mut Vec<u32>`
- B) `&[u32]`
- C) `&Vec<u32>`
- D) `Vec<u32>`

<details><summary>Ответ</summary>

**B.** Принимает срез чего угодно.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Для преобразования, которое может не получиться:

- A) `Into`
- B) `AsRef`
- C) `TryFrom`
- D) `From`

<details><summary>Ответ</summary>

**C.** `From` не должен паниковать.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Поле приватно. `Percent(200)` вне модуля:

- A) Паникует
- B) Возвращает `None`
- C) Работает
- D) Не компилируется

<details><summary>Ответ</summary>

**D.** Конструктор кортежа приватен.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Добавили вариант в публичный `enum` без `non_exhaustive`:

- A) Это major-изменение
- B) minor
- C) patch
- D) Не заметно пользователям

<details><summary>Ответ</summary>

**A.** Исчерпывающий `match` ломается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `non_exhaustive` влияет на `match`:

- A) Нигде
- B) Только в других крейтах
- C) Везде
- D) Только в тестах

<details><summary>Ответ</summary>

**B.** Внутри крейта варианты известны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `let _ = Guard::new();`:

- A) Не создаётся
- B) Утекает
- C) Охранник уничтожается сразу
- D) Живёт до конца блока

<details><summary>Ответ</summary>

**C.** Нужно имя `_guard`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Две версии крейта `0.2.0` и `0.3.0` для Cargo:

- A) Совместимы
- B) Одна и та же
- C) Выбирается всегда старшая
- D) Несовместимы

<details><summary>Ответ</summary>

**D.** Левая ненулевая компонента различается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Добавить элемент трейта со значением по умолчанию:

- A) Возможна поломка
- B) Всегда безопасно
- C) Всегда major
- D) Невозможно

<details><summary>Ответ</summary>

**A.** Возможна неоднозначность имён.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Тип сторонней библиотеки в вашей публичной сигнатуре:

- A) Копируется в ваш крейт
- B) Связывает вашу совместимость с его major
- C) Ничего не меняет
- D) Запрещён

<details><summary>Ответ</summary>

**B.** Он часть вашего API.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему вызов `store.record()` в цикле по `store.items()` запрещён?

- A) `record` потребляет `store`
- B) Это гонка потоков
- C) `items()` заимствует всю структуру
- D) `Vec` нельзя читать

<details><summary>Ответ</summary>

**C.** Сигнатура с `&self` не говорит о полях.
→ [Экспертная теория](expert.ru.md)

</details>
