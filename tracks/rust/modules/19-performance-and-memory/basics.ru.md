---
title: "19 · Производительность и память: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 19-performance-and-memory
part: 3
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 19 · Производительность и память: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Rust часто выбирают ради скорости, но скорость не берётся сама: она зависит от режима сборки и от числа обращений к памяти. В [модуле 04](../04-collections-and-strings/basics.ru.md) вектор и строка уже росли динамически, а в [модуле 11](../11-smart-pointers/basics.ru.md) значения лежали в куче. К концу модуля читатель умеет:

- различать профили `dev` и `release` и знать, чем они отличаются кроме скорости;
- считать выделения памяти и сокращать их: `with_capacity`, повторное использование буфера, заимствование вместо клонирования;
- измерять код правильно: `release`, `black_box`;
- управлять ёмкостью вектора.

## Модель: две статьи расходов

У программы две основные статьи расходов: **работа процессора** и **обращения к памяти**. Первое зависит от профиля сборки: `dev` быстро собирается, но почти ничего не оптимизирует и включает проверки переполнения; `release` собирается долго и оптимизирует. Второе — от числа **выделений (allocations)** из кучи: каждое выделение — вызов аллокатора, а рост вектора по удвоению даёт ряд перераспределений. Аналогия: переезд. Если заранее знать число коробок (ёмкость), хватит одной машины; иначе придётся перегружать вещи несколько раз. Главное правило оптимизации: сначала измерить, потом менять.

```mermaid
flowchart LR
  P["program"] --> B{"build profile"}
  B -->|"dev"| D["fast compile, slow code, overflow panics"]
  B -->|"release"| R["slow compile, fast code, overflow wraps"]
  P --> A["allocations"]
  A --> C["with_capacity / reuse / borrow"]
```

## dev и release

`src/main.rs`:

```rust
use std::hint::black_box;

fn main() {
    println!("debug assertions: {}", cfg!(debug_assertions));
    let value: u8 = black_box(255);
    println!("{}", value + 1);
}
```

```console
$ cargo run -q --release
debug assertions: false
0
$ cargo run -q
debug assertions: true

thread 'main' panicked at src\main.rs:6:20:
attempt to add with overflow
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

Отличается не только скорость: в `dev` переполнение целых вызывает панику, в `release` по умолчанию значение заворачивается. Если переполнение возможно, пишите это явно: `checked_add`, `wrapping_add`, `saturating_add`.

## Рост вектора

Эти примеры считают обращения к аллокатору своей обёрткой над системным; сборка с `opt-level=3`.

```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::hint::black_box;
use std::sync::atomic::{AtomicUsize, Ordering};

static ALLOCATIONS: AtomicUsize = AtomicUsize::new(0);
struct Counting;

// SAFETY: every request is passed to the system allocator unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        ALLOCATIONS.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static GLOBAL: Counting = Counting;

fn count<T>(label: &str, work: impl FnOnce() -> T) {
    let before = ALLOCATIONS.load(Ordering::Relaxed);
    let result = black_box(work());
    let after = ALLOCATIONS.load(Ordering::Relaxed);
    drop(result);
    println!("{label}: {}", after - before);
}

fn main() {
    count("push into Vec::new", || {
        let mut v = Vec::new();
        for i in 0..1000u32 {
            v.push(i);
        }
        v
    });
    count("with_capacity", || {
        let mut v = Vec::with_capacity(1000);
        for i in 0..1000u32 {
            v.push(i);
        }
        v
    });
    count("collect a range", || (0..1000u32).collect::<Vec<_>>());
}
```

```text
push into Vec::new: 9
with_capacity: 1
collect a range: 1
```

## Строки и клонирование

```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::hint::black_box;
use std::sync::atomic::{AtomicUsize, Ordering};

static ALLOCATIONS: AtomicUsize = AtomicUsize::new(0);
struct Counting;

// SAFETY: every request is passed to the system allocator unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        ALLOCATIONS.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static GLOBAL: Counting = Counting;

