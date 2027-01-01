---
title: "09 · Lock-free структуры: продвинутая теория"
lang: ru
track: rust-systems
kind: module
doc: advanced
slug: 09-lock-free
part: 3
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# 09 · Lock-free структуры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Эпохи

Читающий отмечается: «я вошёл» (`pin`). Снятый узел не освобождают, а откладывают. Когда все, кто был внутри в момент снятия, вышли, увидеть узел уже некому, и его можно освободить.

```mermaid
flowchart LR
  A["снять узел"] --> B["отложить<br>defer_destroy"]
  B --> C{"все, кто был внутри,<br>вышли?"}
  C -->|нет| C
  C -->|да| D["освободить"]
```

```rust
use crossbeam_epoch::{self as epoch, Atomic, Guard, Owned};
use std::{mem::ManuallyDrop, sync::atomic::Ordering::{Acquire, Relaxed, Release}, thread};

struct Stack<T> { head: Atomic<Node<T>> }
struct Node<T> { value: ManuallyDrop<T>, next: Atomic<Node<T>> }

impl<T: Send + 'static> Stack<T> {
    fn push(&self, value: T) {
        let guard = epoch::pin();
        let mut node = Owned::new(Node { value: ManuallyDrop::new(value), next: Atomic::null() });
        loop {
            let head = self.head.load(Relaxed, &guard);
            node.next.store(head, Relaxed);
            match self.head.compare_exchange_weak(head, node, Release, Relaxed, &guard) {
                Ok(_) => return,
                Err(failed) => node = failed.new, // the node comes back
            }
        }
    }

    fn pop(&self, guard: &Guard) -> Option<T> { // while the guard lives, nothing we see is freed
        loop {
            let head = self.head.load(Acquire, guard);
            let node = unsafe { head.as_ref() }?; // SAFETY: protected by the guard
            let next = node.next.load(Relaxed, guard);
            if self.head.compare_exchange_weak(head, next, Acquire, Relaxed, guard).is_ok() {
                // SAFETY: we took the node out: nobody else will read the value, and new
                // threads cannot find the node. It is freed when the old ones leave.
                unsafe {
                    guard.defer_destroy(head);
                    return Some(ManuallyDrop::into_inner(std::ptr::read(&node.value)));
                }
            }
        }
    }
}

impl<T> Drop for Stack<T> {
    fn drop(&mut self) {
        // SAFETY: &mut self: there are no other threads.
        unsafe {
            let guard = epoch::unprotected();
            let mut node = self.head.load(Relaxed, guard);
            while let Some(current) = node.as_ref() {
                let next = current.next.load(Relaxed, guard);
                let mut owned = node.into_owned();
                ManuallyDrop::drop(&mut owned.value);
                node = next;
            }
        }
    }
}

fn main() {
    let stack = Stack { head: Atomic::null() };
    let sum: u64 = thread::scope(|s| {
        for part in 0..4_u64 {
            let stack = &stack;
            s.spawn(move || for n in 0..10_000 { stack.push(Box::new(part * 10_000 + n)) });
        }
        let readers: Vec<_> = (0..4).map(|_| s.spawn(|| {
            let (mut sum, mut left) = (0, 10_000);
            while left > 0 {
                if let Some(value) = stack.pop(&epoch::pin()) { sum += *value; left -= 1; }
            }
            sum
        })).collect();
        readers.into_iter().map(|r| r.join().unwrap()).sum()
    });
    println!("nothing lost, nothing twice: {}", sum == (0..40_000).sum());
}
```

```text
nothing lost, nothing twice: true
```

- `Guard` — отметка «я внутри». Все указатели `Shared` живут не дольше него, это проверяет компилятор.
- Значение вынимают сразу, а узел освобождают потом, поэтому `ManuallyDrop`: иначе значение удалили бы дважды.
- Кто держит `Guard` долго, тот копит чужой мусор. Внутри не ждут и не читают с диска.

## Замена целиком

