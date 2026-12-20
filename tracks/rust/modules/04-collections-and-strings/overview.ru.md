---
title: "04 · Коллекции и строки"
lang: ru
track: rust
kind: module
doc: overview
slug: 04-collections-and-strings
part: 1
levels: [1, 2, 3, 4]
tags: [rust, collections, vector, hashmap, strings, utf-8]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 04 · Коллекции и строки

🌐 **Русский** · [English](overview.en.md)

> `Vec`, `String` и `HashMap` закрывают большинство задач. Строки в Rust всегда корректный UTF-8, поэтому индексировать их по номеру нельзя.

## Коротко

Операции с коллекциями, поведение строк в UTF-8 и рост ёмкости проверены запуском на Rust 1.100.1.

## Ключевые идеи

- `Vec` владеет элементами, срез смотрит на них.
- `String` владеет текстом, `&str` ссылается.
- `len` строки — это байты.
- `entry` ищет и вставляет за один раз.
- Порядок `HashMap` не определён.

## Минимальный пример

```rust
use std::collections::BTreeMap;

fn main() {
    let text = "to be or not to be";
    let mut counts: BTreeMap<&str, u32> = BTreeMap::new();
    for word in text.split_whitespace() {
        *counts.entry(word).or_insert(0) += 1; // one lookup, no double search
    }
    println!("{counts:?}");

    let mut groups: BTreeMap<usize, Vec<&str>> = BTreeMap::new();
    for word in text.split_whitespace() {
        groups.entry(word.len()).or_default().push(word);
    }
    println!("{groups:?}");
}
```

```text
{"be": 2, "not": 1, "or": 1, "to": 2}
{2: ["to", "be", "or", "to", "be"], 3: ["not"]}
```

## Когда использовать и когда нет

| Нужно | Коллекция |
|---|---|
| Список | `Vec` |
| Очередь с двух концов | `VecDeque` |
| Поиск по ключу | `HashMap` |
| Ключи по порядку и диапазоны | `BTreeMap` |
| Уникальность | `HashSet`, `BTreeSet` |
| Всегда брать наибольший | `BinaryHeap` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Vec, HashMap, String и str, UTF-8 |
| [2. Продвинутая теория](advanced.ru.md) | entry, сортировка, ёмкость, выбор коллекции |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 04-collections-and-strings level 5` |
| 6. Тесты | пока не создан — `/learn rust 04-collections-and-strings level 6` |

## Связанные материалы

- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [Срезы, словари, строки в Go](../../../golang/modules/02-slices-maps-strings/overview.ru.md)
- [Коллекции в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)
- [Производительность и память в Rust](../19-performance-and-memory/overview.ru.md)
- C#: [строки и текст в .NET](../../../csharp/modules/02a-strings-and-text/overview.ru.md)
