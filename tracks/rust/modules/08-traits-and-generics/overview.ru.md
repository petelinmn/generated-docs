---
title: "08 · Трейты и дженерики"
lang: ru
track: rust
kind: module
doc: overview
slug: 08-traits-and-generics
part: 2
levels: [1, 2, 3, 4]
tags: [rust, traits, generics, polymorphism, monomorphization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 08 · Трейты и дженерики

🌐 **Русский** · [English](overview.en.md)

> Трейт описывает поведение, дженерики пишут код для любых типов с этим поведением. По умолчанию всё разрешается на этапе компиляции.

## Коротко

Трейты, ограничения, `dyn Trait`, перегрузка операторов и правило сирот проверены запуском на Rust 1.100.1.

## Ключевые идеи

- Тип реализует трейт явно, через `impl`.
- В дженерике можно только то, что обещают ограничения.
- `impl Trait` и `<T>` — статическая диспетчеризация.
- `dyn Trait` — динамическая, для разнородных коллекций.
- Реализовать чужой трейт для чужого типа нельзя.

## Минимальный пример

```rust
trait Shape {
    fn area(&self) -> f64;

    fn name(&self) -> String {
        "shape".to_string() // a default implementation
    }

    fn describe(&self) -> String {
        format!("{} of area {:.1}", self.name(), self.area())
    }
}

struct Square(f64);
struct Circle(f64);

impl Shape for Square {
    fn area(&self) -> f64 {
        self.0 * self.0
    }
}

impl Shape for Circle {
    fn area(&self) -> f64 {
        std::f64::consts::PI * self.0 * self.0
    }

    fn name(&self) -> String {
        "circle".to_string()
    }
}

fn main() {
    println!("{}", Square(2.0).describe());
    println!("{}", Circle(1.0).describe());
}
```

```text
shape of area 4.0
circle of area 3.1
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Один алгоритм для разных типов | дженерик |
| Разные типы в одной коллекции | `dyn Trait` или `enum` |
| Закрытый набор вариантов | `enum` |
| Добавить методы чужому типу | extension trait |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | трейты, ограничения, derive |
| [2. Продвинутая теория](advanced.ru.md) | dyn Trait, стандартные трейты, правило сирот |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 08-traits-and-generics level 5` |
| 6. Тесты | пока не создан — `/learn rust 08-traits-and-generics level 6` |

## Связанные материалы

- [03 · Структуры, перечисления, шаблоны](../../modules/03-structs-enums-and-patterns/overview.ru.md)
- [Интерфейсы в Go](../../../golang/modules/04-interfaces/overview.ru.md)
- [Дженерики в Go](../../../golang/modules/08-generics-and-iterators/overview.ru.md)
- [Интерфейсы и записи в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
- [Времена жизни в Rust](../09-lifetimes/overview.ru.md)
- [Замыкания и итераторы в Rust](../10-closures-and-iterators/overview.ru.md)
- [Продвинутая система типов Rust](../16-advanced-types/overview.ru.md)
- [Макросы в Rust](../17-macros/overview.ru.md)
- [08 · Async в трейтах и замыканиях (Rust async)](../../../rust-async/modules/08-async-traits-and-closures/overview.ru.md)
- [04 · HAL и выводы GPIO (Rust embedded)](../../../rust-embedded/modules/04-hal-and-gpio/overview.ru.md)
