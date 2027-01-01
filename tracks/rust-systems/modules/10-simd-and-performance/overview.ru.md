---
title: "10 · SIMD и производительность"
lang: ru
track: rust-systems
kind: module
doc: overview
slug: 10-simd-and-performance
part: 3
levels: [1, 2, 3, 4]
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# 10 · SIMD и производительность

🌐 **Русский** · [English](overview.en.md)

> Процессор считает быстрее, чем получает данные. Поэтому сначала думают, где лежат данные, и только потом — как их считать.

## Коротко

Модуль учит мерить честно, раскладывать данные под кэш и обрабатывать несколько чисел одной командой (**SIMD**).

## Ключевые идеи

- Без измерения ускорять нечего.
- Промах кэша дороже сотни сложений.
- Данные, которые читают вместе, должны лежать вместе.
- Компилятор сам применяет SIMD, если цикл простой.
- `std::arch` — для мест, где он не справился.

## Минимальный пример

```rust
use std::{hint::black_box, time::{Duration, Instant}};

/// The best of several runs: everything that interferes only adds time.
fn best<T>(mut work: impl FnMut() -> T) -> Duration {
    (0..20).map(|_| {
        let start = Instant::now();
        black_box(work()); // the result is "used": the work will not be thrown away
        start.elapsed()
    }).min().unwrap()
}

fn main() {
    let prices: Vec<u32> = (0..1_000_000).collect();
    let thrown_away = (0..20).map(|_| {
        let start = Instant::now();
        let _ = prices.iter().map(|p| u64::from(*p)).sum::<u64>();
        start.elapsed()
    }).min().unwrap();
    let honest = best(|| black_box(&prices).iter().map(|p| u64::from(*p)).sum::<u64>());
    println!("without black_box under a microsecond: {}", thrown_away < Duration::from_micros(1));
    println!("with it: more than 20 microseconds: {}", honest > Duration::from_micros(20));
}
```

```text
without black_box under a microsecond: true
with it: more than 20 microseconds: true
```

Первый подсчёт компилятор выбросил: результат никому не нужен. `black_box` говорит «нужен».

## Когда применять и когда нет

| Случай | Что делать |
|---|---|
| медленно, причина неизвестна | профилировщик |
| медленный запрос к базе | чинить запрос |
| горячий цикл по большим данным | этот модуль |
| код выполняется раз в минуту | оставить понятным |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | как мерить, кэш, размещение данных |
| [2. Продвинутая теория](advanced.ru.md) | автовекторизация, проверки границ, дробные числа |
| [3. Экспертная теория](expert.ru.md) | std::arch, выбор при запуске, профилирование, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-systems 10-simd-and-performance level 5` |
| 6. Тесты | пока не создан — `/learn rust-systems 10-simd-and-performance level 6` |

## Связанные материалы

- [Раскладка данных](../01-memory-layout/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Иерархия памяти](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)
- [SIMD и GPU](../../../computer-architecture/modules/09-simd-and-gpu/overview.ru.md)
- [Производительность Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)