fn count<T>(label: &str, work: impl FnOnce() -> T) {
    let before = ALLOCATIONS.load(Ordering::Relaxed);
    let result = black_box(work());
    let after = ALLOCATIONS.load(Ordering::Relaxed);
    drop(result);
    println!("{label}: {}", after - before);
}

use std::fmt::Write;

fn main() {
    let words: Vec<String> = (0..100).map(|i| format!("w{i}")).collect();

    count("clone every word", || words.clone());
    count("borrow every word", || {
        words.iter().map(String::as_str).collect::<Vec<&str>>()
    });
    count("format! then push_str", || {
        let mut out = String::with_capacity(1024);
        for word in &words {
            out.push_str(&format!("{word};"));
        }
        out
    });
    count("write! into one buffer", || {
        let mut out = String::with_capacity(1024);
        for word in &words {
            write!(out, "{word};").unwrap();
        }
        out
    });
}
```

```text
clone every word: 101
borrow every word: 1
format! then push_str: 101
write! into one buffer: 1
```

## Переиспользование буфера

```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::hint::black_box;
use std::sync::atomic::{AtomicUsize, Ordering};

static ALLOCATIONS: AtomicUsize = AtomicUsize::new(0);
struct Counting;

// SAFETY: every request is passed to the system allocator unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        ALLOCATIONS.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static GLOBAL: Counting = Counting;

fn count<T>(label: &str, work: impl FnOnce() -> T) {
    let before = ALLOCATIONS.load(Ordering::Relaxed);
    let result = black_box(work());
    let after = ALLOCATIONS.load(Ordering::Relaxed);
    drop(result);
    println!("{label}: {}", after - before);
}

fn main() {
    let input = "alpha\nbeta\ngamma\ndelta\n".repeat(25);

    count("a new String per line", || {
        input
            .lines()
            .map(|line| line.to_uppercase().len())
            .sum::<usize>()
    });
    count("one reused buffer", || {
        let mut buffer = String::with_capacity(16);
        let mut total = 0;
        for line in input.lines() {
            buffer.clear(); // keeps the allocation
            buffer.push_str(line);
            buffer.make_ascii_uppercase();
            total += buffer.len();
        }
        total
    });
}
```

```text
a new String per line: 100
one reused buffer: 1
```

## Ёмкость

```rust
fn main() {
    let mut data: Vec<u8> = Vec::with_capacity(10_000);
    data.extend_from_slice(&[1, 2, 3]);
    data.clear();
    println!(
        "after clear: len {} capacity {}",
        data.len(),
        data.capacity()
    );
    data.shrink_to_fit();
    println!("after shrink: capacity {}", data.capacity());

    let mut queue = vec![1, 2, 3];
    let batch = std::mem::take(&mut queue); // moves the buffer out, no copy
    println!("{batch:?} {queue:?} {}", queue.capacity());
}
```

```text
after clear: len 0 capacity 10000
after shrink: capacity 0
[1, 2, 3] [] 0
```

## Сценарий: измерение в dev и release

Две реализации суммы миллиона чисел: цикл с индексом и итератор. Замер в профиле `dev` вводит в заблуждение: оптимизаций нет, а проверки границ и абстракции итератора видны в полной цене. Поэтому измеряют только в `--release`. Абсолютные значения зависят от машины; важны отношения между строками.

```rust
use std::hint::black_box;
use std::time::Instant;

fn sum_loop(values: &[u64]) -> u64 {
    let mut total = 0;
    for i in 0..values.len() {
        total += values[i];
    }
    total
}

fn sum_iter(values: &[u64]) -> u64 {
    values.iter().sum()
}

fn time(label: &str, work: impl Fn() -> u64) {
    let start = Instant::now();
    let mut result = 0;
    for _ in 0..20 {
        result = black_box(work());
    }
    // Only the ratio between lines matters: absolute times depend on the machine.
    println!("{label}: result {result}, {:?}", start.elapsed());
}

