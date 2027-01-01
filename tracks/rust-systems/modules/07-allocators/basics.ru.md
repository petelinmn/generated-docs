---
title: "07 · Аллокаторы: базовая теория"
lang: ru
track: rust-systems
kind: module
doc: basics
slug: 07-allocators
part: 2
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# 07 · Аллокаторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [раскладка](../01-memory-layout/overview.ru.md), [сырые указатели](../02-raw-pointers/overview.ru.md) · **Время:** ~40 мин

## О чём этот модуль

`Box::new`, `push`, `format!`, `to_string` — каждое может попросить память. Одна просьба стоит десятки наносекунд, но хранилище делает их миллионами. К концу модуля читатель умеет:

- посчитать выделения в своём коде;
- убрать большинство из них без `unsafe`;
- не дать программе держать лишнее.

## Модель: склад и кладовщик

Система отдаёт память крупно — страницами по 4 КБ, как оптовая база. Кладовщик (аллокатор) берёт у базы много и нарезает мелко. Он помнит, какие полки свободны, и к нему стоят все потоки.

```mermaid
flowchart LR
  A["Box, Vec, String"] -->|"Layout: размер и выравнивание"| B["аллокатор"]
  B -->|"страницы, редко"| C["система"]
  B -->|"адрес"| A
```

Идти к кладовщику за каждым гвоздём — долго. Взять коробку гвоздей один раз — быстро.

## Посчитать

`#[global_allocator]` подменяет аллокатор всей программы. Здесь он прежний, но со счётчиком:

```rust
use std::{
    alloc::{GlobalAlloc, Layout, System},
    fmt::Write,
    sync::atomic::{AtomicU64, Ordering::Relaxed},
};

/// The ordinary allocator plus a counter.
struct Counting;

static CALLS: AtomicU64 = AtomicU64::new(0);

// SAFETY: every call goes to System unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        CALLS.fetch_add(1, Relaxed);
        unsafe { System.alloc(layout) }
    }
    unsafe fn dealloc(&self, place: *mut u8, layout: Layout) {
        unsafe { System.dealloc(place, layout) }
    }
    unsafe fn realloc(&self, place: *mut u8, layout: Layout, size: usize) -> *mut u8 {
        CALLS.fetch_add(1, Relaxed);
        unsafe { System.realloc(place, layout, size) }
    }
}

#[global_allocator]
static ALLOCATOR: Counting = Counting;

fn count<T>(name: &str, work: impl FnOnce() -> T) -> T {
    let before = CALLS.load(Relaxed);
    let result = work();
    let calls = CALLS.load(Relaxed) - before;
    println!("{name}: {calls}");
    result
}

fn main() {
    count("push 1000 numbers", || {
        let mut list = Vec::new();
        for n in 0..1000 { list.push(n); }
        list
    });
    count("with_capacity", || {
        let mut list = Vec::with_capacity(1000);
        for n in 0..1000 { list.push(n); }
        list
    });
    count("1000 keys with format!", || {
        (0..1000).map(|n| format!("order:{n}").len()).sum::<usize>()
    });
    count("1000 keys in one buffer", || {
        let mut key = String::new();
        (0..1000).map(|n| {
            key.clear(); // keeps the memory
            write!(key, "order:{n}").unwrap();
            key.len()
        }).sum::<usize>()
    });
    let names = ["sencha", "oolong", "sencha"];
    count("to_string for a comparison", || names.iter().filter(|n| n.to_string() == "sencha").count());
    count("without it", || names.iter().filter(|n| **n == "sencha").count());
}
```

```text
push 1000 numbers: 9
with_capacity: 1
1000 keys with format!: 1000
1000 keys in one buffer: 2
to_string for a comparison: 3
without it: 0
```

| Строка | Почему столько |
|---|---|
| 9 | `Vec` растёт вдвое: 4, 8, 16 … 1024 |
| 1 | размер известен заранее |
| 1000 | каждый `format!` — новая строка |
| 2 | буфер один, он лишь дважды вырос |
| 3 | `to_string` ради сравнения |
| 0 | `&str` сравнивается на месте |

## Как убрать

| Было | Стало |
|---|---|
| `Vec::new()` и `push` | `with_capacity(n)` |
| `format!` в круге | `write!` в один буфер, `clear()` |
| `to_string()` для сравнения | сравнить `&str` |
| `collect()` посередине цепочки | продолжить итератор |
| `clone()` большого | `&T`, `Arc<T>` |
| `lines()` для миллиона строк | `read_line` в один `String` |

Всё это безопасный код. До своего аллокатора доходят редко.

## Буфер, который вырос

`clear` не отдаёт память. Обычно это и нужно, но один огромный запрос оставит её занятой навсегда:

```rust
fn main() {
    let mut buffer: Vec<u8> = Vec::new();
    buffer.resize(50_000_000, 0); // one huge request
    buffer.clear();
    println!("after clear: {} MB", buffer.capacity() / 1_000_000);
    buffer.shrink_to(64 * 1024);
    println!("after shrink_to: {} KB", buffer.capacity() / 1024);
}
```

```text
after clear: 50 MB
after shrink_to: 64 KB
```

`shrink_to` отдаёт лишнее, оставляя разумный запас.

## Когда использовать

- **Считать** — когда профиль показывает `malloc` заметной строкой.
- **Убирать** — в коде, который выполняется на каждый запрос или строку.

**Не подходит:** код, который выполняется один раз при запуске. Понятность там важнее трёх выделений.

Сравнение с языками, где есть сборщик мусора: там выделить дёшево, а платят позже — за обход живых объектов. В Rust платят сразу, зато пауз нет.

## Попробуйте сами

<details>
<summary>Замените `1000` на `1025` в первом подсчёте.</summary>


Станет 10: понадобится ещё одно удвоение, до 2048.


</details>

<details>
<summary>Сколько выделений у `Vec::<u64>::new()`?</summary>


Ноль. Память берут при первом `push`.


</details>

## Ошибки новичка

- ❌ Сразу писать аллокатор → ✅ сначала посчитать.
- ❌ `with_capacity(1_000_000)` «с запасом» → ✅ по настоящему размеру.
- ❌ `shrink_to_fit` после каждого запроса → ✅ память тут же попросят снова.
- ❌ Мерить отладочную сборку → ✅ `--release`.

## Итоги

- Аллокатор стоит времени; число просьб видно через `#[global_allocator]`.
- Запас размера, общий буфер и `&str` убирают почти всё.
- `clear` память оставляет, `shrink_to` — отдаёт.

**Дальше:** откуда страницы берёт сам аллокатор и как ещё говорить с системой — [модуль 08](../08-os-interfaces/overview.ru.md).

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Системные вызовы](../08-os-interfaces/overview.ru.md)
- [Производительность Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Сборщик мусора .NET](../../../dotnet-internals/modules/05-gc/overview.ru.md)
- [Виртуальная память](../../../operating-systems/modules/07-virtual-memory/overview.ru.md)

## Источники

- [std::alloc::GlobalAlloc](https://doc.rust-lang.org/std/alloc/trait.GlobalAlloc.html)
- [The Rust Performance Book: Heap Allocations](https://nnethercote.github.io/perf-book/heap-allocations.html)
- [Vec: capacity and reallocation](https://doc.rust-lang.org/std/vec/struct.Vec.html#capacity-and-reallocation)
