---
title: "07 · Тестирование: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 07-testing
part: 1
tags: [rust, testing, cargo-test, doctest, clippy]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 07 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Код, который проверяется только запуском вручную, ломается незаметно. В [модуле 05](../05-error-handling/basics.ru.md) функции возвращали `Result`, а в [модуле 06](../06-modules-and-crates/basics.ru.md) код раскладывался по модулям: тесты опираются на то и другое. Модуль показывает встроенное тестирование Rust: `#[test]`, `assert!`, `cargo test`. К концу модуля читатель умеет:

- писать модульные тесты в модуле `#[cfg(test)]`;
- читать отчёт о падении `assert_eq!`;
- проверять паники (`should_panic`), возвращать `Result` и пропускать тесты (`ignore`);
- отличать модульные, интеграционные тесты и тесты документации.

## Модель: контрольные примеры рядом с кодом

**Тест** — функция с атрибутом `#[test]`, которая вызывает проверяемый код и сравнивает результат с ожиданием; проходит, если не паникует. Аналогия: контрольный пример, записанный рядом с формулой. `assert!` и `assert_eq!` вызывают панику с понятным сообщением (обе стороны сравнения). Три места для тестов: **модульные** лежат в самом файле в модуле `#[cfg(test)]` (в обычную сборку не попадают) и видят приватное; **интеграционные** лежат в папке `tests/` и видят только публичный интерфейс, как внешний пользователь; **тесты документации** — примеры кода в комментариях `///`, которые тоже выполняются.

```mermaid
flowchart LR
  C["cargo test"] --> U["unit: #[cfg(test)] mod tests in src/"]
  C --> I["integration: tests/*.rs (public API only)"]
  C --> DT["doc-tests: examples in ///"]
  U & I & DT --> R["report: ok / FAILED / ignored"]
```

## Unit-тесты

Примеры этого раздела — файл библиотеки; ниже показан вывод запуска тестов.

```rust
pub fn slug(title: &str) -> String {
    title
        .to_lowercase()
        .split_whitespace()
        .collect::<Vec<_>>()
        .join("-")
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn joins_words_with_dashes() {
        assert_eq!(slug("Hello Rust World"), "hello-rust-world");
    }

    #[test]
    fn empty_title_gives_empty_slug() {
        assert!(slug("   ").is_empty());
    }
}
```

```text

running 2 tests
test tests::empty_title_gives_empty_slug ... ok
test tests::joins_words_with_dashes ... ok

test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

`#[cfg(test)]` исключает модуль из обычной сборки.

## Падение теста

```rust
fn double(x: i32) -> i32 {
    x + 2 // a bug
}

#[test]
fn doubles() {
    assert_eq!(double(5), 10, "input was {}", 5);
}
```

```text

running 1 test
test doubles ... FAILED

failures:

---- doubles stdout ----

thread 'doubles' panicked at lib.rs:7:5:
assertion `left == right` failed: input was 5
  left: 7
 right: 10
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace

failures:
    doubles

test result: FAILED. 0 passed; 1 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

`assert_eq!` печатает обе стороны, а дополнительные аргументы дают пояснение.

## Паника, Result и пропуск

```rust
fn divide(a: i32, b: i32) -> i32 {
    a / b
}

#[test]
#[should_panic(expected = "divide by zero")]
fn rejects_zero() {
    divide(1, std::hint::black_box(0));
}

#[test]
fn can_return_result() -> Result<(), std::num::ParseIntError> {
    let n: i32 = "42".parse()?;
    assert!(matches!(n, 40..=49));
    Ok(())
}

#[test]
#[ignore = "needs a database"]
fn slow_integration() {
    unreachable!();
}
```

```text

running 3 tests
test can_return_result ... ok
test rejects_zero - should panic ... ok
test slow_integration ... ignored, needs a database

test result: ok. 2 passed; 0 failed; 1 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

Всегда указывайте `expected` у `should_panic`: иначе тест пройдёт при любой панике. Пропущенные тесты запускают с `cargo test -- --ignored`.

## Сценарий: три вида тестов в одном пакете

