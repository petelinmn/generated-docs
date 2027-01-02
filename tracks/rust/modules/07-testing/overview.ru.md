---
title: "07 · Тестирование"
lang: ru
track: rust
kind: module
doc: overview
slug: 07-testing
part: 1
levels: [1, 2, 3, 4]
tags: [rust, testing, cargo-test, doctest, clippy]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 07 · Тестирование

🌐 **Русский** · [English](overview.en.md)

> Тестирование встроено: функция с `#[test]` — это тест, `cargo test` запускает unit-, интеграционные и документационные тесты. Часть ошибок, которые в других языках ловят тестами, здесь не компилируется.

## Коротко

Прогоны тестов, сообщения о падениях и замечания `clippy` получены на Cargo 1.100.1.

## Ключевые идеи

- Unit-тесты живут рядом с кодом и видят приватное.
- Интеграционные тесты в `tests/` видят только публичный API.
- Примеры в документации тоже запускаются.
- Подмены строят на трейтах.
- `clippy` и `rustfmt` — часть проверки.

## Минимальный пример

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

## Когда использовать и когда нет

| Что проверить | Где |
|---|---|
| Внутреннюю логику | `mod tests` в том же файле |
| Публичный API целиком | `tests/*.rs` |
| Пример для пользователей | doc-тест |
| Производительность | бенчмарк (`criterion`) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | unit-тесты, assert, should_panic |
| [2. Продвинутая теория](advanced.ru.md) | интеграционные и doc-тесты, подмены, clippy |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 07-testing level 5` |
| 6. Тесты | пока не создан — `/learn rust 07-testing level 6` |

## Связанные материалы

- [05 · Обработка ошибок](../../modules/05-error-handling/overview.ru.md)
- [06 · Модули и крейты](../../modules/06-modules-and-crates/overview.ru.md)
- [Тестирование в Go](../../../golang/modules/07-testing/overview.ru.md)
- [Unit-тесты в .NET](../../../csharp/modules/16-testing-unit/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)
- [09 · Тестирование асинхронного кода (Rust async)](../../../rust-async/modules/09-testing-async/overview.ru.md)
- [08 · Тестирование утилит (Rust CLI)](../../../rust-cli/modules/08-testing/overview.ru.md)
- [10 · Тестирование и отладка (Rust Wasm)](../../../rust-wasm/modules/10-testing-and-debugging/overview.ru.md)
- [11 · Тесты и обновление прошивки (Rust embedded)](../../../rust-embedded/modules/11-testing-and-updates/overview.ru.md)
