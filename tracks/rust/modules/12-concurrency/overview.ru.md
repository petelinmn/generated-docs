---
title: "12 · Многопоточность"
lang: ru
track: rust
kind: module
doc: overview
slug: 12-concurrency
part: 2
levels: [1, 2, 3, 4]
tags: [rust, concurrency, threads, synchronization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 12 · Многопоточность

🌐 **Русский** · [English](overview.en.md)

> Гонки данных в безопасном Rust не компилируются: те же правила владения и заимствования, плюс трейты `Send` и `Sync`, проверяют доступ из потоков.

## Коротко

Потоки, каналы, блокировки, атомики и `Send`/`Sync` проверены запуском на Rust 1.100.1.

## Ключевые идеи

- `thread::spawn` требует владеть захваченным; `thread::scope` позволяет заимствовать.
- Каналы передают владение значением.
- `Mutex<T>` защищает данные, а не участок кода.
- `Send` — можно передать в поток, `Sync` — можно разделять по ссылке.
- Взаимные блокировки и логические гонки компилятор не ловит.

## Минимальный пример

```rust
use std::thread;

fn main() {
    let numbers = vec![1, 2, 3, 4, 5, 6];
    let mut total = 0;
    thread::scope(|s| {
        let (left, right) = numbers.split_at(3); // borrowing locals is fine here
        let a = s.spawn(move || left.iter().sum::<i32>());
        let b = s.spawn(move || right.iter().sum::<i32>());
        total = a.join().unwrap() + b.join().unwrap();
    }); // every thread has finished at this point
    println!("{total} {numbers:?}");
}
```

```text
21 [1, 2, 3, 4, 5, 6]
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Распараллелить работу над локальными данными | `thread::scope` |
| Передать задания и результаты | `mpsc` |
| Общее изменяемое состояние | `Mutex`, `RwLock` |
| Счётчик или флаг | атомики |
| Много ожидания ввода-вывода | async |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | потоки, каналы, Mutex |
| [2. Продвинутая теория](advanced.ru.md) | Send и Sync, атомики, Condvar |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 12-concurrency level 5` |
| 6. Тесты | пока не создан — `/learn rust 12-concurrency level 6` |

## Связанные материалы

- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [10 · Замыкания и итераторы](../../modules/10-closures-and-iterators/overview.ru.md)
- [Многопоточность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [Горутины и каналы в Go](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Конкурентность в Python](../../../python/modules/15-concurrency/overview.ru.md)
- [Async и Tokio в Rust](../13-async-and-tokio/overview.ru.md)
- [Unsafe и FFI в Rust](../18-unsafe-and-ffi/overview.ru.md)
- [03 · Каналы и синхронизация (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.ru.md)
- [06 · Атомики (Rust systems)](../../../rust-systems/modules/06-atomics/overview.ru.md)
