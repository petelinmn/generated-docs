---
title: "08 · Async в трейтах и замыканиях"
lang: ru
track: rust-async
kind: module
doc: overview
slug: 08-async-traits-and-closures
part: 2
levels: [1, 2, 3, 4]
tags: [rust, async-traits, async-closures, trait-objects, send]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 08 · Async в трейтах и замыканиях

🌐 **Русский** · [English](overview.en.md)

> `async fn` в трейте работает напрямую для обобщённого кода. Для `dyn` и для запуска в другом потоке нужны дополнительные средства.

## Коротко

Модуль разбирает асинхронные методы трейтов, трейт-объекты, границу `Send` и асинхронные замыкания.

## Ключевые идеи

- `async fn` в трейте — это метод, возвращающий безымянное будущее.
- Каждая реализация возвращает будущее своего типа и размера, поэтому `dyn` с ним несовместим.
- `async-trait` упаковывает будущее в `Box` и открывает дорогу к `dyn`.
- Для `tokio::spawn` трейт должен обещать `Send`.
- `async |x| …` и `AsyncFn` позволяют замыканию заимствовать окружение.

## Минимальный пример

```rust
trait Supplier {
    async fn price(&self, tea: &str) -> Option<u32>;
}

struct Local;
struct Remote {
    delivery: u32,
}

impl Supplier for Local {
    async fn price(&self, tea: &str) -> Option<u32> {
        (tea == "sencha").then_some(450)
    }
}

impl Supplier for Remote {
    async fn price(&self, tea: &str) -> Option<u32> {
        tokio::time::sleep(std::time::Duration::from_millis(5)).await;
        Some(tea.len() as u32 * 50 + self.delivery)
    }
}

async fn quote<S: Supplier>(supplier: &S, tea: &str) -> String {
    match supplier.price(tea).await {
        Some(price) => format!("{tea}: {price}"),
        None => format!("{tea}: not sold here"),
    }
}

#[tokio::main]
async fn main() {
    println!("{}", quote(&Local, "assam").await);
    println!("{}", quote(&Remote { delivery: 100 }, "assam").await);
}
```

```text
assam: not sold here
assam: 350
```

## Когда использовать и когда нет

| Ситуация | Средство |
|---|---|
| реализация известна при компиляции | `async fn` в трейте |
| список разных реализаций, плагины | `async-trait` |
| библиотечный трейт для многопоточного кода | `-> impl Future + Send` |
| действие передаётся в функцию | `AsyncFn` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `async fn` в трейте, обобщённый код, `dyn` и `async-trait` |
| [2. Продвинутая теория](advanced.ru.md) | граница `Send`, асинхронные замыкания, `AsyncFn` |
| [3. Экспертная теория](expert.ru.md) | во что превращается `async fn`, совместимость с `dyn`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 08-async-traits-and-closures level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 08-async-traits-and-closures level 6` |

## Связанные материалы

- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Трейты и обобщения (Rust)](../../../rust/modules/08-traits-and-generics/overview.ru.md)
- [Состояние и конфигурация (Rust web)](../../../rust-web/modules/04-state-and-configuration/overview.ru.md)
