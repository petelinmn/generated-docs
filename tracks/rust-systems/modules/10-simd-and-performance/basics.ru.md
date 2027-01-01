---
title: "10 · SIMD и производительность: базовая теория"
lang: ru
track: rust-systems
kind: module
doc: basics
slug: 10-simd-and-performance
part: 3
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# 10 · SIMD и производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [раскладка](../01-memory-layout/overview.ru.md), [аллокаторы](../07-allocators/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Отчёт по полумиллиону заказов считается долго, хотя внутри одно умножение. Дело не в умножении. К концу модуля читатель умеет:

- измерить так, чтобы числу можно было верить;
- объяснить, когда помогает кэш;
- переложить данные и получить ускорение в разы.

## Модель: стол, шкаф, подвал

Бумага на столе — под рукой (кэш). В шкафу — встать. В подвале (память) — идти минуту. Зато из подвала приносят не листок, а папку: **строку кэша**, 64 байта. Если следующий нужный листок в той же папке, он уже на столе.

```mermaid
flowchart LR
  A["регистры<br>сразу"] --- B["L1<br>~1 нс"] --- C["L2, L3<br>~4–20 нс"] --- D["память<br>~100 нс"]
```

## Сколько стоит подвал

Идём по цепочке, где каждый адрес узнаётся только из предыдущей ячейки:

```rust
use std::{hint::black_box, time::Instant};

/// Time of one step through a chain of cells scattered over `bytes` of memory.
fn step(bytes: usize) -> f64 {
    let n = bytes / 64; // one cell per cache line
    let mut next = vec![[0_u32; 16]; n];
    let (mut order, mut state): (Vec<u32>, u64) = ((0..n as u32).collect(), 1);
    for i in (1..n).rev() {
        state = state.wrapping_mul(6364136223846793005).wrapping_add(1442695040888963407);
        order.swap(i, (state >> 33) as usize % (i + 1));
    }
    for i in 0..n { next[order[i] as usize][0] = order[(i + 1) % n]; }
    let (mut at, steps) = (0, 2_000_000);
    for _ in 0..n.min(steps) { at = next[at as usize][0]; }
    let start = Instant::now();
    for _ in 0..steps { at = next[at as usize][0]; }
    black_box(at);
    start.elapsed().as_nanos() as f64 / steps as f64
}

fn main() {
    let (near, far) = (step(16 << 10), step(256 << 20));
    println!("16 KB: about a nanosecond or two: {}", near < 3.0);
    println!("256 MB: at least 20 times slower: {}", far > near * 20.0);
}
```

```text
16 KB: about a nanosecond or two: true
256 MB: at least 20 times slower: true
```

Команды одни и те же, разница лишь в том, где данные.

## Мерить честно

Пример — в [обзоре](overview.ru.md). Правила:

1. `--release`. Отладочная сборка медленнее в десятки раз и по-другому.
2. `black_box` на входе и на результате.
3. Много запусков. Берут **лучший** или медиану: помехи только добавляют время.
4. Данные настоящего размера: на 100 строках всё помещается в L1.
5. Сравнивать в одном процессе и на одной машине.

Для постоянных измерений берут `criterion` или `divan`: они делают это за вас и показывают разброс.

## Порядок обхода

```rust
use std::{hint::black_box, time::{Duration, Instant}};

const SIDE: usize = 4096;

fn best<T>(mut work: impl FnMut() -> T) -> Duration {
    (0..5).map(|_| { let t = Instant::now(); black_box(work()); t.elapsed() }).min().unwrap()
}

fn main() {
    let table = vec![1_u32; SIDE * SIDE]; // 64 MB, row after row
    let rows = best(|| {
        let mut sum = 0_u32;
        for y in 0..SIDE { for x in 0..SIDE { sum = sum.wrapping_add(black_box(&table)[y * SIDE + x]); } }
        sum
    });
    let columns = best(|| {
        let mut sum = 0_u32;
        for x in 0..SIDE { for y in 0..SIDE { sum = sum.wrapping_add(black_box(&table)[y * SIDE + x]); } }
        sum
    });
    println!("by columns is at least 3 times slower: {}", columns > rows * 3);
}
```

