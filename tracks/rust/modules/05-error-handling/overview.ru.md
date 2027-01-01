---
title: "05 · Обработка ошибок"
lang: ru
track: rust
kind: module
doc: overview
slug: 05-error-handling
part: 1
levels: [1, 2, 3, 4]
tags: [rust, error-handling, result, thiserror, anyhow, panic]
versions: "Rust 1.100; edition 2024; thiserror 2.0.21; anyhow 1.0.105"
status: draft
updated: 2026-12-07
---

# 05 · Обработка ошибок

🌐 **Русский** · [English](overview.en.md)

> В Rust нет исключений: ожидаемая неудача — это значение `Result`, которое нельзя случайно принять за успех. `panic!` — для ошибок в самой программе.

## Коротко

`Result`, оператор `?`, свои типы, `thiserror`, `anyhow` и поведение паники проверены запуском на Rust 1.100.1.

## Ключевые идеи

- `Result<T, E>` — успех или ошибка.
- `?` возвращает ошибку вызывающему.
- Паника — для нарушенных предположений.
- Библиотеке нужны типы ошибок, приложению — контекст.
- Ошибку обрабатывают один раз.

## Минимальный пример

```rust
use std::num::ParseIntError;

fn sum(a: &str, b: &str) -> Result<i64, ParseIntError> {
    let x: i64 = a.parse()?; // on Err: return it right away
    let y: i64 = b.parse()?;
    Ok(x + y)
}

fn main() {
    println!("{:?}", sum("2", "3"));
    println!("{:?}", sum("2", "x"));
}
```

```text
Ok(5)
Err(ParseIntError { kind: InvalidDigit })
```

## Когда использовать и когда нет

| Ситуация | Что использовать |
|---|---|
| Файл не найден, неверный ввод | `Result` |
| Значения просто нет | `Option` |
| Нарушен инвариант программы | `panic!`, `assert!` |
| Библиотека | свой `enum`, часто через `thiserror` |
| Приложение | `anyhow` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Result, ?, panic |
| [2. Продвинутая теория](advanced.ru.md) | свои типы ошибок, thiserror, anyhow |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 05-error-handling level 5` |
| 6. Тесты | пока не создан — `/learn rust 05-error-handling level 6` |

## Связанные материалы

- [03 · Структуры, перечисления, шаблоны](../../modules/03-structs-enums-and-patterns/overview.ru.md)
- [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)
- [Тестирование в Rust](../07-testing/overview.ru.md)
- [Ввод-вывод и serde в Rust](../14-io-and-serde/overview.ru.md)
- [Проектирование и идиомы Rust](../20-design-and-idioms/overview.ru.md)
- [05 · Ошибки и проверка входа (Rust web)](../../../rust-web/modules/05-errors-and-validation/overview.ru.md)
- [04 · Ошибки для пользователя (Rust CLI)](../../../rust-cli/modules/04-errors/overview.ru.md)
