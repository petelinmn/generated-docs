---
title: "11 · Умные указатели"
lang: ru
track: rust
kind: module
doc: overview
slug: 11-smart-pointers
part: 2
levels: [1, 2, 3, 4]
tags: [rust, smart-pointers, reference-counting, interior-mutability]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 11 · Умные указатели

🌐 **Русский** · [English](overview.en.md)

> Умный указатель — это тип, который ведёт себя как ссылка и добавляет поведение: владение в куче, подсчёт ссылок, проверку заимствований во время выполнения.

## Коротко

`Box`, `Rc`, `Arc`, `RefCell`, `Weak`, `Cow` и `Drop` проверены запуском на Rust 1.100.1.

## Ключевые идеи

- `Box` — один владелец, значение в куче.
- `Rc` и `Arc` — несколько владельцев; `Arc` для потоков.
- `RefCell` переносит проверку заимствований на время выполнения.
- Цикл из `Rc` не освобождается; обратные ссылки делают `Weak`.
- `Drop` выполняется детерминированно при выходе из области видимости.

## Минимальный пример

```rust
use std::cell::RefCell;
use std::rc::Rc;

fn main() {
    let log = Rc::new(RefCell::new(Vec::new()));
    let writer = Rc::clone(&log);

    writer.borrow_mut().push("start");
    log.borrow_mut().push("stop");
    println!("{:?}", log.borrow());
}
```

```text
["start", "stop"]
```

## Когда использовать и когда нет

| Задача | Тип |
|---|---|
| Рекурсивный тип, трейт-объект | `Box<T>` |
| Несколько владельцев в одном потоке | `Rc<T>` |
| Несколько владельцев в разных потоках | `Arc<T>` |
| Изменять разделяемое | `Rc<RefCell<T>>`, `Arc<Mutex<T>>` |
| Копировать только при изменении | `Cow<T>` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Box, Rc, RefCell |
| [2. Продвинутая теория](advanced.ru.md) | Weak, Arc, Cow, Deref и Drop |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 11-smart-pointers level 5` |
| 6. Тесты | пока не создан — `/learn rust 11-smart-pointers level 6` |

## Связанные материалы

- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [Память и GC в C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Память и GC в Go](../../../golang/modules/15-memory-and-gc/overview.ru.md)
- [Многопоточность в Rust](../12-concurrency/overview.ru.md)
- [Ввод-вывод и serde в Rust](../14-io-and-serde/overview.ru.md)
- [Продвинутая система типов Rust](../16-advanced-types/overview.ru.md)
- [Unsafe и FFI в Rust](../18-unsafe-and-ffi/overview.ru.md)
- [Производительность и память в Rust](../19-performance-and-memory/overview.ru.md)
- Теория: [среда выполнения и сборка мусора](../../../compilers/modules/09-runtime-and-gc/overview.ru.md) — подсчёт ссылок против трассирующей сборки
- [03 · Безопасные обёртки (Rust systems)](../../../rust-systems/modules/03-safe-abstractions/overview.ru.md)
