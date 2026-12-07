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
updated: 2026-12-07
---

# Квиз: 20 · Проектирование и идиомы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Для преобразования, которое может не получиться:

- A) `AsRef`
- B) `TryFrom`
- C) `From`
- D) `Into`

<details><summary>Ответ</summary>

**B.** `From` не должен паниковать.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Поле приватно. `Percent(200)` вне модуля:

- A) Возвращает `None`
- B) Работает
- C) Не компилируется
- D) Паникует

<details><summary>Ответ</summary>

**C.** Конструктор кортежа приватен.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Добавили вариант в публичный `enum` без `non_exhaustive`:

- A) minor
- B) patch
- C) Не заметно пользователям
- D) Это major-изменение

<details><summary>Ответ</summary>

**D.** Исчерпывающий `match` ломается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `non_exhaustive` влияет на `match`:

- A) Только в других крейтах
- B) Везде
- C) Только в тестах
- D) Нигде

<details><summary>Ответ</summary>

**A.** Внутри крейта варианты известны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `let _ = Guard::new();`:

- A) Утекает
- B) Охранник уничтожается сразу
- C) Живёт до конца блока
- D) Не создаётся

<details><summary>Ответ</summary>

**B.** Нужно имя `_guard`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Две версии крейта `0.2.0` и `0.3.0` для Cargo:

- A) Одна и та же
- B) Выбирается всегда старшая
- C) Несовместимы
- D) Совместимы

<details><summary>Ответ</summary>

**C.** Левая ненулевая компонента различается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Добавить элемент трейта со значением по умолчанию:

- A) Всегда безопасно
- B) Всегда major
- C) Невозможно
- D) Возможна поломка

<details><summary>Ответ</summary>

**D.** Возможна неоднозначность имён.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Тип сторонней библиотеки в вашей публичной сигнатуре:

- A) Связывает вашу совместимость с его major
- B) Ничего не меняет
- C) Запрещён
- D) Копируется в ваш крейт

<details><summary>Ответ</summary>

**A.** Он часть вашего API.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему вызов `store.record()` в цикле по `store.items()` запрещён?

- A) Это гонка потоков
- B) `items()` заимствует всю структуру
- C) `Vec` нельзя читать
- D) `record` потребляет `store`

<details><summary>Ответ</summary>

**B.** Сигнатура с `&self` не говорит о полях.
→ [Экспертная теория](expert.ru.md)

</details>
