---
title: "Rust"
lang: ru
track: rust
kind: track
doc: overview
slug: rust
tags: [rust, ownership, systems-programming, memory-safety]
versions: "Rust 1.100; edition 2024"
default_level: 4
status: draft
updated: 2026-12-28
---

# Rust

🌐 **Русский** · [English](overview.en.md)

## Коротко

Rust — статически типизированный компилируемый язык без сборщика мусора. Безопасность памяти обеспечивают правила владения (ownership) и заимствования (borrowing), которые проверяет компилятор. Отсюда и сильные стороны (производительность, предсказуемость, отсутствие гонок данных в безопасном коде), и цена — более крутая кривая обучения и долгая компиляция. Сборкой, зависимостями и тестами занимается Cargo.

**Пререквизиты:** любой язык программирования и командная строка. Полезно сравнивать с [Go](../golang/overview.ru.md) и [C#](../csharp/overview.ru.md).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Toolchain | `rustup`; материалы проверены на Rust 1.100.1, edition 2024 |
| Редактор | VS Code с расширением rust-analyzer |
| Форматирование и проверки | `cargo fmt`, `cargo clippy` |
| Код модуля | уровни 1–4 без `code/`: примеры внутри документов |
| Тесты уровня 6 | встроенные `#[test]`, `cargo test` в `code/` |
| Запустить пример | `cargo new learn`, вставить код в `src/main.rs`, `cargo run` |

> Примеры без внешних крейтов — законченные программы, вывод получен запуском под Windows (`x86_64-pc-windows-msvc`). Версии крейтов указаны в модулях, где они используются.

## Дорожная карта

Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы и Cargo](modules/01-basics-and-cargo/overview.ru.md) — `cargo`, переменные, типы, функции, управление потоком
- [02 · Владение и заимствование](modules/02-ownership-and-borrowing/overview.ru.md) — перемещение, `Copy`, ссылки, срезы, правила проверки заимствований
- [03 · Структуры, перечисления, шаблоны](modules/03-structs-enums-and-patterns/overview.ru.md) — `struct`, `impl`, `enum`, `Option`, `match`
- [04 · Коллекции и строки](modules/04-collections-and-strings/overview.ru.md) — `Vec`, `HashMap`, `String` и `&str`, UTF-8
- [05 · Обработка ошибок](modules/05-error-handling/overview.ru.md) — `Result`, `?`, свои типы ошибок, `panic!`, `thiserror`, `anyhow`
- [06 · Модули и крейты](modules/06-modules-and-crates/overview.ru.md) — `mod`, видимость, `use`, зависимости, features, workspaces
- [07 · Тестирование](modules/07-testing/overview.ru.md) — unit, интеграционные и doc-тесты, `cargo test`, `clippy`

### Часть 2. Продвинутые темы

- [08 · Трейты и дженерики](modules/08-traits-and-generics/overview.ru.md) — реализации, ограничения, производные трейты, мономорфизация
- [09 · Времена жизни](modules/09-lifetimes/overview.ru.md) — аннотации, правила опускания, структуры со ссылками, `'static`
- [10 · Замыкания и итераторы](modules/10-closures-and-iterators/overview.ru.md) — `Fn`, `FnMut`, `FnOnce`, адаптеры, свои итераторы
- [11 · Умные указатели](modules/11-smart-pointers/overview.ru.md) — `Box`, `Rc`, `Arc`, `RefCell`, `Weak`, `Drop`, `Cow`
- [12 · Многопоточность](modules/12-concurrency/overview.ru.md) — потоки, каналы, `Mutex`, атомики, `Send` и `Sync`
- [13 · Async и Tokio](modules/13-async-and-tokio/overview.ru.md) — `Future`, `async`/`.await`, задачи, отмена, блокирующий код
- [14 · Ввод-вывод и serde](modules/14-io-and-serde/overview.ru.md) — `Read` и `Write`, файлы, пути, процессы, JSON
- [15 · Веб-сервисы](modules/15-web-services/overview.ru.md) — `axum`, извлекатели, состояние, ошибки, остановка

### Часть 3. Темы для опытных

- [16 · Продвинутая система типов](modules/16-advanced-types/overview.ru.md) — `dyn Trait`, ассоциированные типы, newtype, typestate, `Sized`
- [17 · Макросы](modules/17-macros/overview.ru.md) — `macro_rules!`, гигиена, процедурные макросы
- [18 · Unsafe и FFI](modules/18-unsafe-and-ffi/overview.ru.md) — сырые указатели, инварианты, `extern`, неопределённое поведение
- [19 · Производительность и память](modules/19-performance-and-memory/overview.ru.md) — раскладка типов, аллокации, профили сборки, измерения
- [20 · Проектирование и идиомы](modules/20-design-and-idioms/overview.ru.md) — API крейтов, builder, преобразования, SemVer, типичные ошибки

## Код-ревью

[Задачи на код-ревью](code-review/overview.ru.md) — изменения из PR с заложенными проблемами, темы перемешаны.

## Связанные треки

- [Rust: async и Tokio](../rust-async/overview.ru.md)
- [Rust: веб-сервисы](../rust-web/overview.ru.md)
- [Rust: базы данных](../rust-databases/overview.ru.md)
- [Go](../golang/overview.ru.md) — другой выбор: сборщик мусора и простой язык
- [C#](../csharp/overview.ru.md) и [Python](../python/overview.ru.md) — исключения вместо `Result`, GC вместо владения
- [Linux](../linux/overview.ru.md) — процессы, потоки и память под абстракциями Rust
- [System Design](../system-design/overview.ru.md) — сервисы, которые пишут на Rust
- [Rust: консольные утилиты](../rust-cli/overview.ru.md)
- [Rust: системное программирование](../rust-systems/overview.ru.md)
- [Rust и WebAssembly](../rust-wasm/overview.ru.md)
- [Rust: встраиваемые системы](../rust-embedded/overview.ru.md)

## Источники

- [The Rust Programming Language](https://doc.rust-lang.org/book/)
- [The Rust Reference](https://doc.rust-lang.org/reference/)
- [Standard library](https://doc.rust-lang.org/std/)
- [Release notes](https://doc.rust-lang.org/stable/releases.html)
