---
title: "Упражнения: 10 · Производительность утилиты"
lang: ru
track: rust-cli
kind: module
doc: exercises
slug: 10-performance
part: 3
tags: [rust, cli, performance, rayon, profiling]
versions: "Rust 1.101, rayon 1"
status: draft
updated: 2027-01-01
---

# Упражнения: 10 · Производительность утилиты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Квадратичный поиск

**Задача:** посчитайте различные слова двумя способами и сравните время.

<details>
<summary>Подсказка</summary>


`Vec::contains` перебирает всё, `HashSet` — нет.


</details>

<details>
<summary>Решение</summary>


```rust
use std::time::Instant;

fn main() {
    let words: Vec<String> = (0..20_000).map(|i| format!("product{}", i % 7000)).collect();

    let start = Instant::now();
    let mut seen: Vec<&String> = Vec::new();
    for word in &words {
        if !seen.contains(&word) {
            seen.push(word);
        }
    }
    let slow = start.elapsed();

    let start = Instant::now();
    let set: std::collections::HashSet<&String> = words.iter().collect();
    let fast = start.elapsed();

    println!("{} {}", seen.len(), set.len());
    println!("at least 20 times faster: {}", slow > fast * 20);
}
```

```text
7000 7000
at least 20 times faster: true
```

```text
7000 7000
at least 20 times faster: true
```


</details>

## 2. Итоги в потоках

**Задача:** одним проходом rayon посчитайте число и сумму заказов дороже 50.

<details>
<summary>Подсказка</summary>


`reduce` с начальной парой `(0, 0)`.


</details>

<details>
<summary>Решение</summary>


```rust
use rayon::prelude::*;

fn main() {
    let lines: Vec<String> = (1..=100_000).map(|i| format!("order {i},{}", i % 100)).collect();
    let (count, sum) = lines
        .par_iter()
        .filter_map(|line| line.split_once(',')?.1.parse::<u64>().ok())
        .filter(|price| *price > 50)
        .map(|price| (1u64, price))
        .reduce(|| (0, 0), |a, b| (a.0 + b.0, a.1 + b.1));
    println!("{count} orders, {sum}");
}
```

```text
49000 orders, 3675000
```

```text
49000 orders, 3675000
```


</details>

## 3. Конвейер блоками

**Задача:** читатель отдаёт числа блоками по 1000, обработчик складывает; в очереди не больше двух блоков.

<details>
<summary>Подсказка</summary>


`sync_channel(2)` и `std::mem::replace` для блока.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{sync::mpsc, thread};

fn main() {
    let (jobs, queue) = mpsc::sync_channel::<Vec<u64>>(2); // at most two blocks wait
    let consumer = thread::spawn(move || queue.iter().map(|block| block.iter().sum::<u64>()).sum::<u64>());

    let mut block = Vec::with_capacity(1000);
    for number in 1..=10_500 {
        block.push(number);
        if block.len() == 1000 {
            jobs.send(std::mem::replace(&mut block, Vec::with_capacity(1000))).unwrap();
        }
    }
    jobs.send(block).unwrap();
    drop(jobs);
    println!("{}", consumer.join().unwrap());
}
```

```text
55130250
```

```text
55130250
```


</details>

## 4. Три самых дорогих

**Задача:** найдите три наибольших числа в потоке, не храня его.

<details>
<summary>Подсказка</summary>


Куча из трёх элементов с наименьшим наверху: `Reverse`.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{
    cmp::Reverse,
    collections::BinaryHeap,
    io::{self, BufRead},
};

fn main() -> io::Result<()> {
    let mut best = BinaryHeap::new();
    for line in io::stdin().lock().lines() {
        let Ok(price) = line?.parse::<u64>() else { continue };
        best.push(Reverse(price));
        if best.len() > 3 {
            best.pop();
        }
    }
    let mut best: Vec<u64> = best.into_iter().map(|Reverse(price)| price).collect();
    best.sort_unstable_by(|a, b| b.cmp(a));
    println!("{best:?}");
    Ok(())
}
```

```text
$ seq 1 1000000 | shuf --random-source=/dev/zero | shop
[1000000, 999999, 999998]
```


</details>
