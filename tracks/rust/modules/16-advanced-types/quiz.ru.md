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
updated: 2026-12-07
---

# Квиз: 16 · Продвинутая система типов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько реализаций трейта с ассоциированным типом возможно для одного типа?

- A) Ни одной
- B) Одна
- C) По одной на каждый `Item`
- D) Неограниченно

<details><summary>Ответ</summary>

**B.** Для нескольких нужен параметр трейта.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `type UserId = u64; type OrderId = u64;` — перепутанные аргументы:

- A) Предупреждение
- B) Паника
- C) Компилируются
- D) Ошибка типов

<details><summary>Ответ</summary>

**C.** Псевдоним не создаёт тип.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `fn dup(&self) -> Self` в трейте для `dyn`:

- A) Разрешено
- B) Паникует
- C) Выделяет `Box`
- D) Делает трейт несовместимым

<details><summary>Ответ</summary>

**D.** Размер `Self` неизвестен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Вызов `send` у `Connection<Closed>` в typestate:

- A) Ошибка компиляции
- B) Паника
- C) `Err`
- D) Ничего не делает

<details><summary>Ответ</summary>

**A.** Метода у этого типа нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `size_of::<&str>()` на 64-битной системе:

- A) 24
- B) 16
- C) 8
- D) 1

<details><summary>Ответ</summary>

**B.** Адрес и длина.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Есть `impl<T: Debug> Tr for T`, добавляем `impl Tr for u32`:

- A) Общая побеждает
- B) Выбор при выполнении
- C) Конфликт реализаций
- D) Частная побеждает

<details><summary>Ответ</summary>

**C.** Специализации в stable нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Почему `Iterator` не может отдавать `&mut` на свой буфер?

- A) `next` берёт `self`
- B) Нужен `unsafe` всегда
- C) Это не так: может
- D) `Item` не зависит от времени жизни `next`

<details><summary>Ответ</summary>

**D.** Это решает GAT.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Какое из выражений имеет тип `!`?

- A) `panic!()`
- B) `()`
- C) `None`
- D) `Ok(())`

<details><summary>Ответ</summary>

**A.** Управление не возвращается.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `Box<dyn Trait>` в поле структуры без времени жизни означает:

- A) Ошибку
- B) `+ 'static`
- C) `+ '_`
- D) Любое время жизни

<details><summary>Ответ</summary>

**B.** Правило по умолчанию для объектов.
→ [Экспертная теория](expert.ru.md)

</details>
