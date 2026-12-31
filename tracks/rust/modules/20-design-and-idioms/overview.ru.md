---
title: "20 · Проектирование и идиомы"
lang: ru
track: rust
kind: module
doc: overview
slug: 20-design-and-idioms
part: 3
levels: [1, 2, 3, 4]
tags: [rust, api-design, idioms, semver, builder]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 20 · Проектирование и идиомы

🌐 **Русский** · [English](overview.en.md)

> Идиоматичный Rust выражает намерение в типах и сигнатурах: кто владеет, что может не получиться, какие значения допустимы.

## Коротко

Сигнатуры, преобразования, builder, инварианты, совместимость и замечания Clippy проверены запуском на Rust 1.100.1.

## Ключевые идеи

- Принимайте заимствованное и общее, возвращайте конкретное и собственное.
- Стандартные трейты вместо своих методов преобразования.
- Приватные поля плюс конструктор защищают инвариант.
- Публичный API — это обещание, измеряемое SemVer.
- `cargo fmt` и `cargo clippy` снимают споры о стиле.

## Минимальный пример

```rust
#[derive(Debug)]
struct Server {
    host: String,
    port: u16,
    workers: usize,
}

struct ServerBuilder {
    host: String,
    port: u16,
    workers: usize,
}

impl Server {
    // Required values go here, optional ones become methods.
    fn builder(host: impl Into<String>) -> ServerBuilder {
        ServerBuilder {
            host: host.into(),
            port: 80,
            workers: 4,
        }
    }
}

impl ServerBuilder {
    fn port(mut self, port: u16) -> Self {
        self.port = port;
        self
    }

    fn workers(mut self, workers: usize) -> Self {
        self.workers = workers;
        self
    }

    fn build(self) -> Result<Server, String> {
        if self.workers == 0 {
            return Err("workers must be positive".into());
        }
        Ok(Server {
            host: self.host,
            port: self.port,
            workers: self.workers,
        })
    }
}

fn main() {
    println!("{:?}", Server::builder("localhost").port(8000).build());
    println!("{:?}", Server::builder("localhost").workers(0).build());
}
```

```text
Ok(Server { host: "localhost", port: 8000, workers: 4 })
Err("workers must be positive")
```

## Когда использовать и когда нет

| Задача | Идиома |
|---|---|
| Преобразование без ошибки | `From` |
| Преобразование с ошибкой | `TryFrom`, `FromStr` |
| Много необязательных параметров | builder |
| Простые данные | `Default` и `..` |
| Освобождение ресурса | тип с `Drop` |
| Метод для чужого типа | extension trait |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сигнатуры, преобразования, builder |
| [2. Продвинутая теория](advanced.ru.md) | инварианты, SemVer, частые ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 20-design-and-idioms level 5` |
| 6. Тесты | пока не создан — `/learn rust 20-design-and-idioms level 6` |

## Связанные материалы

- [05 · Обработка ошибок](../../modules/05-error-handling/overview.ru.md)
- [06 · Модули и крейты](../../modules/06-modules-and-crates/overview.ru.md)
- [16 · Продвинутая система типов](../../modules/16-advanced-types/overview.ru.md)
- [Проектирование и идиомы в Go](../../../golang/modules/19-design-and-idioms/overview.ru.md)
- [Архитектура в C#](../../../csharp/modules/21-architecture/overview.ru.md)
- [Внедрение зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)
- [12 · Проектирование асинхронных программ (Rust async)](../../../rust-async/modules/12-design-patterns/overview.ru.md)