fn main() {
    let values: Vec<u64> = (0..1_000_000).collect();
    time("index loop", || sum_loop(black_box(&values)));
    time("iterator  ", || sum_iter(black_box(&values)));
}
```

```console
$ cargo run -q
index loop: result 499999500000, 164.1544ms
iterator  : result 499999500000, 84.4928ms
$ cargo run -q --release
index loop: result 499999500000, 17.146ms
iterator  : result 499999500000, 16.4422ms
```

### Разбор

- Результаты (`result`) одинаковы во всех запусках: оптимизация не меняет смысл программы.
- В `dev` время в несколько раз больше, чем в `release` (здесь примерно в 10 и 5 раз); сравнивать скорость решений по `dev` нельзя.
- `black_box` не даёт компилятору заменить работу готовым ответом: без него в `release` вычисление могло бы исчезнуть, и замер показал бы ноль.
- Для серьёзных измерений используют повторы и статистику (библиотека `criterion`) и профилировщик; единичный `Instant` годится для оценки порядка.

## Когда что использовать

| Ситуация | Что делать |
|---|---|
| оценить скорость | только `cargo run --release`, с `black_box` |
| известно число элементов | `Vec::with_capacity(n)` |
| строки собираются в цикле | `write!` в один буфер вместо `format!` на каждый шаг |
| буфер нужен на каждой итерации | создать один раз и вызывать `clear()` |
| данные нужны только для чтения | заимствовать `&str`/`&[T]` вместо `clone()` |
| код медленный, причина неизвестна | профилировщик, а не догадки |

Сравнение с аналогами: Аналогичные материалы: [производительность C#](../../../csharp/modules/19-performance/overview.ru.md), [профилирование Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md), [Python](../../../python/modules/18-performance/overview.ru.md). В Rust нет сборщика мусора, поэтому цена памяти видна в коде как явные выделения и клоны, а не как паузы. Платой за это становится необходимость самому выбирать между клоном, заимствованием и общим владением. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему `push` в `Vec::new()` тысячу раз даёт 9 выделений, а `with_capacity(1000)` — одно?
2. Что изменится в сценарии, если убрать `black_box` и собрать в `--release`?
3. Чем `buffer.clear()` отличается от создания новой `String` на каждой итерации?

<details>
<summary>Ответы</summary>

1. Вектор растёт удвоением (4, 8, 16, … 1024 элемента): на каждом росте выделяется новая память и данные переносятся; `with_capacity(1000)` выделяет нужный объём сразу.
2. Компилятор может увидеть, что результат известен заранее или не используется, и убрать вычисление: замер покажет почти ноль и ничего не скажет о коде.
3. `clear()` сбрасывает длину, но сохраняет выделенную память; новая `String` каждый раз обращается к аллокатору (в примере 100 выделений против 1).

</details>

## Итоги

- `dev` и `release` различаются скоростью и поведением переполнения; измерять можно только в `release`.
- Рост вектора по удвоению даёт ряд выделений; `with_capacity` и `collect` сокращают их до одного.
- Клон каждой строки стоит выделения: заимствование и `write!` в один буфер избавляют от них.
- Повторное использование буфера (`clear()`) сохраняет ёмкость; `shrink_to_fit` освобождает лишнее.
- Сначала измерить (`black_box`, повторы, профилировщик), потом оптимизировать.

**Дальше:** как сложить всё изученное в идиоматичный и поддерживаемый код — в [модуле 20](../20-design-and-idioms/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Коллекции и строки](../../modules/04-collections-and-strings/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [18 · Unsafe и FFI](../../modules/18-unsafe-and-ffi/overview.ru.md)
- [Производительность в C#](../../../csharp/modules/19-performance/overview.ru.md)
- [Производительность в Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
- [Производительность в Python](../../../python/modules/18-performance/overview.ru.md)

## Источники

- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Reference: type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [std::hint::black_box](https://doc.rust-lang.org/std/hint/fn.black_box.html)
- [std::alloc::GlobalAlloc](https://doc.rust-lang.org/std/alloc/trait.GlobalAlloc.html)
- [The Rust Performance Book](https://nnethercote.github.io/perf-book/)
- [rustc: codegen options](https://doc.rust-lang.org/rustc/codegen-options/index.html)
