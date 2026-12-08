---
title: "07 · Тестирование: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 07-testing
part: 1
tags: [rust, testing, cargo-test, doctest, clippy]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 07 · Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Параллельность и вывод

- Тесты выполняются параллельно в потоках одного процесса: общие файлы, переменные окружения и глобальное состояние приводят к нестабильности.
- `cargo test -- --test-threads=1` запускает по одному.
- Вывод успешных тестов скрыт; `-- --nocapture` показывает его.
- Аргументы до `--` получает Cargo, после — тестовая программа.
- `--exact` отключает поиск по подстроке.
- Изменение переменных окружения (`std::env::set_var`) в edition 2024 помечено `unsafe` именно из-за потоков.

> ⚠️ Проверить: 

## Doc-тесты

| Метка блока | Поведение |
|---|---|
| без метки | компилируется и запускается |
| `no_run` | только компилируется |
| `compile_fail` | должен не компилироваться |
| `ignore` | пропускается |
| `should_panic` | должен паниковать |

Строки, начинающиеся с `#`, выполняются, но не показываются в документации. Doc-тесты работают только для библиотечных крейтов.

> ⚠️ Проверить: 

## Дополнительные инструменты

| Инструмент | Назначение |
|---|---|
| `proptest`, `quickcheck` | свойства на случайных данных |
| `criterion` | статистические бенчмарки |
| `mockall` | генерация моков |
| `insta` | снимки вывода |
| `cargo nextest` | быстрый раннер |
| `cargo llvm-cov` | покрытие |
| Miri | поиск неопределённого поведения в `unsafe` |
| `cargo fuzz` | фаззинг (нужен nightly) |

Интеграционный тестовый файл — отдельный крейт, поэтому много файлов замедляют линковку; общие помощники кладут в `tests/common/mod.rs`.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Зачем `#[cfg(test)]`?</summary>

Не включать тесты в обычную сборку.

→ [основы](basics.ru.md#unit-тесты)

</details>

<details><summary>2. Что печатает `assert_eq!`?</summary>

Левое и правое значения.

→ [основы](basics.ru.md#падение-теста)

</details>

<details><summary>3. Зачем `expected` у `should_panic`?</summary>

Чтобы не принять постороннюю панику.

→ [основы](basics.ru.md#паника-result-и-пропуск)

</details>

<details><summary>4. Что видит интеграционный тест?</summary>

Только публичный API.

→ [продвинутая](advanced.ru.md#три-вида-тестов)

</details>

<details><summary>5. Как подменить зависимость?</summary>

Реализовать трейт в тесте.

→ [продвинутая](advanced.ru.md#подмены-через-трейты)

</details>

<details><summary>6. Что делает `-D warnings`?</summary>

Превращает замечания в ошибки.

→ [продвинутая](advanced.ru.md#clippy-и-rustfmt)

</details>

<details><summary>7. Выполняются ли тесты параллельно?</summary>

Да, в потоках.

→ [эксперт](expert.ru.md#параллельность-и-вывод)

</details>

<details><summary>8. Как увидеть вывод успешного теста?</summary>

`-- --nocapture`.

→ [эксперт](expert.ru.md#параллельность-и-вывод)

</details>

<details><summary>9. Что значит `compile_fail`?</summary>

Пример обязан не компилироваться.

→ [эксперт](expert.ru.md#doc-тесты)

</details>

<details><summary>10. Чем ищут неопределённое поведение?</summary>

Miri.

→ [эксперт](expert.ru.md#дополнительные-инструменты)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Обработка ошибок](../../modules/05-error-handling/overview.ru.md)
- [06 · Модули и крейты](../../modules/06-modules-and-crates/overview.ru.md)
- [Тестирование в Go](../../../golang/modules/07-testing/overview.ru.md)
- [Unit-тесты в .NET](../../../csharp/modules/16-testing-unit/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [The Book: testing](https://doc.rust-lang.org/book/ch11-00-testing.html)
- [cargo test](https://doc.rust-lang.org/cargo/commands/cargo-test.html)
- [rustc: tests](https://doc.rust-lang.org/rustc/tests/index.html)
- [rustdoc: documentation tests](https://doc.rust-lang.org/rustdoc/write-documentation/documentation-tests.html)
- [Clippy](https://doc.rust-lang.org/clippy/)
