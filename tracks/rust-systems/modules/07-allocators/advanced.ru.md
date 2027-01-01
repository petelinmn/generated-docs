---
title: "07 · Аллокаторы: продвинутая теория"
lang: ru
track: rust-systems
kind: module
doc: advanced
slug: 07-allocators
part: 2
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# 07 · Аллокаторы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Арена

Данные одного запроса рождаются вместе и умирают вместе. Их можно выдавать подряд из одного блока:

```rust
use std::{
    alloc::{Layout, alloc, dealloc, handle_alloc_error},
    cell::Cell,
};

/// Gives out pieces of one block and frees everything at once.
struct Arena {
    block: *mut u8,
    layout: Layout,
    used: Cell<usize>,
}

impl Arena {
    fn new(size: usize) -> Self {
        let layout = Layout::from_size_align(size.max(1), 16).expect("a sensible size");
        // SAFETY: the size is not zero.
        let block = unsafe { alloc(layout) };
        if block.is_null() {
            handle_alloc_error(layout);
        }
        Self { block, layout, used: Cell::new(0) }
    }

    /// `T: Copy` means: nothing to drop, so the arena may simply forget the value.
    fn add<T: Copy>(&self, value: T) -> Option<&mut T> {
        let place = self.reserve(Layout::new::<T>())?.cast::<T>();
        // SAFETY: the piece is ours, aligned and big enough; nobody else will get it.
        unsafe {
            place.write(value);
            Some(&mut *place)
        }
    }

    fn text(&self, text: &str) -> Option<&str> {
        let place = self.reserve(Layout::for_value(text))?;
        // SAFETY: as above; the bytes are copied from a valid str.
        unsafe {
            place.copy_from_nonoverlapping(text.as_ptr(), text.len());
            Some(str::from_utf8_unchecked(std::slice::from_raw_parts(place, text.len())))
        }
    }

    fn reserve(&self, piece: Layout) -> Option<*mut u8> {
        assert!(piece.align() <= 16);
        let start = self.used.get().next_multiple_of(piece.align());
        let end = start.checked_add(piece.size())?;
        if end > self.layout.size() {
            return None;
        }
        self.used.set(end);
        // SAFETY: start <= end <= the size of the block.
        Some(unsafe { self.block.add(start) })
    }

    fn clear(&mut self) { // &mut: the compiler checks that there are no references left
        self.used.set(0);
    }
}

impl Drop for Arena {
    fn drop(&mut self) {
        unsafe { dealloc(self.block, self.layout) } // SAFETY: allocated in `new`
    }
}

#[derive(Debug, Clone, Copy)]
struct Line<'a> { name: &'a str, count: u32 }

fn main() {
    let mut arena = Arena::new(64);
    for request in ["sencha 5", "oolong 3"] {
        let (name, count) = request.split_once(' ').unwrap();
        let line = arena.add(Line { name: arena.text(name).unwrap(), count: count.parse().unwrap() }).unwrap();
        line.count += 1;
        println!("{line:?}, used {} bytes", arena.used.get());
        arena.clear(); // the next request starts from the beginning
    }
    println!("{:?}", arena.add([0_u8; 100]).is_none());
}
```

```text
Line { name: "sencha", count: 6 }, used 32 bytes
Line { name: "oolong", count: 4 }, used 32 bytes
true
```

Три решения держат её безопасной:

- **`T: Copy`** — у такого значения нет деструктора, забыть его можно.
- **`&self` в `add`** — ссылок сразу несколько. Куски не пересекаются, поэтому `&mut` на каждый законны.
- **`&mut self` в `clear`** — компилятор не даст очистить, пока жива хоть одна ссылка:

```rust
use bumpalo::Bump;

fn main() {
    let mut arena = Bump::new();
    let name = arena.alloc_str("sencha");
    arena.reset();
    println!("{name}");
}
```

```text
error[E0502]: cannot borrow `arena` as mutable because it is also borrowed as immutable
 --> src/main.rs:6:5
  |
5 |     let name = arena.alloc_str("sencha");
  |                ----- immutable borrow occurs here
6 |     arena.reset();
  |     ^^^^^^^^^^^^^ mutable borrow occurs here
7 |     println!("{name}");
  |                ---- immutable borrow later used here
```

Это готовая библиотека `bumpalo`. Она ещё и берёт новый блок, когда прежний кончился.

## Насколько быстрее

