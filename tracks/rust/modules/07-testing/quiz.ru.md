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
updated: 2026-12-08
---

# Квиз: 07 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает функцию тестом?

- A) Возврат `bool`
- B) Атрибут `#[test]`
- C) Префикс `test_`
- D) Расположение в `tests.rs`

<details><summary>Ответ</summary>

**B.** Имя значения не имеет.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Тест приватной функции пишут:

- A) Нельзя протестировать
- B) В doc-тесте
- C) В модуле внутри того же файла
- D) В `tests/`

<details><summary>Ответ</summary>

**C.** Дочерний модуль видит приватное.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `assert!(false)` в тесте:

- A) Возвращает `Err`
- B) Предупреждение
- C) Тест пропускается
- D) Паника, тест падает

<details><summary>Ответ</summary>

**D.** Утверждения паникуют.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Где лежат интеграционные тесты?

- A) `tests/`
- B) `src/tests/`
- C) `test/`
- D) `benches/`

<details><summary>Ответ</summary>

**A.** Каждый файл — отдельный крейт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `cargo test private` запустит:

- A) Ничего
- B) Тесты с `private` в имени
- C) Только приватные функции
- D) Файл `private.rs`

<details><summary>Ответ</summary>

**B.** Это фильтр по подстроке.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Блок кода в `///` у библиотечной функции:

- A) Проверяется `clippy`
- B) Игнорируется
- C) Компилируется и запускается тестами
- D) Только отображается

<details><summary>Ответ</summary>

**C.** Это doc-тест.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `cargo fmt --check` ничего не вывел:

- A) Команда не работает
- B) Файлов нет
- C) Нужно `--write`
- D) Код отформатирован

<details><summary>Ответ</summary>

**D.** Различия он бы показал.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Два теста пишут в один файл и иногда падают:

- A) Они идут параллельно
- B) Ошибка компилятора
- C) `assert` недетерминирован
- D) Нужен `#[ignore]` всегда

<details><summary>Ответ</summary>

**A.** Дайте каждому свой путь.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Аргумент `--test-threads=1` ставят:

- A) Вместо `test`
- B) После `--`
- C) Перед `test`
- D) В `Cargo.toml`

<details><summary>Ответ</summary>

**B.** Он для тестовой программы.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Для проверки `unsafe`-кода на UB:

- A) `cargo tree`
- B) `cargo doc`
- C) Miri
- D) `rustfmt`

<details><summary>Ответ</summary>

**C.** Это интерпретатор с проверками.
→ [Экспертная теория](expert.ru.md)

</details>