Чаще всего нужно другое: настройки или прайс-лист читают тысячи раз в секунду, а меняют раз в час.

```rust
use crossbeam_epoch::{self as epoch, Atomic, Owned};
use std::{collections::HashMap, sync::atomic::Ordering::{Acquire, AcqRel}, thread};

type Prices = HashMap<&'static str, u32>;

/// Many read, one sometimes replaces everything.
struct Shared(Atomic<Prices>);

impl Shared {
    fn read<R>(&self, look: impl FnOnce(&Prices) -> R) -> R {
        let guard = epoch::pin();
        let prices = self.0.load(Acquire, &guard);
        look(unsafe { prices.deref() }) // SAFETY: never null; lives while the guard lives
    }
    fn replace(&self, new: Prices) {
        let guard = epoch::pin();
        let old = self.0.swap(Owned::new(new), AcqRel, &guard);
        unsafe { guard.defer_destroy(old) }; // SAFETY: nobody can find it any more
    }
}

fn main() {
    let prices = Shared(Atomic::new(HashMap::from([("sencha", 450), ("oolong", 900)])));
    thread::scope(|s| {
        for _ in 0..3 {
            s.spawn(|| for _ in 0..10_000 {
                let (a, b) = prices.read(|p| (p["sencha"], p["oolong"]));
                assert_eq!(a * 2, b, "a half of the old, a half of the new");
            });
        }
        s.spawn(|| for n in 0..1000 { prices.replace(HashMap::from([("sencha", n), ("oolong", n * 2)])) });
    });
    println!("{:?}", prices.read(|p| p["oolong"]));
    drop(unsafe { prices.0.into_owned() }); // SAFETY: the threads are finished
}
```

```text
1998
```

Читающий видит либо всё старое, либо всё новое: проверка `a * 2 == b` ни разу не сработала. Никто никого не ждёт.

Готовый crate — **`arc-swap`**: то же без `unsafe` и со ссылкой `Arc`, которую можно держать долго. Если чтение не самое горячее место, хватит `RwLock<Arc<T>>`: взять замок, клонировать `Arc`, отпустить.

## Сравнение способов освобождения

| Способ | За | Против |
|---|---|---|
| эпохи | быстрые чтения | один застрявший поток задерживает всё |
| hazard pointers | мусор ограничен | каждое чтение дороже |
| счётчик ссылок | просто | счётчик — узкое место |
| не освобождать, брать из пула | нет проблемы памяти | появляется ABA, см. [экспертную теорию](expert.ru.md) |

## Готовое

| Нужно | Crate |
|---|---|
| каналы на много потоков | `std::sync::mpsc`, `crossbeam-channel` |
| очередь с пределом | `crossbeam::queue::ArrayQueue` |
| разбор задач между потоками | `crossbeam-deque` |
| SPSC | `rtrb` |
| общая таблица | `dashmap`, `papaya` |
| замена целиком | `arc-swap` |

`dashmap` — не lock-free: это много `RwLock`, по одному на часть. Часто этого достаточно.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `Guard` жив во время ввода-вывода | память растёт | короткая область |
| круг `compare_exchange` без отступа | при толпе все мешают всем | `crossbeam_utils::Backoff` |
| `len()` у общей очереди для решения | устарело сразу | пробовать и смотреть ответ |
| ждать пустую очередь в круге | ядро занято зря | канал или `park` |

## Связанные материалы

- [Атомики](../06-atomics/overview.ru.md)
- [Производительность](../10-simd-and-performance/overview.ru.md)
- [Многоядерность и модели памяти](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)
- [Синхронизация в ОС](../../../operating-systems/modules/04-synchronization/overview.ru.md)

## Источники

- [crossbeam-epoch](https://docs.rs/crossbeam-epoch/latest/crossbeam_epoch/)
- [arc-swap](https://docs.rs/arc-swap/latest/arc_swap/)
- [Aaron Turon: Lock-freedom without garbage collection](https://aturon.github.io/blog/2015/08/27/epoch/)