`cargo test` запускает сразу три вида тестов: модульные (внутри `src`), интеграционные (папка `tests/`) и тесты документации (примеры в `///`). Пакет `learn` с функцией `slug`:

`src/lib.rs`:

```rust
/// Turns a title into a URL slug.
///
/// ```
/// assert_eq!(learn::slug("Hello Rust"), "hello-rust");
/// ```
pub fn slug(title: &str) -> String {
    title.to_lowercase().split_whitespace().collect::<Vec<_>>().join("-")
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn empty_title_gives_empty_slug() {
        assert!(slug("   ").is_empty());
    }
}
```

`tests/public_api.rs`:

```rust
// An integration test: a separate crate that sees only the public API.
use learn::slug;

#[test]
fn collapses_whitespace() {
    assert_eq!(slug("  many   spaces here "), "many-spaces-here");
}
```

```text
     Running unittests src/lib.rs
running 1 test
test tests::empty_title_gives_empty_slug ... ok
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out

     Running tests/public_api.rs
running 1 test
test collapses_whitespace ... ok
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out

   Doc-tests learn
running 1 test
test src/lib.rs - slug (line 3) ... ok
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out
```

### Разбор

- Модульный тест лежит рядом с кодом в модуле `#[cfg(test)]` и видит приватные функции через `use super::*`.
- Интеграционный тест из `tests/` — отдельный крейт: он подключает пакет как внешний (`use learn::slug`) и видит только публичный интерфейс, поэтому проверяет то, чем пользуются клиенты.
- Пример в комментарии `///` внутри блока кода компилируется и выполняется как тест: документация не устареет, пока `cargo test` проходит.
- Запуск по имени: `cargo test collapses` выбирает тесты, в имени которых есть эта строка; остальные помечаются как отфильтрованные.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| проверить внутреннюю функцию | модульный тест рядом с кодом | интеграционный тест |
| проверить публичный интерфейс так, как его видит клиент | `tests/*.rs` | модульный тест с `use super::*` |
| пример использования, который не устареет | тест документации (`///`) | пример в README |
| проверить, что функция паникует | `#[should_panic(expected = ...)]` | `should_panic` без `expected` |
| долгий тест (база, сеть) | `#[ignore = "причина"]` | всегда запускать |
| тест, использующий `?` | тест, возвращающий `Result` | `unwrap` во всех строках |

Сравнение с аналогами: Встроенный фреймворк проще, чем xUnit в [C#](../../../csharp/modules/16-testing-unit/overview.ru.md): не нужны пакеты и раннер, а тесты документации не имеют аналога. По сравнению с [Go](../../../golang/modules/07-testing/basics.ru.md) тесты лежат в том же файле, а не в `*_test.go`. Общие принципы — в [проектировании для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему у `#[should_panic]` нужно указывать `expected`?
2. Где должен лежать тест, который проверяет приватную функцию, и где тест публичного интерфейса?
3. Что делает `cargo test -- --ignored`?

<details>
<summary>Ответы</summary>

1. Без `expected` тест пройдёт при любой панике, в том числе вызванной другой ошибкой; `expected = "divide by zero"` проверяет текст сообщения.
2. Приватную функцию проверяют в модульном тесте внутри файла (`#[cfg(test)]`, `use super::*`), публичный интерфейс — в `tests/*.rs`, где виден только `pub`.
3. Запускает только тесты, помеченные `#[ignore]` (например, долгие или требующие базы данных); обычный `cargo test` их пропускает.

</details>

## Итоги

- Тест — функция с `#[test]`; проходит, если не паникует; `cargo test` запускает все виды тестов.
- Модульные тесты лежат в `#[cfg(test)] mod tests` и видят приватное; интеграционные — в `tests/` и видят только публичное.
- Примеры в `///` выполняются как тесты документации.
- `assert_eq!` показывает обе стороны сравнения и принимает пояснение; `should_panic` всегда с `expected`.
- Тест может возвращать `Result` (чтобы использовать `?`) и помечаться `#[ignore = "причина"]`; запуск по имени — `cargo test часть_имени`.

**Дальше:** как писать код, работающий с разными типами, — трейты и обобщения — в [модуле 08](../08-traits-and-generics/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