```rust
use std::{hint::black_box, time::{Duration, Instant}};

struct Node { value: u64, next: Option<Box<Node>> }
struct Short<'a> { value: u64, next: Option<&'a Short<'a>> }

fn best(mut work: impl FnMut()) -> Duration {
    (0..5).map(|_| { let t = Instant::now(); work(); t.elapsed() }).min().unwrap()
}

fn main() {
    const N: u64 = 200_000;
    let boxes = best(|| {
        let mut head = None;
        for value in 0..N { head = Some(Box::new(Node { value, next: head.take() })); }
        let mut node: Option<Box<Node>> = head;
        while let Some(mut n) = node { black_box(n.value); node = n.next.take(); } // frees one by one
    });
    let mut arena = bumpalo::Bump::new();
    let bump = best(|| {
        let mut head = None;
        for value in 0..N { head = Some(&*arena.alloc(Short { value, next: head })); }
        let mut node = head;
        while let Some(n) = node { black_box(n.value); node = n.next; }
        arena.reset(); // everything at once
    });
    println!("the arena is at least 3 times faster: {}", boxes > bump * 3);
}
```

```text
the arena is at least 3 times faster: true
```

Выигрыш из двух частей: выделение — сдвиг числа, освобождение — одно на всех. Плюс узлы лежат рядом, и кэш работает лучше.

Цена: память не вернётся до `reset`. Для долгоживущего сервера арена — на один запрос, а не на всю жизнь.

## Пул с номерами

Заказы приходят и уходят поодиночке, арена не подходит. Ячейки одного размера можно использовать снова, а вместо указателя отдавать номер:

```rust
/// Keeps values in one Vec and gives out numbers instead of pointers.
struct Pool<T> {
    cells: Vec<Cell<T>>,
    free: Option<u32>, // the first free cell; each free cell knows the next one
}

struct Cell<T> { version: u32, content: Content<T> }
enum Content<T> { Busy(T), Free(Option<u32>) }

#[derive(Debug, Clone, Copy, PartialEq)]
struct Key { index: u32, version: u32 }

impl<T> Pool<T> {
    fn add(&mut self, value: T) -> Key {
        if let Some(index) = self.free {
            let cell = &mut self.cells[index as usize];
            let Content::Free(next) = cell.content else { unreachable!() };
            self.free = next;
            cell.content = Content::Busy(value);
            return Key { index, version: cell.version };
        }
        self.cells.push(Cell { version: 0, content: Content::Busy(value) });
        Key { index: self.cells.len() as u32 - 1, version: 0 }
    }

    fn get(&self, key: Key) -> Option<&T> {
        match self.cells.get(key.index as usize)? {
            Cell { version, content: Content::Busy(value) } if *version == key.version => Some(value),
            _ => None,
        }
    }

    fn remove(&mut self, key: Key) -> Option<T> {
        self.get(key)?;
        let cell = &mut self.cells[key.index as usize];
        cell.version = cell.version.wrapping_add(1); // old keys are no longer valid
        let old = std::mem::replace(&mut cell.content, Content::Free(self.free));
        self.free = Some(key.index);
        match old { Content::Busy(value) => Some(value), Content::Free(_) => None }
    }
}

fn main() {
    let mut orders = Pool { cells: Vec::new(), free: None };
    let first = orders.add("sencha");
    orders.add("oolong");
    println!("{:?}", orders.remove(first));

    let third = orders.add("puer"); // the same cell, another version
    println!("{first:?} → {:?}", orders.get(first));
    println!("{third:?} → {:?}", orders.get(third));
    println!("{} cells", orders.cells.len());
}
```

```text
Some("sencha")
Key { index: 0, version: 0 } → None
Key { index: 0, version: 1 } → Some("puer")
2 cells
```

- Свободные ячейки связаны в список прямо внутри себя: лишней памяти не нужно.
- **Версия** растёт при удалении, поэтому старый ключ не покажет чужой заказ.
- Здесь нет ни строки `unsafe`. Так в Rust пишут графы и деревья со ссылками «вверх».

Готовые crates: `slab` (без версий), `slotmap` (с версиями).

## Другой аллокатор целиком

```rust
#[global_allocator]
static ALLOCATOR: mimalloc::MiMalloc = mimalloc::MiMalloc;
```

Помогает там, где много потоков и мелких объектов, а сильнее всего — в сборках под musl, чей аллокатор держит общий замок. Меряют и время, и занятую память: разные аллокаторы меняют одно на другое.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `String`, `Vec` внутри `arena.alloc` | их память утечёт | `alloc_str`, `bumpalo::collections` |
| арена на всю жизнь сервера | память только растёт | `reset` после запроса |
| номер без версии | покажет чужое | `slotmap` |
| два `global_allocator` | не соберётся | только в программе, не в библиотеке |
| свой аллокатор печатает через `println!` | печать просит память — рекурсия | только атомики |

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Системные вызовы](../08-os-interfaces/overview.ru.md)
- [Производительность Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Сборщик мусора .NET](../../../dotnet-internals/modules/05-gc/overview.ru.md)
- [Виртуальная память](../../../operating-systems/modules/07-virtual-memory/overview.ru.md)

## Источники

- [bumpalo](https://docs.rs/bumpalo/latest/bumpalo/)
- [slotmap](https://docs.rs/slotmap/latest/slotmap/)
- [mimalloc](https://docs.rs/mimalloc/latest/mimalloc/)
