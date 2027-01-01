---
title: "Упражнения: 10 · SIMD и производительность"
lang: ru
track: rust-systems
kind: module
doc: exercises
slug: 10-simd-and-performance
part: 3
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# Упражнения: 10 · SIMD и производительность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Самая высокая цена

**Задача:** найдите максимум так, чтобы цикл векторизовался. Сравните с вариантом, который останавливается на особом значении.

<details>
<summary>Подсказка</summary>


Накопитель и `max` без выхода из середины.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{hint::black_box, time::{Duration, Instant}};

/// The biggest price. `max` of u32 is a whole operation of the processor, so the loop is vectorised.
fn biggest(prices: &[u32]) -> Option<u32> {
    let (first, rest) = prices.split_first()?;
    Some(rest.iter().fold(*first, |max, p| max.max(*p)))
}

/// The same with a way out in the middle: no vectorisation.
fn biggest_until(prices: &[u32], stop: u32) -> Option<u32> {
    let mut max = *prices.first()?;
    for p in prices {
        if *p == stop { break; }
        max = max.max(*p);
    }
    Some(max)
}

fn best<T>(work: impl Fn() -> T) -> Duration {
    (0..100).map(|_| { let t = Instant::now(); black_box(work()); t.elapsed() }).min().unwrap()
}

fn main() {
    let prices: Vec<u32> = (1..50_000).collect();
    println!("{:?} {:?} {:?}", biggest(&prices), biggest_until(&prices, 0), biggest(&[]));
    let (a, b) = (best(|| biggest(black_box(&prices))), best(|| biggest_until(black_box(&prices), 0)));
    println!("the exit costs at least 2 times: {}", b > a * 2);
}
```

```text
Some(49999) Some(49999) None
the exit costs at least 2 times: true
```

Если выход нужен, считают блоками по 64: внутри блока без проверок, после блока — есть ли особое значение.


</details>

## 2. Разложить данные

**Задача:** частица игры: положение (3 × `f32`), скорость (3 × `f32`), имя `String`, время создания, цвет. Каждый кадр обновляют положение, раз в секунду печатают имя. Как разложить?

<details>
<summary>Подсказка</summary>


Что читают вместе в горячем цикле?


</details>

<details>
<summary>Решение</summary>

Горячее — положение и скорость: отдельный `Vec<Motion>` по 24 байта или шесть массивов `f32`. Холодное — имя, время, цвет — в другом `Vec` с тем же индексом.

24 байта читаются целиком, поэтому разница между AoS из `Motion` и полным SoA невелика: полный SoA проще векторизовать. Решает измерение.

</details>

## 3. Поверить числу

**Задача:** коллега показывает: «новый вариант быстрее на 40%»: один запуск `cargo run`, 100 элементов, сначала старый, потом новый. Что не так?

<details>
<summary>Подсказка</summary>


Не меньше четырёх замечаний.


</details>

<details>
<summary>Решение</summary>

1. Нет `--release`.
2. Один запуск: разброс неизвестен.
3. 100 элементов помещаются в L1, настоящие данные — нет.
4. Второй вариант получил прогретый кэш и аллокатор.
5. Нет `black_box`: часть работы могла исчезнуть.
6. Не сказано, какую долю всей программы это занимает.

</details>
