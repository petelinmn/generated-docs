---
title: "01 · Память и размещение: продвинутая теория"
lang: ru
track: rust-systems
kind: module
doc: advanced
slug: 01-memory-layout
part: 1
tags: [rust, memory-layout, alignment, repr, stack-and-heap]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Память и размещение: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Жирные указатели

Ссылка на число — один адрес. Ссылке на срез нужен ещё размер, ссылке на трейт — таблица методов:

```rust
use std::fmt::Display;

fn main() {
    println!("&u64          {}", size_of::<&u64>());
    println!("&[u64]        {}  address + length", size_of::<&[u64]>());
    println!("&str          {}  address + length", size_of::<&str>());
    println!("&dyn Display  {}  address + table of methods", size_of::<&dyn Display>());
    println!("String        {}  address + length + capacity", size_of::<String>());
    println!("Box<str>      {}  address + length", size_of::<Box<str>>());
}
```

```text
&u64          8
&[u64]        16  address + length
&str          16  address + length
&dyn Display  16  address + table of methods
String        24  address + length + capacity
Box<str>      16  address + length
```

Поэтому `Box<str>` короче `String` на 8 байт: вместимости нет, расти он не умеет. Для миллиона неизменных имён это 8 МБ.

## Ниши

`Option<u32>` занимает 8 байт: четыре на число и четыре на признак с заполнением. Но если у типа есть **невозможное** значение, Rust прячет `None` туда:

```rust
use std::num::NonZeroU32;

#[allow(dead_code)]
enum State {
    New,
    Paid(Box<u64>),
    Cancelled,
}

fn main() {
    println!("u32 {} | Option<u32> {}", size_of::<u32>(), size_of::<Option<u32>>());
    println!("NonZeroU32 {} | Option<NonZeroU32> {}", size_of::<NonZeroU32>(), size_of::<Option<NonZeroU32>>());
    println!("&u8 {} | Option<&u8> {}", size_of::<&u8>(), size_of::<Option<&u8>>());
    println!("bool {} | Option<Option<bool>> {}", size_of::<bool>(), size_of::<Option<Option<bool>>>());
    println!("State with a Box inside: {}", size_of::<State>());

    // None of a reference is a zero address: this is promised by the language.
    let nothing: Option<&u8> = None;
    let address: usize = unsafe { std::mem::transmute(nothing) };
    println!("None is {address}");
}
```

```text
u32 4 | Option<u32> 8
NonZeroU32 4 | Option<NonZeroU32> 4
&u8 8 | Option<&u8> 8
bool 1 | Option<Option<bool>> 1
State with a Box inside: 16
None is 0
```

- Ссылка не бывает нулевой, поэтому ноль означает `None`.
- `NonZeroU32` — число, которое обещает не быть нулём. Номер заказа часто таков: `Option` бесплатен.
- У `bool` заняты 0 и 1, остальные 254 значения свободны.

То, что `None` у `Option<&T>`, `Option<Box<T>>`, `Option<NonNull<T>>` — нулевой адрес, обещано языком. На этом держится передача указателей в C. Остальные ниши — решение компилятора, и опираться на них в `unsafe` нельзя.

## Запись в файл

Заголовок записи хранилища читают по полям с известным порядком байтов:

```rust
/// The header of a record in the file of the store: 12 bytes, little-endian.
#[derive(Debug, PartialEq)]
struct Header {
    checksum: u32,
    key_len: u32,
    value_len: u32,
}

impl Header {
    const SIZE: usize = 12;

    fn to_bytes(&self) -> [u8; Self::SIZE] {
        let mut out = [0; Self::SIZE];
        out[0..4].copy_from_slice(&self.checksum.to_le_bytes());
        out[4..8].copy_from_slice(&self.key_len.to_le_bytes());
        out[8..12].copy_from_slice(&self.value_len.to_le_bytes());
        out
    }

    fn parse(bytes: &[u8]) -> Option<Self> {
        let field = |at: usize| Some(u32::from_le_bytes(*bytes.get(at..)?.first_chunk()?));
        Some(Self { checksum: field(0)?, key_len: field(4)?, value_len: field(8)? })
    }
}

fn main() {
    let header = Header { checksum: 0xCAFE, key_len: 6, value_len: 300 };
    let bytes = header.to_bytes();
    println!("{bytes:02x?}");
    println!("{:?}", Header::parse(&bytes));
    println!("{:?}", Header::parse(&bytes[..7]));
}
```

```text
[fe, ca, 00, 00, 06, 00, 00, 00, 2c, 01, 00, 00]
Some(Header { checksum: 51966, key_len: 6, value_len: 300 })
None
```

`2c 01` — это 300: младший байт первым (**little-endian**). Короткий вход даёт `None`, а не панику и не чужую память. Ни одной строки `unsafe`, а компилятор превращает такое чтение в одну загрузку.

Библиотека `zerocopy` делает то же без копирования, проверяя при компиляции, что в типе нет заполнения.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `transmute` структуры в байты | чтение заполнения — неопределённое поведение | по полям или `zerocopy` |
| `transmute` двух `repr(Rust)` | порядок полей разный | `repr(C)` |
| enum из байта через `transmute` | неизвестный вариант — неопределённое поведение | `match` или `TryFrom` |
| огромный вариант в enum | все варианты такого же размера | `Box` внутри |
| порядок байтов машины в файле | не прочитать на другой | `to_le_bytes` |

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Производительность и память Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [Option: representation](https://doc.rust-lang.org/std/option/index.html#representation)
- [std::num::NonZero](https://doc.rust-lang.org/std/num/struct.NonZero.html)
- [zerocopy](https://docs.rs/zerocopy/latest/zerocopy/)