```text
by columns is at least 3 times slower: true
```

Сумма одна и та же. По строкам следующая ячейка уже пришла в той же папке, а процессор заметил движение вперёд и несёт следующие заранее (**предвыборка**, prefetch). По столбцам каждая ячейка — новая папка, из которой взяли 4 байта из 64.

## Что с чем лежит

Заказ занимает 128 байтов, а для суммы нужно 8:

```rust
use std::{hint::black_box, time::{Duration, Instant}};

#[derive(Clone)]
struct Order { price: u32, count: u32, note: [u8; 120] }

/// The same data, but each field has an array of its own.
struct Orders { prices: Vec<u32>, counts: Vec<u32>, notes: Vec<[u8; 120]> }

fn best<T>(mut work: impl FnMut() -> T) -> Duration {
    (0..10).map(|_| { let t = Instant::now(); black_box(work()); t.elapsed() }).min().unwrap()
}

fn main() {
    const N: usize = 500_000;
    let together = vec![Order { price: 450, count: 2, note: [0; 120] }; N];
    let apart = Orders { prices: vec![450; N], counts: vec![2; N], notes: vec![[0; 120]; N] };

    let a = best(|| black_box(&together).iter().map(|o| u64::from(o.price) * u64::from(o.count)).sum::<u64>());
    let b = best(|| {
        let orders = black_box(&apart);
        orders.prices.iter().zip(&orders.counts).map(|(p, c)| u64::from(*p) * u64::from(*c)).sum::<u64>()
    });
    println!("one order: {} bytes, the sum needs 8 of them", size_of::<Order>());
    println!("separate arrays are at least 5 times faster: {}", a > b * 5);
    let _ = (together[0].note, apart.notes.len());
}
```

```text
one order: 128 bytes, the sum needs 8 of them
separate arrays are at least 5 times faster: true
```

| | AoS: массив структур | SoA: структура массивов |
|---|---|---|
| одна запись целиком | быстро | собирать по кускам |
| одно поле у всех | 120 лишних байтов на каждую | подряд, и SIMD работает |
| код | привычный | длиннее |

Середина — разделить поля на **горячие** и **холодные**: `price` и `count` вместе, примечание отдельно. Часто хватает этого.

## Когда использовать

- Данных больше, чем помещается в L2 (сотни килобайтов), и их обходят подряд.
- Одно-два поля из большой структуры.

**Не подходит:** сотня записей, код с вводом-выводом. Один поход в базу — миллионы тактов.

Лучшая структура для малых данных — `Vec`. Поиск подряд в 30 элементах часто быстрее `HashMap`.

## Попробуйте сами

<details>
<summary>В `stride` уменьшите `SIDE` до 64.</summary>


Разница почти исчезнет: 16 КБ целиком лежат в L1.


</details>

<details>
<summary>Почему в `soa` оба способа возвращают `u64`, а не `u32`?</summary>


Сумма 500 000 × 900 = 450 миллионов ещё входит в `u32`, но на вдесятеро больших данных он переполнится.


</details>

## Ошибки новичка

- ❌ Ускорять то, что кажется медленным → ✅ профилировщик.
- ❌ Мерить `cargo run` → ✅ `--release`.
- ❌ `Vec<Vec<T>>` для таблицы → ✅ один `Vec` и индекс `y * w + x`.
- ❌ `LinkedList` → ✅ `Vec`, `VecDeque`.

## Итоги

- Память в десятки раз медленнее кэша.
- Строка кэша — 64 байта: используйте её всю.
- Порядок обхода и размещение дают больше, чем хитрые команды.

**Дальше:** программа, у которой нет даже `std`, — [модуль 11](../11-no-std-and-runtime/overview.ru.md).

## Связанные материалы

- [Раскладка данных](../01-memory-layout/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Иерархия памяти](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)
- [SIMD и GPU](../../../computer-architecture/modules/09-simd-and-gpu/overview.ru.md)
- [Производительность Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)

## Источники

- [The Rust Performance Book](https://nnethercote.github.io/perf-book/)
- [std::hint::black_box](https://doc.rust-lang.org/std/hint/fn.black_box.html)
- [criterion](https://docs.rs/criterion/latest/criterion/)
