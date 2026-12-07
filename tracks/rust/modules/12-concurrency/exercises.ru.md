---
title: "Упражнения: 12 · Многопоточность"
lang: ru
track: rust
kind: module
doc: exercises
slug: 12-concurrency
part: 2
tags: [rust, concurrency, threads, synchronization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Упражнения: 12 · Многопоточность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Параллельная сумма

**Задача:** разделите срез на части и сложите их в потоках `scope`.

**Ожидаемый результат:** `5050`.

<details><summary>Подсказка</summary>

`chunks` и `map` в вектор дескрипторов.

</details>

<details><summary>Решение</summary>

```rust
use std::thread;

fn parallel_sum(data: &[u64], parts: usize) -> u64 {
    let size = data.len().div_ceil(parts).max(1);
    thread::scope(|s| {
        let handles: Vec<_> = data
            .chunks(size)
            .map(|chunk| s.spawn(move || chunk.iter().sum::<u64>()))
            .collect();
        handles.into_iter().map(|h| h.join().unwrap()).sum()
    })
}

fn main() {
    let data: Vec<u64> = (1..=100).collect();
    println!("{}", parallel_sum(&data, 4));
}
```

```text
5050
```

</details>

## 2. Конвейер

**Задача:** один поток производит числа, второй возводит в квадрат, главный суммирует.

**Ожидаемый результат:** `55`.

<details><summary>Подсказка</summary>

Два канала; отправители уничтожаются вместе с потоками.

</details>

<details><summary>Решение</summary>

```rust
use std::sync::mpsc;
use std::thread;

fn main() {
    let (numbers_tx, numbers_rx) = mpsc::channel();
    let (squares_tx, squares_rx) = mpsc::channel();

    thread::spawn(move || {
        for n in 1..=5 {
            numbers_tx.send(n).unwrap();
        }
    });
    thread::spawn(move || {
        for n in numbers_rx {
            squares_tx.send(n * n).unwrap();
        }
    });

    println!("{}", squares_rx.iter().sum::<i32>());
}
```

```text
55
```

</details>

## 3. Перевод между счетами

**Задача:** переводите деньги между двумя `Mutex` так, чтобы встречные переводы не блокировали друг друга.

**Ожидаемый результат:** `100 100`.

<details><summary>Подсказка</summary>

Всегда блокируйте счёт с меньшим номером первым.

</details>

<details><summary>Решение</summary>

```rust
use std::sync::Mutex;
use std::thread;

struct Account {
    id: u32,
    balance: Mutex<i64>,
}

fn transfer(from: &Account, to: &Account, amount: i64) {
    // One global order of locking rules out a cycle.
    let (first, second) = if from.id < to.id {
        (from, to)
    } else {
        (to, from)
    };
    let mut a = first.balance.lock().unwrap();
    let mut b = second.balance.lock().unwrap();
    let (source, target) = if from.id == first.id {
        (&mut a, &mut b)
    } else {
        (&mut b, &mut a)
    };
    **source -= amount;
    **target += amount;
}

fn main() {
    let a = Account {
        id: 1,
        balance: Mutex::new(100),
    };
    let b = Account {
        id: 2,
        balance: Mutex::new(100),
    };
    thread::scope(|s| {
        s.spawn(|| (0..1000).for_each(|_| transfer(&a, &b, 1)));
        s.spawn(|| (0..1000).for_each(|_| transfer(&b, &a, 1)));
    });
    println!(
        "{} {}",
        a.balance.lock().unwrap(),
        b.balance.lock().unwrap()
    );
}
```

```text
100 100
```

</details>
