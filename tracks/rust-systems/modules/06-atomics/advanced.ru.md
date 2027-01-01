---
title: "06 · Атомики: продвинутая теория"
lang: ru
track: rust-systems
kind: module
doc: advanced
slug: 06-atomics
part: 2
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# 06 · Атомики: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## compare_exchange: своя неделимая операция

Взять пачку, только если она есть. Готовой операции нет, но есть «запиши, если ничего не изменилось»:

```rust
use std::{
    sync::atomic::{AtomicU32, Ordering::Relaxed},
    thread,
};

/// Takes `count` packs if there are enough.
fn reserve(left: &AtomicU32, count: u32) -> bool {
    let mut seen = left.load(Relaxed);
    loop {
        let Some(new) = seen.checked_sub(count) else { return false };
        // "write `new` if there is still `seen`"
        match left.compare_exchange_weak(seen, new, Relaxed, Relaxed) {
            Ok(_) => return true,
            Err(actual) => seen = actual, // someone was faster: count again
        }
    }
}

fn main() {
    let left = AtomicU32::new(10);
    let sold: usize = thread::scope(|s| {
        let buyers: Vec<_> = (0..8).map(|_| s.spawn(|| (0..3).filter(|_| reserve(&left, 1)).count())).collect();
        buyers.into_iter().map(|b| b.join().unwrap()).sum()
    });
    println!("sold {sold}, left {}", left.into_inner());
}
```

```text
sold 10, left 0
```

Круг: прочитать, посчитать новое, попробовать записать. Не вышло — кто-то успел раньше, его значение уже вернулось в `Err`. Слово `weak` разрешает ложный отказ: на ARM это дешевле, а круг всё равно повторит.

## Свой замок

```rust
use std::{
    cell::UnsafeCell,
    hint,
    ops::{Deref, DerefMut},
    sync::atomic::{AtomicBool, Ordering::{Acquire, Relaxed, Release}},
    thread,
};

struct SpinLock<T> {
    locked: AtomicBool,
    value: UnsafeCell<T>,
}

// SAFETY: the lock gives the value to one thread at a time; the value itself moves between threads.
unsafe impl<T: Send> Sync for SpinLock<T> {}

struct Guard<'a, T>(&'a SpinLock<T>);

impl<T> SpinLock<T> {
    const fn new(value: T) -> Self {
        Self { locked: AtomicBool::new(false), value: UnsafeCell::new(value) }
    }
    fn lock(&self) -> Guard<'_, T> {
        while self.locked.swap(true, Acquire) { // see everything done under the lock before us
            while self.locked.load(Relaxed) { // wait by reading: do not disturb the others
                hint::spin_loop();
            }
        }
        Guard(self)
    }
}

impl<T> Deref for Guard<'_, T> {
    type Target = T;
    fn deref(&self) -> &T {
        unsafe { &*self.0.value.get() } // SAFETY: the guard exists, so the lock is ours
    }
}
impl<T> DerefMut for Guard<'_, T> {
    fn deref_mut(&mut self) -> &mut T {
        unsafe { &mut *self.0.value.get() } // SAFETY: the same
    }
}
impl<T> Drop for Guard<'_, T> {
    fn drop(&mut self) {
        self.0.locked.store(false, Release); // show what we did to the next one
    }
}

fn main() {
    let orders = SpinLock::new(Vec::new());
    thread::scope(|s| {
        for shop in 0..3 {
            let orders = &orders;
            s.spawn(move || for n in 0..10 { orders.lock().push(shop * 100 + n) });
        }
    });
    println!("{} orders", orders.lock().len());
}
```

```text
30 orders
```

- Захват — `swap(true, Acquire)`: вернулось `false` — замок был свободен, теперь он наш.
- Освобождение — `store(false, Release)`: следующий увидит всё сделанное.
- Ждут **чтением**: `swap` в круге гоняла бы строку кэша между ядрами.
- Охранник отдаёт `&mut` и открывает замок в `Drop`, даже при панике.

В обычной программе такой замок хуже `std::sync::Mutex`: если владельца усыпила система, остальные жгут процессор впустую. Он нужен там, где спать нельзя: ядро, контроллер.

