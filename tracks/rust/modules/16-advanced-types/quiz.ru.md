---
title: "Квиз: 16 · Продвинутая система типов"
lang: ru
track: rust
kind: module
doc: quiz
slug: 16-advanced-types
part: 3
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Квиз: 16 · Продвинутая система типов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Вектор из разных типов с общим трейтом:

- A) `Vec<Trait>`
- B) `Vec<Box<dyn Trait>>`
- C) `Vec<impl Trait>`
- D) `Vec<T>`

<details><summary>Ответ</summary>

**B.** Нужен объект за указателем.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько реализаций трейта с ассоциированным типом возможно для одного типа?

- A) Неограниченно
- B) Ни одной
- C) Одна
- D) По одной на каждый `Item`

<details><summary>Ответ</summary>

**C.** Для нескольких нужен параметр трейта.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `type UserId = u64; type OrderId = u64;` — перепутанные аргументы:

- A) Ошибка типов
- B) Предупреждение
- C) Паника
- D) Компилируются

<details><summary>Ответ</summary>

**D.** Псевдоним не создаёт тип.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `fn dup(&self) -> Self` в трейте для `dyn`:

- A) Делает трейт несовместимым
- B) Разрешено
- C) Паникует
- D) Выделяет `Box`

<details><summary>Ответ</summary>

**A.** Размер `Self` неизвестен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Вызов `send` у `Connection<Closed>` в typestate:

- A) Ничего не делает
- B) Ошибка компиляции
- C) Паника
- D) `Err`

<details><summary>Ответ</summary>

**B.** Метода у этого типа нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `size_of::<&str>()` на 64-битной системе:

- A) 1
- B) 24
- C) 16
- D) 8

<details><summary>Ответ</summary>

**C.** Адрес и длина.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Есть `impl<T: Debug> Tr for T`, добавляем `impl Tr for u32`:

- A) Частная побеждает
- B) Общая побеждает
- C) Выбор при выполнении
- D) Конфликт реализаций

<details><summary>Ответ</summary>

**D.** Специализации в stable нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Почему `Iterator` не может отдавать `&mut` на свой буфер?

- A) `Item` не зависит от времени жизни `next`
- B) `next` берёт `self`
- C) Нужен `unsafe` всегда
- D) Это не так: может

<details><summary>Ответ</summary>

**A.** Это решает GAT.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Какое из выражений имеет тип `!`?

- A) `Ok(())`
- B) `panic!()`
- C) `()`
- D) `None`

<details><summary>Ответ</summary>

**B.** Управление не возвращается.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `Box<dyn Trait>` в поле структуры без времени жизни означает:

- A) Любое время жизни
- B) Ошибку
- C) `+ 'static`
- D) `+ '_`

<details><summary>Ответ</summary>

**C.** Правило по умолчанию для объектов.
→ [Экспертная теория](expert.ru.md)

</details>
