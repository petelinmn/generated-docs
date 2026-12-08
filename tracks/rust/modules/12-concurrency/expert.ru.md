---
title: "12 · Многопоточность: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 12-concurrency
part: 2
tags: [rust, concurrency, threads, synchronization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 12 · Многопоточность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Порядки памяти

| Порядок | Гарантия |
|---|---|
| `Relaxed` | атомарна только сама операция |
| `Release` (запись) | записи до неё видны тому, кто прочитал значение с `Acquire` |
| `Acquire` (чтение) | чтения после него видят опубликованное |
| `AcqRel` | оба свойства для операций чтения-изменения-записи |
| `SeqCst` | дополнительно единый порядок всех `SeqCst`-операций |

Пара `Release`/`Acquire` для публикации данных:

```rust
use std::sync::atomic::{AtomicBool, AtomicU32, Ordering};
use std::thread;

fn main() {
    let data = AtomicU32::new(0);
    let ready = AtomicBool::new(false);
    thread::scope(|s| {
        s.spawn(|| {
            data.store(42, Ordering::Relaxed);
            ready.store(true, Ordering::Release); // publishes everything above
        });
        s.spawn(|| {
            while !ready.load(Ordering::Acquire) {
                std::hint::spin_loop();
            }
            println!("{}", data.load(Ordering::Relaxed));
        });
    });
}
```

```text
42
```

> ⚠️ Проверить: 

## Condvar, Barrier, OnceLock

```rust
use std::sync::{Condvar, Mutex};
use std::thread;

fn main() {
    let state = Mutex::new(None);
    let changed = Condvar::new();
    thread::scope(|s| {
        s.spawn(|| {
            let guard = state.lock().unwrap();
            // Releases the lock while waiting and rechecks after every wake-up.
            let guard = changed.wait_while(guard, |v| v.is_none()).unwrap();
            println!("got {:?}", *guard);
        });
        *state.lock().unwrap() = Some(7);
        changed.notify_one();
    });
}
```

```text
got Some(7)
```

```rust
use std::sync::atomic::{AtomicUsize, Ordering};
use std::sync::{Barrier, OnceLock};
use std::thread;

fn main() {
    let barrier = Barrier::new(3);
    let arrived = AtomicUsize::new(0);
    let leader_saw = OnceLock::new();
    thread::scope(|s| {
        for _ in 0..3 {
            s.spawn(|| {
                arrived.fetch_add(1, Ordering::SeqCst);
                if barrier.wait().is_leader() {
                    leader_saw.set(arrived.load(Ordering::SeqCst)).unwrap();
                }
            });
        }
    });
    println!("{:?}", leader_saw.get());
}
```

```text
Some(3)
```

## Какие типы Send и Sync

| Тип | `Send` | `Sync` |
|---|---|---|
| числа, `String`, `Vec<T>` | да, если `T` | да, если `T` |
| `Rc<T>` | нет | нет |
| `Arc<T>` | если `T: Send + Sync` | если `T: Send + Sync` |
| `Cell<T>`, `RefCell<T>` | если `T: Send` | нет |
| `Mutex<T>` | если `T: Send` | если `T: Send` |
| `RwLock<T>` | если `T: Send` | если `T: Send + Sync` |
| `MutexGuard<T>` | нет | если `T: Sync` |
| сырые указатели | нет | нет |

```rust
use std::sync::Mutex;
use std::thread;

fn main() {
    let lock = Mutex::new(0);
    let guard = lock.lock().unwrap();
    thread::scope(|s| {
        s.spawn(move || println!("{}", *guard));
    });
}
```

```text
error[E0277]: `std::sync::MutexGuard<'_, i32>` cannot be sent between threads safely
   --> main.rs:8:17
    |
  8 |         s.spawn(move || println!("{}", *guard));
    |           ----- -------^^^^^^^^^^^^^^^^^^^^^^^
    |           |     |
    |           |     `std::sync::MutexGuard<'_, i32>` cannot be sent between threads safely
    |           |     within this `{closure@main.rs:8:17: 8:24}`
    |           required by a bound introduced by this call
    |
    = help: within `{closure@main.rs:8:17: 8:24}`, the trait `Send` is not implemented for `std::sync::MutexGuard<'_, i32>`
note: required because `guard` is used within this closure
   --> main.rs:8:41
    |
  8 |         s.spawn(move || println!("{}", *guard));
    |                                         ^^^^^
```

Реализовать `Send` или `Sync` вручную можно только через `unsafe impl`: вы берёте доказательство на себя.

## Подвохи

- Брошенный `JoinHandle` отсоединяет поток; при выходе из `main` процесс завершается вместе с ним.
- Две блокировки в разном порядке в разных потоках — взаимная блокировка.
- Две отдельные операции под блокировкой не атомарны вместе: проверка и действие должны быть под одним охранником.
- Забытый отправитель не даёт приёмнику завершиться.
- `RwLock` не гарантирует очерёдность читателей и писателей.
- `Condvar` может проснуться без уведомления: проверяйте условие в цикле или через `wait_while`.
- Много потоков, ждущих ввода-вывода, дорого обходятся; число потоков для вычислений берут из `available_parallelism`.
- Параллельные итераторы и неблокирующие структуры дают сторонние крейты, например `rayon` и `crossbeam`.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что возвращает `join`?</summary>

`Result` со значением замыкания или паникой.

→ [основы](basics.ru.md#запуск-потока)

</details>

<details><summary>2. Почему `scope` позволяет заимствовать?</summary>

Все потоки завершаются до выхода из него.

→ [основы](basics.ru.md#потоки-в-области-видимости)

</details>

<details><summary>3. Когда заканчивается обход приёмника?</summary>

Когда уничтожены все отправители.

→ [основы](basics.ru.md#каналы)

</details>

<details><summary>4. Как снимается блокировка `Mutex`?</summary>

При уничтожении охранника.

→ [основы](basics.ru.md#mutex)

</details>

<details><summary>5. Что даёт `sync_channel`?</summary>

Ограниченную очередь.

→ [продвинутая](advanced.ru.md#виды-каналов)

</details>

<details><summary>6. Что значит отравленный `Mutex`?</summary>

Держатель запаниковал.

→ [продвинутая](advanced.ru.md#rwlock-и-отравление)

</details>

<details><summary>7. Где живёт охранник из условия `match`?</summary>

До конца `match`.

→ [продвинутая](advanced.ru.md#сколько-живёт-охранник)

</details>

<details><summary>8. Чем `Send` отличается от `Sync`?</summary>

Передача значения против передачи ссылки.

→ [продвинутая](advanced.ru.md#send-и-sync)

</details>

<details><summary>9. Когда достаточно `Relaxed`?</summary>

Для независимого счётчика.

→ [эксперт](expert.ru.md#порядки-памяти)

</details>

<details><summary>10. Зачем `wait_while`?</summary>

Защищает от ложных пробуждений.

→ [эксперт](expert.ru.md#condvar-barrier-oncelock)

</details>

<details><summary>11. Ловит ли компилятор взаимные блокировки?</summary>

Нет.

→ [эксперт](expert.ru.md#какие-типы-send-и-sync)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [10 · Замыкания и итераторы](../../modules/10-closures-and-iterators/overview.ru.md)
- [Многопоточность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [Горутины и каналы в Go](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Конкурентность в Python](../../../python/modules/15-concurrency/overview.ru.md)

## Источники

- [The Book: fearless concurrency](https://doc.rust-lang.org/book/ch16-00-concurrency.html)
- [std::thread](https://doc.rust-lang.org/std/thread/)
- [std::sync](https://doc.rust-lang.org/std/sync/)
- [std::sync::atomic](https://doc.rust-lang.org/std/sync/atomic/)
- [Nomicon: Send and Sync](https://doc.rust-lang.org/nomicon/send-and-sync.html)
- [Edition Guide: if let temporary scope](https://doc.rust-lang.org/edition-guide/rust-2024/temporary-if-let-scope.html)
