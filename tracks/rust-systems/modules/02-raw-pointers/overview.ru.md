---
title: "02 · Сырые указатели"
lang: ru
track: rust-systems
kind: module
doc: overview
slug: 02-raw-pointers
part: 1
levels: [1, 2, 3, 4]
tags: [rust, unsafe, raw-pointers, undefined-behavior, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 02 · Сырые указатели

🌐 **Русский** · [English](overview.en.md)

> Сырой указатель — просто адрес. Компилятор больше не следит, жив ли он, и отвечать за это приходится автору.

## Коротко

Модуль учит читать и писать память по адресу, знать, что считается нарушением, и находить нарушения программой Miri.

## Ключевые идеи

- Создать сырой указатель безопасно, прочитать по нему — `unsafe`.
- `add(1)` сдвигает на один элемент, а не на байт.
- Неопределённое поведение — не «упадёт», а «может быть что угодно».
- У каждого блока `unsafe` пишут, почему он верен: `// SAFETY:`.
- Miri выполняет программу и проверяет каждое обращение.

## Минимальный пример

```rust
fn main() {
    let mut prices = [450_u32, 900, 1200];
    let start: *mut u32 = prices.as_mut_ptr(); // the address of the first element

    // SAFETY: indexes 0..3 are inside the array; nobody else uses it now.
    unsafe {
        println!("first: {}", *start);
        println!("second: {}", *start.add(1)); // one element further, not one byte
        *start.add(2) = 1100;
    }
    println!("{prices:?}");
}
```

```text
first: 450
second: 900
[450, 900, 1100]
```

## Когда применять и когда нет

| Задача | Чем |
|---|---|
| передать данные функции | ссылкой |
| связный список, дерево | `Box`, `Rc` или индексы в `Vec` |
| своя структура данных | сырыми указателями внутри безопасной обёртки |
| вызвать C | сырыми указателями |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | создать, прочитать, сдвинуть; неопределённое поведение; Miri |
| [2. Продвинутая теория](advanced.ru.md) | read, write и drop, NonNull, неинициализированная память |
| [3. Экспертная теория](expert.ru.md) | правила указателей, происхождение, список UB, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-systems 02-raw-pointers level 5` |
| 6. Тесты | пока не создан — `/learn rust-systems 02-raw-pointers level 6` |

## Связанные материалы

- [Память и размещение](../01-memory-layout/overview.ru.md)
- [Безопасные обёртки](../03-safe-abstractions/overview.ru.md)
- [Unsafe и FFI](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
