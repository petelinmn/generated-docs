---
title: "Квиз: 06 · Модули и крейты"
lang: ru
track: rust
kind: module
doc: quiz
slug: 06-modules-and-crates
part: 1
tags: [rust, modules, crates, cargo, semver, workspaces]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Квиз: 06 · Модули и крейты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Поля `pub struct S { x: i32 }` снаружи модуля:

- A) Видны в тестах других крейтов
- B) Приватны
- C) Публичны
- D) Только для чтения

<details><summary>Ответ</summary>

**B.** `pub` нужен на каждом поле.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Варианты `pub enum`:

- A) Требуют `pub` каждый
- B) Видны только внутри крейта
- C) Публичны
- D) Приватны

<details><summary>Ответ</summary>

**C.** Это особенность перечислений.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Файл `src/util.rs` без `mod util;`:

- A) Подключается автоматически
- B) Вызывает ошибку
- C) Становится отдельным крейтом
- D) Не компилируется

<details><summary>Ответ</summary>

**D.** Дерево модулей объявляют явно.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `super::f()` вызывает `f` из:

- A) Родительского модуля
- B) Корня крейта
- C) Стандартной библиотеки
- D) Текущего модуля

<details><summary>Ответ</summary>

**A.** Корень — `crate::`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `serde = "0.2.3"` допускает 0.3.0?

- A) Только в release
- B) Нет
- C) Да
- D) Только с `cargo update`

<details><summary>Ответ</summary>

**B.** Для `0.x` это несовместимо.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Два крейта включили разные features общей зависимости:

- A) Ошибка сборки
- B) Побеждает первый
- C) Включены обе
- D) Две копии крейта

<details><summary>Ответ</summary>

**C.** Объединение features.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что нужно коммитить для воспроизводимой сборки приложения?

- A) `target/`
- B) `~/.cargo`
- C) Только `Cargo.toml`
- D) `Cargo.lock`

<details><summary>Ответ</summary>

**D.** Там точные версии.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `#[cfg(feature = "x")]` при выключенной feature:

- A) Код не компилируется в программу
- B) Код есть, но не вызывается
- C) Паника при вызове
- D) Возвращает `None`

<details><summary>Ответ</summary>

**A.** Это условная компиляция.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 «expected `Value`, found `Value`» обычно означает:

- A) Приватный тип
- B) Две версии крейта в графе
- C) Ошибку компилятора
- D) Забытый `use`

<details><summary>Ответ</summary>

**B.** Типы разных версий различны.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что из этого может выполнить код при сборке?

- A) `Cargo.toml`
- B) Ничего
- C) `build.rs` и процедурные макросы
- D) Только тесты

<details><summary>Ответ</summary>

**C.** Отсюда внимание к зависимостям.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 `cargo yank` для версии:

- A) Удаляет её из реестра
- B) Ломает существующие `Cargo.lock`
- C) Переименовывает крейт
- D) Запрещает новым проектам её выбирать

<details><summary>Ответ</summary>

**D.** Уже зафиксированные сборки работают.
→ [Экспертная теория](expert.ru.md)

</details>
