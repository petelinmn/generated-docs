---
title: "07 · Аллокаторы"
lang: ru
track: rust-systems
kind: module
doc: overview
slug: 07-allocators
part: 2
levels: [1, 2, 3, 4]
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# 07 · Аллокаторы

🌐 **Русский** · [English](overview.en.md)

> Самое быстрое выделение памяти — то, которого нет. Второе — сдвиг числа в уже взятом блоке.

## Коротко

Модуль показывает, сколько раз программа просит память, как просить реже и как написать свой аллокатор под одну задачу.

## Ключевые идеи

- Аллокатор — код, который делит крупные куски системы на мелкие.
- Сначала посчитать выделения, потом убирать.
- Буфер, который чистят, а не создают, — главный приём.
- **Арена**: выдавать подряд, освободить всё сразу.
- **Пул с номерами**: ячейки одного размера, вместо указателей — ключи.

## Минимальный пример

```rust
use bumpalo::{Bump, collections::Vec};

fn main() {
    let arena = Bump::new();
    let mut lines = Vec::new_in(&arena); // the cells of the list are in the arena too
    for (name, count) in [("sencha", 5), ("oolong", 3)] {
        lines.push((arena.alloc_str(name) as &str, count));
    }
    println!("{lines:?}");

    let text = arena.alloc(String::from("the destructor will not run"));
    println!("{text}");
}
```

```text
[("sencha", 5), ("oolong", 3)]
the destructor will not run
```

Список и тексты лежат в одном блоке арены. Деструкторы того, что положено через `alloc`, не вызываются.

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| обычная программа | стандартный аллокатор |
| много мелкого с общим концом жизни | арена |
| объекты приходят и уходят | пул |
| много потоков, нагрузка на память | mimalloc, jemalloc |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сколько стоит память, подсчёт выделений, как их убрать |
| [2. Продвинутая теория](advanced.ru.md) | своя арена, пул, bumpalo |
| [3. Экспертная теория](expert.ru.md) | устройство аллокатора, нехватка памяти, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-systems 07-allocators level 5` |
| 6. Тесты | пока не создан — `/learn rust-systems 07-allocators level 6` |

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Системные вызовы](../08-os-interfaces/overview.ru.md)
- [Производительность Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Сборщик мусора .NET](../../../dotnet-internals/modules/05-gc/overview.ru.md)
- [Виртуальная память](../../../operating-systems/modules/07-virtual-memory/overview.ru.md)
