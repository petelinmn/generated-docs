---
title: "03 · Структуры, перечисления, шаблоны"
lang: ru
track: rust
kind: module
doc: overview
slug: 03-structs-enums-and-patterns
part: 1
levels: [1, 2, 3, 4]
tags: [rust, struct, enum, pattern-matching, option]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-04
---

# 03 · Структуры, перечисления, шаблоны

🌐 **Русский** · [English](overview.en.md)

> `enum` в Rust хранит разные данные в разных вариантах, а `match` обязан разобрать их все. Вместо `null` — `Option`.

## Коротко

Методы, перечисления с данными, шаблоны, `Option` и размеры типов проверены запуском на Rust 1.100.1.

## Ключевые идеи

- `struct` объединяет поля, `enum` выбирает один из вариантов.
- Методы пишут в `impl`; `self` показывает, что метод делает со значением.
- Отсутствие значения — `Option<T>`, а не `null`.
- `match` исчерпывающий.
- Недопустимые состояния лучше не выражать типами.

## Минимальный пример

```rust
#[derive(Debug)]
enum Shape {
    Circle { radius: f64 },
    Rect { w: f64, h: f64 },
    Empty,
}

impl Shape {
    fn area(&self) -> f64 {
        match self {
            Shape::Circle { radius } => std::f64::consts::PI * radius * radius,
            Shape::Rect { w, h } => w * h,
            Shape::Empty => 0.0,
        }
    }
}

fn main() {
    let shapes = [
        Shape::Circle { radius: 1.0 },
        Shape::Rect { w: 2.0, h: 3.0 },
        Shape::Empty,
    ];
    for s in &shapes {
        println!("{s:?} -> {:.2}", s.area());
    }
}
```

```text
Circle { radius: 1.0 } -> 3.14
Rect { w: 2.0, h: 3.0 } -> 6.00
Empty -> 0.00
```

## Когда использовать и когда нет

| Данные | Тип |
|---|---|
| Все поля есть одновременно | `struct` |
| Один из нескольких вариантов | `enum` |
| Значения может не быть | `Option<T>` |
| Тот же тип, другой смысл | newtype `struct Id(u64)` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | struct, impl, enum, Option, match |
| [2. Продвинутая теория](advanced.ru.md) | комбинаторы Option, привязки, раскладка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 03-structs-enums-and-patterns level 5` |
| 6. Тесты | пока не создан — `/learn rust 03-structs-enums-and-patterns level 6` |

## Связанные материалы

- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [Структуры и методы в Go](../../../golang/modules/03-functions-structs-methods/overview.ru.md)
- [Обработка ошибок в Rust](../05-error-handling/overview.ru.md)
- [Трейты и дженерики в Rust](../08-traits-and-generics/overview.ru.md)
