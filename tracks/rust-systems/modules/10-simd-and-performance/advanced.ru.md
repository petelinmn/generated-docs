---
title: "10 · SIMD и производительность: продвинутая теория"
lang: ru
track: rust-systems
kind: module
doc: advanced
slug: 10-simd-and-performance
part: 3
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# 10 · SIMD и производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Автовекторизация

Регистр SSE2 вмещает четыре `u32`, AVX2 — восемь. Компилятор сам превращает цикл «по одному» в цикл «по четыре», если уверен, что ответ не изменится. Это **автовекторизация**.

Что ей мешает:

| Помеха | Что делать |
|---|---|
| выход из середины (`break`, `?`) | считать блоками, проверять после блока |
| вызов функции, которую не встроили | `#[inline]`, код в том же crate |
| зависимость от прошлого шага | независимые накопители |
| сложение `f32`, `f64` | см. ниже |
| `HashMap`, указатели | другие данные |

## Дробные числа

Сложение `f32` зависит от порядка: `(a + b) + c` и `a + (b + c)` округляются по-разному. Компилятор не вправе менять порядок, поэтому сумма считается строго по одному. Разрешение даёт программист — явно:

```rust
use std::{hint::black_box, time::{Duration, Instant}};

fn simple(values: &[f32]) -> f32 {
    values.iter().sum() // strictly one after another: the order changes the rounding
}

fn lanes(values: &[f32]) -> f32 {
    let (blocks, rest) = values.as_chunks::<8>();
    let mut sums = [0.0; 8]; // eight independent sums
    for block in blocks {
        for (sum, value) in sums.iter_mut().zip(block) { *sum += value; }
    }
    sums.iter().sum::<f32>() + rest.iter().sum::<f32>()
}

fn best<T>(mut work: impl FnMut() -> T) -> Duration {
    (0..50).map(|_| { let t = Instant::now(); black_box(work()); t.elapsed() }).min().unwrap()
}

fn main() {
    let values = vec![0.1_f32; 100_000];
    let (a, b) = (best(|| simple(black_box(&values))), best(|| lanes(black_box(&values))));
    println!("{} and {}", simple(&values), lanes(&values));
    println!("eight sums are at least 4 times faster: {}", a > b * 4);
}
```

```text
9998.557 and 9998.735
eight sums are at least 4 times faster: true
```

Ответы разные, и второй **точнее**: верный — 10 000, а в каждой из восьми сумм накапливается меньше ошибки.

## Проверки границ

Часто советуют убрать индексы ради скорости. Стоит сначала измерить:

```rust
use std::{hint::black_box, time::{Duration, Instant}};

fn by_index(prices: &[u32], counts: &[u32], out: &mut [u32]) {
    for i in 0..prices.len() {
        out[i] = prices[i].wrapping_mul(counts[i]); // in theory two checks at every step
    }
}

fn by_zip(prices: &[u32], counts: &[u32], out: &mut [u32]) {
    for ((out, price), count) in out.iter_mut().zip(prices).zip(counts) {
        *out = price.wrapping_mul(*count); // nothing to check
    }
}

fn best(work: fn(&[u32], &[u32], &mut [u32])) -> Duration {
    let (prices, counts, mut out) = (vec![450; 20_000], vec![2; 20_000], vec![0; 20_000]);
    (0..300).map(|_| {
        let t = Instant::now();
        work(black_box(&prices), black_box(&counts), black_box(&mut out));
        t.elapsed()
    }).min().unwrap()
}

fn main() {
    let (index, zip) = (best(by_index), best(by_zip));
    println!("the difference is under 30%: {}", index * 10 < zip * 13 && zip * 10 < index * 13);
}
```

```text
the difference is under 30%: false
```

Здесь разницы нет: компилятор сам вынес проверку из цикла. Итераторы всё равно лучше — они понятнее и не зависят от его догадливости. Если же проверка осталась:

- взять срез нужной длины перед циклом: `let counts = &counts[..prices.len()];`
- `as_chunks`, `windows`, `zip` вместо индексов;
- `get_unchecked` — последним и с доказательством.

## Непредсказуемые ветки

```rust
use std::{hint::black_box, time::{Duration, Instant}};

#[inline(never)]
fn with_if(values: &[u32], total: &mut [u64; 2]) {
    for v in values {
        if *v < 500 { total[0] += black_box(1); } else { total[1] = total[1].wrapping_mul(3) + 1; }
    }
}

fn best(mut work: impl FnMut()) -> Duration {
    (0..20).map(|_| { let t = Instant::now(); work(); t.elapsed() }).min().unwrap()
}

fn main() {
    let mut state = 1_u32;
    let mut values: Vec<u32> = (0..200_000).map(|_| {
        state ^= state << 13; state ^= state >> 17; state ^= state << 5; // a simple random generator
        state % 1000
    }).collect();
    let random = best(|| with_if(black_box(&values), black_box(&mut [0; 2])));
    values.sort();
    let sorted = best(|| with_if(black_box(&values), black_box(&mut [0; 2])));
    println!("sorted data are at least 2 times faster: {}", random > sorted * 2);
}
```

```text
sorted data are at least 2 times faster: true
```

Процессор угадывает исход `if` и работает вперёд. На случайных данных он ошибается в половине случаев и каждый раз выбрасывает 15–20 тактов работы. Цикл тот же, данные те же, порядок другой.

Приёмы: сортировать заранее, считать без ветки (`n += (v < 500) as u64`), разделить данные на две части. Компилятор нередко убирает ветку сам, поэтому опять — измерять.

## Настройки сборки

```toml
[profile.release]
lto = "fat"         # optimise all crates together
codegen-units = 1   # slower build, faster program
panic = "abort"     # smaller code, catch_unwind stops working
```

`-C target-cpu=native` разрешает все команды этой машины. На другой программа может упасть с «illegal instruction».

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| одно измерение | шум больше разницы | много запусков |
| `black_box` на каждом шаге цикла | сам ломает векторизацию | на входе и выходе |
| `#[inline(always)]` везде | код растёт, кэш команд мал | только по измерению |
| `target-cpu=native` для раздачи | падение у других | выбор при запуске |

## Связанные материалы

- [Раскладка данных](../01-memory-layout/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Иерархия памяти](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)
- [SIMD и GPU](../../../computer-architecture/modules/09-simd-and-gpu/overview.ru.md)
- [Производительность Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)

## Источники

- [slice::as_chunks](https://doc.rust-lang.org/std/primitive.slice.html#method.as_chunks)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Compiler Explorer](https://godbolt.org/)
