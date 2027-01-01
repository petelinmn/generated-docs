---
title: "01 · Память и размещение"
lang: ru
track: rust-systems
kind: module
doc: overview
slug: 01-memory-layout
part: 1
levels: [1, 2, 3, 4]
tags: [rust, memory-layout, alignment, repr, stack-and-heap]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Память и размещение

🌐 **Русский** · [English](overview.en.md)

> Компилятор решает, где лежит значение и сколько байтов занимает. Системный программист знает эти решения и при нужде принимает их сам.

## Коротко

Модуль показывает, как значения Rust разложены в памяти: стек и куча, размер, выравнивание, пустые байты между полями.

## Ключевые идеи

- У каждого типа есть размер и выравнивание.
- Rust сам переставляет поля, чтобы сократить пустоты.
- `#[repr(C)]` оставляет порядок, как написан.
- `String` и `Vec` — небольшой заголовок и данные в куче.
- `Option<&T>` не занимает лишнего места.

## Минимальный пример

```rust
use std::mem::{align_of, offset_of, size_of};

#[repr(C)] // keep the order of the fields
struct AsWritten {
    deleted: bool,
    price: u64,
    count: u16,
}

struct Record {
    deleted: bool,
    price: u64,
    count: u16,
}

fn main() {
    println!("u8: {} byte, u64: {} bytes, aligned to {}", size_of::<u8>(), size_of::<u64>(), align_of::<u64>());
    println!("AsWritten: {} bytes", size_of::<AsWritten>());
    println!(
        "  deleted at {}, price at {}, count at {}",
        offset_of!(AsWritten, deleted), offset_of!(AsWritten, price), offset_of!(AsWritten, count)
    );
    println!("Record: {} bytes", size_of::<Record>());
    println!(
        "  price at {}, count at {}, deleted at {}",
        offset_of!(Record, price), offset_of!(Record, count), offset_of!(Record, deleted)
    );
    println!("a million records: {} MB against {} MB", size_of::<AsWritten>(), size_of::<Record>());
}
```

```text
u8: 1 byte, u64: 8 bytes, aligned to 8
AsWritten: 24 bytes
  deleted at 0, price at 8, count at 16
Record: 16 bytes
  price at 0, count at 8, deleted at 10
a million records: 24 MB against 16 MB
```

## Когда применять и когда нет

| Случай | Нужно ли думать о размещении |
|---|---|
| миллионы одинаковых записей | да: каждый байт умножается на миллион |
| вызов C, устройство | да: порядок полей — часть договора |
| обычная программа | нет: компилятор справится |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | стек и куча, размер, выравнивание, заполнение |
| [2. Продвинутая теория](advanced.ru.md) | repr(C), ниши, жирные указатели, чтение байтов |
| [3. Экспертная теория](expert.ru.md) | Layout, упакованные структуры, строки кэша, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-systems 01-memory-layout level 5` |
| 6. Тесты | пока не создан — `/learn rust-systems 01-memory-layout level 6` |

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Производительность и память Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)
