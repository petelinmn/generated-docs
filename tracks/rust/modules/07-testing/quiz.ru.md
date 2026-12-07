---
title: "Квиз: 07 · Тестирование"
lang: ru
track: rust
kind: module
doc: quiz
slug: 07-testing
part: 1
tags: [rust, testing, cargo-test, doctest, clippy]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Квиз: 07 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Тест приватной функции пишут:

- A) В doc-тесте
- B) В модуле внутри того же файла
- C) В `tests/`
- D) Нельзя протестировать

<details><summary>Ответ</summary>

**B.** Дочерний модуль видит приватное.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `assert!(false)` в тесте:

- A) Предупреждение
- B) Тест пропускается
- C) Паника, тест падает
- D) Возвращает `Err`

<details><summary>Ответ</summary>

**C.** Утверждения паникуют.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Где лежат интеграционные тесты?

- A) `src/tests/`
- B) `test/`
- C) `benches/`
- D) `tests/`

<details><summary>Ответ</summary>

**D.** Каждый файл — отдельный крейт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `cargo test private` запустит:

- A) Тесты с `private` в имени
- B) Только приватные функции
- C) Файл `private.rs`
- D) Ничего

<details><summary>Ответ</summary>

**A.** Это фильтр по подстроке.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Блок кода в `///` у библиотечной функции:

- A) Игнорируется
- B) Компилируется и запускается тестами
- C) Только отображается
- D) Проверяется `clippy`

<details><summary>Ответ</summary>

**B.** Это doc-тест.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `cargo fmt --check` ничего не вывел:

- A) Файлов нет
- B) Нужно `--write`
- C) Код отформатирован
- D) Команда не работает

<details><summary>Ответ</summary>

**C.** Различия он бы показал.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Два теста пишут в один файл и иногда падают:

- A) Ошибка компилятора
- B) `assert` недетерминирован
- C) Нужен `#[ignore]` всегда
- D) Они идут параллельно

<details><summary>Ответ</summary>

**D.** Дайте каждому свой путь.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Аргумент `--test-threads=1` ставят:

- A) После `--`
- B) Перед `test`
- C) В `Cargo.toml`
- D) Вместо `test`

<details><summary>Ответ</summary>

**A.** Он для тестовой программы.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Для проверки `unsafe`-кода на UB:

- A) `cargo doc`
- B) Miri
- C) `rustfmt`
- D) `cargo tree`

<details><summary>Ответ</summary>

**B.** Это интерпретатор с проверками.
→ [Экспертная теория](expert.ru.md)

</details>
