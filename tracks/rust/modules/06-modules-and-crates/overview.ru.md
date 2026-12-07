---
title: "06 · Модули и крейты"
lang: ru
track: rust
kind: module
doc: overview
slug: 06-modules-and-crates
part: 1
levels: [1, 2, 3, 4]
tags: [rust, modules, crates, cargo, semver, workspaces]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-04
---

# 06 · Модули и крейты

🌐 **Русский** · [English](overview.en.md)

> Крейт — единица компиляции, модули делят его на части и управляют видимостью. По умолчанию всё приватно.

## Коротко

Видимость, раскладка по файлам, features, workspace и дерево зависимостей проверены запуском на Cargo 1.100.1.

## Ключевые идеи

- Всё приватно, пока не сказано `pub`.
- `mod` объявляет модуль, `use` только сокращает путь.
- Дерево модулей задаёт код, а не набор файлов.
- Features только добавляют возможности.
- `Cargo.lock` фиксирует версии.

## Минимальный пример

```rust
mod shop {
    pub mod cart {
        #[derive(Debug)]
        pub struct Item {
            pub name: String,
            price: u32, // private: only this module sees it
        }

        impl Item {
            pub fn new(name: &str, price: u32) -> Self {
                Self {
                    name: name.into(),
                    price: checked(price),
                }
            }

            pub fn price(&self) -> u32 {
                self.price
            }
        }

        fn checked(price: u32) -> u32 {
            price.max(1)
        }
    }
}

use shop::cart::Item;

fn main() {
    let item = Item::new("pen", 0);
    println!("{} {} {item:?}", item.name, item.price());
}
```

```text
pen 1 Item { name: "pen", price: 1 }
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Разбить код на части | модули |
| Переиспользовать в другой программе | библиотечный крейт |
| Несколько связанных крейтов | workspace |
| Необязательная возможность | feature |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | mod, pub, use, библиотека и программа |
| [2. Продвинутая теория](advanced.ru.md) | features, workspaces, версии зависимостей |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 06-modules-and-crates level 5` |
| 6. Тесты | пока не создан — `/learn rust 06-modules-and-crates level 6` |

## Связанные материалы

- [01 · Основы и Cargo](../../modules/01-basics-and-cargo/overview.ru.md)
- [Пакеты и модули в Go](../../../golang/modules/06-packages-and-modules/overview.ru.md)
- [Модули и пакеты в Python](../../../python/modules/04-modules-and-packages/overview.ru.md)
- [Тестирование в Rust](../07-testing/overview.ru.md)
- [Макросы в Rust](../17-macros/overview.ru.md)
- [Проектирование и идиомы Rust](../20-design-and-idioms/overview.ru.md)
