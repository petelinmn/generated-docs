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
updated: 2026-12-07
---

# Квиз: 06 · Модули и крейты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Варианты `pub enum`:

- A) Видны только внутри крейта
- B) Публичны
- C) Приватны
- D) Требуют `pub` каждый

<details><summary>Ответ</summary>

**B.** Это особенность перечислений.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Файл `src/util.rs` без `mod util;`:

- A) Вызывает ошибку
- B) Становится отдельным крейтом
- C) Не компилируется
- D) Подключается автоматически

<details><summary>Ответ</summary>

**C.** Дерево модулей объявляют явно.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `super::f()` вызывает `f` из:

- A) Корня крейта
- B) Стандартной библиотеки
- C) Текущего модуля
- D) Родительского модуля

<details><summary>Ответ</summary>

**D.** Корень — `crate::`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `serde = "0.2.3"` допускает 0.3.0?

- A) Нет
- B) Да
- C) Только с `cargo update`
- D) Только в release

<details><summary>Ответ</summary>

**A.** Для `0.x` это несовместимо.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Два крейта включили разные features общей зависимости:

- A) Побеждает первый
- B) Включены обе
- C) Две копии крейта
- D) Ошибка сборки

<details><summary>Ответ</summary>

**B.** Объединение features.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что нужно коммитить для воспроизводимой сборки приложения?

- A) `~/.cargo`
- B) Только `Cargo.toml`
- C) `Cargo.lock`
- D) `target/`

<details><summary>Ответ</summary>

**C.** Там точные версии.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `#[cfg(feature = "x")]` при выключенной feature:

- A) Код есть, но не вызывается
- B) Паника при вызове
- C) Возвращает `None`
- D) Код не компилируется в программу

<details><summary>Ответ</summary>

**D.** Это условная компиляция.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 «expected `Value`, found `Value`» обычно означает:

- A) Две версии крейта в графе
- B) Ошибку компилятора
- C) Забытый `use`
- D) Приватный тип

<details><summary>Ответ</summary>

**A.** Типы разных версий различны.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что из этого может выполнить код при сборке?

- A) Ничего
- B) `build.rs` и процедурные макросы
- C) Только тесты
- D) `Cargo.toml`

<details><summary>Ответ</summary>

**B.** Отсюда внимание к зависимостям.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `cargo yank` для версии:

- A) Ломает существующие `Cargo.lock`
- B) Переименовывает крейт
- C) Запрещает новым проектам её выбирать
- D) Удаляет её из реестра

<details><summary>Ответ</summary>

**C.** Уже зафиксированные сборки работают.
→ [Экспертная теория](expert.ru.md)

</details>
