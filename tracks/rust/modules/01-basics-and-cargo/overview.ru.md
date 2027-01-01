---
title: "01 · Основы и Cargo"
lang: ru
track: rust
kind: module
doc: overview
slug: 01-basics-and-cargo
part: 1
levels: [1, 2, 3, 4]
tags: [rust, cargo, types, control-flow]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 01 · Основы и Cargo

🌐 **Русский** · [English](overview.en.md)

> Rust ловит на компиляции то, что другие языки пропускают в runtime: изменение неизменяемого, неявные преобразования, забытый случай в `match`. Cargo берёт на себя сборку и зависимости.

## Коротко

Примеры, сообщения компилятора и поведение при переполнении получены на Rust 1.100.1, edition 2024.

## Ключевые идеи

- Переменные неизменяемы, пока не сказано `mut`.
- Нет неявных числовых преобразований.
- Почти всё — выражение, имеющее значение.
- `match` обязан покрывать все случаи.
- Переполнение — ошибка, а не обычное поведение.

## Минимальный пример

```rust
fn describe(n: i32) -> &'static str {
    match n {
        0 => "zero",
        1 | 2 => "small",
        3..=9 => "medium",
        x if x < 0 => "negative",
        _ => "large",
    }
}

fn main() {
    for n in [0, 2, 5, -4, 100] {
        print!("{} ", describe(n));
    }
    println!();
}
```

```text
zero small medium negative large 
```

## Когда использовать и когда нет

| Задача | Подходит ли Rust |
|---|---|
| Высокая и предсказуемая производительность | да |
| Системные утилиты, встраиваемый код, WebAssembly | да |
| Быстрый прототип | обычно есть языки проще |
| Скрипт на один раз | обычно нет |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Cargo, переменные, типы, управление потоком |
| [2. Продвинутая теория](advanced.ru.md) | переполнения, преобразования, профили сборки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 01-basics-and-cargo level 5` |
| 6. Тесты | пока не создан — `/learn rust 01-basics-and-cargo level 6` |

## Связанные материалы

- [Основы Go](../../../golang/modules/01-basics-and-toolchain/overview.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)
- [Владение и заимствование в Rust](../02-ownership-and-borrowing/overview.ru.md)
- [Модули и крейты в Rust](../06-modules-and-crates/overview.ru.md)
- [01 · Первая утилита (Rust CLI)](../../../rust-cli/modules/01-first-tool/overview.ru.md)
