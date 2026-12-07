---
title: "16 · Продвинутая система типов"
lang: ru
track: rust
kind: module
doc: overview
slug: 16-advanced-types
part: 3
levels: [1, 2, 3, 4]
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 16 · Продвинутая система типов

🌐 **Русский** · [English](overview.en.md)

> Система типов Rust позволяет переносить правила предметной области в компиляцию: неверное состояние или перепутанный аргумент становятся ошибкой типов.

## Коротко

Динамическая диспетчеризация, ассоциированные типы, newtype, typestate, `Sized`, GAT и HRTB проверены запуском на Rust 1.100.1.

## Ключевые идеи

- `impl Trait` и дженерики — статическая диспетчеризация, `dyn Trait` — динамическая.
- Ассоциированный тип задаётся реализацией, параметр трейта — вызывающим.
- Newtype различает значения одного представления и обходит правило сироты.
- Typestate делает недопустимые переходы некомпилируемыми.
- Параметры типов по умолчанию `Sized`.

## Минимальный пример

```rust
use std::marker::PhantomData;

struct Closed;
struct Open;

struct Connection<State> {
    log: Vec<&'static str>,
    state: PhantomData<State>, // zero bytes, exists only for the type checker
}

impl Connection<Closed> {
    fn new() -> Self {
        Connection {
            log: vec![],
            state: PhantomData,
        }
    }

    fn open(mut self) -> Connection<Open> {
        self.log.push("open");
        Connection {
            log: self.log,
            state: PhantomData,
        }
    }
}

impl Connection<Open> {
    fn send(&mut self) {
        self.log.push("send");
    }

    fn close(mut self) -> Connection<Closed> {
        self.log.push("close");
        Connection {
            log: self.log,
            state: PhantomData,
        }
    }
}

fn main() {
    let mut connection = Connection::new().open();
    connection.send();
    let closed = connection.close();
    println!("{:?}", closed.log);
}
```

```text
["open", "send", "close"]
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Разные типы в одной коллекции, открытый набор | `Box<dyn Trait>` |
| Закрытый набор вариантов | `enum` |
| Не перепутать идентификаторы и единицы | newtype |
| Запретить порядок вызовов | typestate |
| Не усложнять без нужды | обычная структура и проверка во время выполнения |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | dyn Trait, ассоциированные типы, newtype |
| [2. Продвинутая теория](advanced.ru.md) | typestate, Sized, GAT, HRTB, стирание типов |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 16-advanced-types level 5` |
| 6. Тесты | пока не создан — `/learn rust 16-advanced-types level 6` |

## Связанные материалы

- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [Интерфейсы, структуры и records в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
- [Коллекции и обобщения в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)
- [Проектирование и идиомы Rust](../20-design-and-idioms/overview.ru.md)
