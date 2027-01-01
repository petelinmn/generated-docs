---
title: "Упражнения: 06 · Атомики"
lang: ru
track: rust-systems
kind: module
doc: exercises
slug: 06-atomics
part: 2
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# Упражнения: 06 · Атомики

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Свой Arc

**Задача:** напишите `Shared<T>` со счётчиком владельцев. Объясните порядок каждой операции.

<details>
<summary>Подсказка</summary>


Увеличение, уменьшение, последний владелец.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{
    ops::Deref,
    ptr::NonNull,
    sync::atomic::{AtomicUsize, Ordering::{Acquire, Relaxed, Release}, fence},
    thread,
};

struct Inner<T> { owners: AtomicUsize, value: T }
struct Shared<T>(NonNull<Inner<T>>);

// SAFETY: like Arc: the value is seen from several threads and dropped in any of them.
unsafe impl<T: Send + Sync> Send for Shared<T> {}
unsafe impl<T: Send + Sync> Sync for Shared<T> {}

impl<T> Shared<T> {
    fn new(value: T) -> Self {
        Self(Box::into_non_null(Box::new(Inner { owners: AtomicUsize::new(1), value })))
    }
}
impl<T> Deref for Shared<T> {
    type Target = T;
    fn deref(&self) -> &T {
        unsafe { &self.0.as_ref().value } // SAFETY: alive while there is an owner
    }
}
impl<T> Clone for Shared<T> {
    fn clone(&self) -> Self {
        // Relaxed: we already own one, so the value cannot disappear.
        let before = unsafe { self.0.as_ref() }.owners.fetch_add(1, Relaxed);
        assert!(before < usize::MAX / 2, "too many owners");
        Self(self.0)
    }
}
impl<T> Drop for Shared<T> {
    fn drop(&mut self) {
        // Release: our work with the value is finished before the counter goes down.
        if unsafe { self.0.as_ref() }.owners.fetch_sub(1, Release) == 1 {
            fence(Acquire); // the last one sees the finished work of everyone
            drop(unsafe { Box::from_non_null(self.0) }); // SAFETY: there are no more owners
        }
    }
}

fn main() {
    let prices = Shared::new(vec![450, 900]);
    let other = prices.clone();
    let sum = thread::spawn(move || other.iter().sum::<u32>());
    println!("{} {}", prices.len(), sum.join().unwrap());
}
```

```text
2 1350
```

Проверка на огромное число владельцев нужна: `mem::forget(clone)` в круге переполнил бы счётчик и привёл к раннему освобождению. В `std` при этом процесс останавливается.


</details>

## 2. Остановка рабочих

**Задача:** десять потоков разбирают заказы. По флагу они должны закончить текущий и выйти. Какой порядок у флага, и нужен ли он вообще?

<details>
<summary>Подсказка</summary>


Читает ли поток какие-нибудь данные, увидев флаг?


</details>

<details>
<summary>Решение</summary>

Флаг ничего не открывает: `Relaxed` достаточно, `join` упорядочит остальное. Если же перед флагом главный поток записал причину остановки, а рабочие её читают, нужны `Release` и `Acquire`.

Поток, который ждёт в канале, флага не увидит: закройте канал — получение вернёт ошибку, и флаг не понадобится.

</details>

## 3. Найти ошибку

**Задача:** что не так?

```rust
static READY: AtomicBool = AtomicBool::new(false);
static PRICE: AtomicU64 = AtomicU64::new(0);

fn publish(p: u64) { READY.store(true, Release); PRICE.store(p, Relaxed); }
fn read() -> Option<u64> { READY.load(Acquire).then(|| PRICE.load(Relaxed)) }
```

<details>
<summary>Подсказка</summary>


В каком порядке пишут?


</details>

<details>
<summary>Решение</summary>

Флаг поднят **раньше** цены: читатель увидит `true` и ноль. UB нет, всё атомарно, но логика неверна. Сначала цена, потом флаг.

Проще: `AtomicU64` с нулём в значении «ещё нет» — один атомик и никаких пар.

</details>
