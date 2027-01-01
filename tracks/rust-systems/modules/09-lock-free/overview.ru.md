---
title: "09 · Lock-free структуры"
lang: ru
track: rust-systems
kind: module
doc: overview
slug: 09-lock-free
part: 3
levels: [1, 2, 3, 4]
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# 09 · Lock-free структуры

🌐 **Русский** · [English](overview.en.md)

> Убрать замок легко. Трудно понять, когда можно освободить память, которую кто-то, возможно, ещё читает.

## Коротко

Модуль о структурах, где потоки не ждут друг друга под замком: очередь на двоих, стек, замена данных целиком.

## Ключевые идеи

- **Lock-free** — если один поток уснул, остальные продолжают.
- Очередь «один пишет, один читает» проста и очень быстра.
- В общем случае главная беда — освобождение памяти.
- **Эпохи**: освободить, когда уйдут все, кто мог видеть.
- Быстрее всего — не делить данные вовсе.

## Минимальный пример

Очередь между двумя потоками:

```rust
use std::{
    cell::UnsafeCell,
    hint,
    mem::MaybeUninit,
    sync::{Arc, atomic::{AtomicUsize, Ordering::{Acquire, Relaxed, Release}}},
    thread,
};

/// A queue for one writer and one reader.
struct Ring<T, const N: usize> {
    cells: [UnsafeCell<MaybeUninit<T>>; N],
    written: AtomicUsize, // changed only by the writer
    read: AtomicUsize, // changed only by the reader
}

// SAFETY: cells read..written belong to the reader, the others to the writer.
unsafe impl<T: Send, const N: usize> Sync for Ring<T, N> {}

struct Writer<T, const N: usize>(Arc<Ring<T, N>>);
struct Reader<T, const N: usize>(Arc<Ring<T, N>>);

fn ring<T, const N: usize>() -> (Writer<T, N>, Reader<T, N>) {
    let ring = Arc::new(Ring {
        cells: [const { UnsafeCell::new(MaybeUninit::uninit()) }; N],
        written: AtomicUsize::new(0),
        read: AtomicUsize::new(0),
    });
    (Writer(ring.clone()), Reader(ring))
}

impl<T, const N: usize> Writer<T, N> {
    fn push(&mut self, value: T) -> Result<(), T> { // &mut: two threads cannot write
        let written = self.0.written.load(Relaxed); // our own number
        if written - self.0.read.load(Acquire) == N {
            return Err(value); // full
        }
        // SAFETY: the cell is free: the reader has finished with it.
        unsafe { (*self.0.cells[written % N].get()).write(value) };
        self.0.written.store(written + 1, Release); // give the cell to the reader
        Ok(())
    }
}

impl<T, const N: usize> Reader<T, N> {
    fn pop(&mut self) -> Option<T> {
        let read = self.0.read.load(Relaxed);
        if read == self.0.written.load(Acquire) {
            return None; // empty
        }
        // SAFETY: the writer filled the cell and does not touch it until `read` grows.
        let value = unsafe { (*self.0.cells[read % N].get()).assume_init_read() };
        self.0.read.store(read + 1, Release); // give the cell back
        Some(value)
    }
}

impl<T, const N: usize> Drop for Ring<T, N> {
    fn drop(&mut self) {
        for i in *self.read.get_mut()..*self.written.get_mut() {
            unsafe { self.cells[i % N].get_mut().assume_init_drop() } // SAFETY: written, not read
        }
    }
}

fn main() {
    let (mut writer, mut reader) = ring::<String, 4>();
    thread::spawn(move || {
        for number in 1001..=1020 {
            let mut order = format!("order {number}");
            while let Err(back) = writer.push(order) {
                order = back;
                hint::spin_loop();
            }
        }
    });
    let mut got = Vec::new();
    while got.len() < 20 {
        match reader.pop() {
            Some(order) => got.push(order),
            None => hint::spin_loop(),
        }
    }
    println!("{} … {}, in order: {}", got[0], got[19], got.is_sorted());
}
```

```text
order 1001 … order 1020, in order: true
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| обычная программа | `Mutex`, каналы |
| обработчик, которому нельзя ждать | очередь на двоих |
| читают постоянно, меняют редко | `arc-swap` |
| очередь многих потоков | `crossbeam` |
| своя структура | только с loom, Miri и измерением |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | очередь для двух потоков, стек, зачем и когда |
| [2. Продвинутая теория](advanced.ru.md) | освобождение памяти: эпохи, замена целиком |
| [3. Экспертная теория](expert.ru.md) | проблема ABA, гарантии прогресса, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-systems 09-lock-free level 5` |
| 6. Тесты | пока не создан — `/learn rust-systems 09-lock-free level 6` |

## Связанные материалы

- [Атомики](../06-atomics/overview.ru.md)
- [Производительность](../10-simd-and-performance/overview.ru.md)
- [Многоядерность и модели памяти](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)
- [Синхронизация в ОС](../../../operating-systems/modules/04-synchronization/overview.ru.md)