## Канал на одно значение

```rust
use std::{
    cell::UnsafeCell,
    mem::MaybeUninit,
    sync::{Arc, atomic::{AtomicBool, Ordering::{Acquire, Relaxed, Release}}},
    thread::{self, Thread},
};

struct Shared<T> {
    value: UnsafeCell<MaybeUninit<T>>,
    ready: AtomicBool,
}

// SAFETY: one sender writes before `ready`, one receiver reads after it.
unsafe impl<T: Send> Sync for Shared<T> {}

struct Sender<T> { shared: Arc<Shared<T>>, receiver: Thread }
struct Receiver<T> { shared: Arc<Shared<T>> }

/// A channel for one value. The receiver must stay in the thread that made the channel.
fn oneshot<T>() -> (Sender<T>, Receiver<T>) {
    let shared = Arc::new(Shared { value: UnsafeCell::new(MaybeUninit::uninit()), ready: AtomicBool::new(false) });
    (Sender { shared: shared.clone(), receiver: thread::current() }, Receiver { shared })
}

impl<T> Sender<T> {
    fn send(self, value: T) { // takes self: a second send will not compile
        unsafe { (*self.shared.value.get()).write(value) }; // SAFETY: the only sender, before `ready`
        self.shared.ready.store(true, Release);
        self.receiver.unpark();
    }
}

impl<T> Receiver<T> {
    fn receive(self) -> T {
        while !self.shared.ready.swap(false, Acquire) { // false again: Drop will not touch the value
            thread::park(); // may wake up for no reason, hence the loop
        }
        unsafe { (*self.shared.value.get()).assume_init_read() } // SAFETY: written before `ready`
    }
}

impl<T> Drop for Shared<T> {
    fn drop(&mut self) {
        if self.ready.load(Relaxed) { // sent but not received
            unsafe { self.value.get_mut().assume_init_drop() } // SAFETY: ready means written
        }
    }
}

fn main() {
    let (sender, receiver) = oneshot();
    thread::spawn(move || sender.send(String::from("paid")));
    println!("{}", receiver.receive());

    let (sender, _receiver) = oneshot();
    sender.send(String::from("nobody will read this"));
}
```

```text
paid
```

Ошибки, которые здесь исключены типами и порядком:

| Ошибка | Чем исключена |
|---|---|
| отправить дважды | `send(self)` |
| прочитать до записи | `Acquire` на `ready` |
| прочитать дважды | `receive(self)` |
| не освободить неполученное | `Drop` смотрит на `ready` |
| пропустить пробуждение | `unpark` до `park` запоминается |

Если отправитель исчезнет, не отправив, получатель будет ждать вечно. Настоящий канал сообщает и об этом.

## Чем ждать

| Средство | Когда |
|---|---|
| `spin_loop` | наносекунды |
| `thread::park` / `unpark` | известен поток |
| `Condvar` с `Mutex` | условие на данные |
| crate `atomic-wait` (futex) | свой примитив |

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `if x.load() == 0 { x.store(1) }` | между ними вклинятся | `compare_exchange` |
| `park` без круга | ложное пробуждение | проверять условие снова |
| забыт `unsafe impl Sync` с условием | `T: Send` не проверен | условие на `T` |
| `fetch_sub` ниже нуля | обернётся в огромное число | `compare_exchange` с проверкой |
| атомики рядом | ложное разделение | `CachePadded` |

## Связанные материалы

- [Алиасинг и Miri](../05-aliasing-and-miri/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Многоядерность и модели памяти](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)
- [Атомики в Go](../../../go-concurrency/modules/09-memory-model-and-atomics/overview.ru.md)

## Источники

- [Atomic::compare_exchange_weak](https://doc.rust-lang.org/std/sync/atomic/struct.Atomic.html#method.compare_exchange_weak)
- [Rust Atomics and Locks: Building our own spin lock](https://marabos.nl/atomics/building-spinlock.html)
- [std::thread::park](https://doc.rust-lang.org/std/thread/fn.park.html)
