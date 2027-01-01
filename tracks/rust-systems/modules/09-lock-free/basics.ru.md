---
title: "09 · Lock-free структуры: базовая теория"
lang: ru
track: rust-systems
kind: module
doc: basics
slug: 09-lock-free
part: 3
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# 09 · Lock-free структуры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [атомики](../06-atomics/overview.ru.md), [безопасные обёртки](../03-safe-abstractions/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Хранилище принимает заказы в одном потоке и пишет на диск в другом. Замок работает, но однажды поток уснул прямо под ним, и встали все. К концу модуля читатель умеет:

- устроить очередь без замка для двух потоков;
- увидеть, почему наивный стек падает;
- решить, нужно ли всё это.

## Модель: окно между кухней и залом

Повар ставит тарелки на круговую полку, официант забирает. У каждого свой счётчик: сколько поставил, сколько забрал. Повар не трогает занятые места, официант — пустые. Замок не нужен: место принадлежит ровно одному из двоих.

```mermaid
flowchart LR
  W["пишущий<br>written = 7"] --> C["ячейки 0 1 2 3"]
  C --> R["читающий<br>read = 5"]
```

Занято `written − read`. Равны — пусто, разница равна размеру — полно.

## Очередь на двоих

Код — в [обзоре](overview.ru.md). Её называют **SPSC** (single producer, single consumer).

| Строка | Зачем |
|---|---|
| `written.load(Relaxed)` у пишущего | своё число, меняет только он |
| `read.load(Acquire)` | увидел, что ячейку вернули, — читающий с ней закончил |
| `written.store(…, Release)` | ячейка заполнена, можно брать |
| `push(&mut self)` | вторым пишущим стать нельзя: `Writer` не клонируется |
| `push` возвращает `Err(value)` | очередь полна, решает вызывающий |

Правило «ровно один» держится на типах, а не на обещании в документации.

## Стек многих потоков

Кажется, так же просто: голова — атомарный указатель, меняем её `compare_exchange`.

```rust
use std::{
    ptr,
    sync::atomic::{AtomicPtr, Ordering::{Acquire, Release}},
    thread,
};

struct Node { value: u32, next: *mut Node }

static HEAD: AtomicPtr<Node> = AtomicPtr::new(ptr::null_mut());

fn push(value: u32) {
    let node = Box::into_raw(Box::new(Node { value, next: ptr::null_mut() }));
    let mut head = HEAD.load(Acquire);
    loop {
        unsafe { (*node).next = head };
        match HEAD.compare_exchange_weak(head, node, Release, Acquire) {
            Ok(_) => return,
            Err(actual) => head = actual,
        }
    }
}

fn pop() -> Option<u32> {
    let mut head = HEAD.load(Acquire);
    while !head.is_null() {
        let next = unsafe { (*head).next }; // the node may have been freed already
        match HEAD.compare_exchange_weak(head, next, Acquire, Acquire) {
            Ok(_) => return Some(unsafe { Box::from_raw(head) }.value), // freed at once: WRONG
            Err(actual) => head = actual,
        }
    }
    None
}

fn main() {
    (0..10).for_each(push);
    thread::scope(|s| {
        for _ in 0..3 {
            s.spawn(|| while pop().is_some() {});
        }
    });
}
```

```text
error: Undefined Behavior: Data race detected between (1) non-atomic read on thread `unnamed-2` and (2) retag write of type `Node` on thread `unnamed-1` at alloc1
    --> /rustc/…/library/alloc/src/boxed.rs:1711:9
     |
1711 |         Box(unsafe { BoxRaw::new_unchecked(raw) }, alloc)
     |         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ (2) just happened here
help: and (1) occurred earlier here
    --> src/main.rs:26:29
     |
  26 |         let next = unsafe { (*head).next }; // the node may have been freed already
     |                             ^^^^^^^^^^^^
     = help: retags occur on all (re)borrows and as well as when references are copied or moved
     = help: retags permit optimizations that insert speculative reads or writes
     = help: therefore from the perspective of data races, a retag has the same implications as a read or write
```

Что произошло:

1. Поток A прочитал `head` и собрался прочитать `(*head).next`.
2. Поток B снял этот узел и **освободил** его.
3. Поток A читает освобождённое.

Обычный запуск может работать годами. Miri с 32 порядками потоков нашёл ошибку сразу. Как освобождать правильно — в [продвинутой теории](advanced.ru.md).

## Нужно ли это

```rust
use crossbeam_utils::CachePadded;
use std::{sync::{Mutex, atomic::{AtomicU64, Ordering::Relaxed}}, thread, time::{Duration, Instant}};

const THREADS: usize = 8;
const TIMES: u64 = 2_000_000;

fn run(work: impl Fn(usize) + Sync) -> Duration {
    (0..3).map(|_| {
        let start = Instant::now();
        thread::scope(|s| for t in 0..THREADS { let work = &work; s.spawn(move || for _ in 0..TIMES { work(t) }); });
        start.elapsed()
    }).min().unwrap()
}

fn main() {
    let locked = Mutex::new(0_u64);
    let shared = AtomicU64::new(0);
    let own: [CachePadded<AtomicU64>; THREADS] = Default::default();

    let mutex = run(|_| *locked.lock().unwrap() += 1);
    let atomic = run(|_| { shared.fetch_add(1, Relaxed); });
    let split = run(|t| { own[t].fetch_add(1, Relaxed); });
    println!("one atomic is faster than a mutex: {}", atomic < mutex);
    println!("a counter of its own for each thread is at least 10 times faster than one atomic: {}", split * 10 < atomic);
    println!("the sum is right: {}", own.iter().map(|c| c.load(Relaxed)).sum::<u64>() == 3 * THREADS as u64 * TIMES);
}
```

```text
one atomic is faster than a mutex: true
a counter of its own for each thread is at least 10 times faster than one atomic: true
the sum is right: true
```

- Один атомик быстрее замка.
- Но отдельный счётчик у каждого потока — быстрее на порядок. Потоки перестают гонять одну строку кэша между ядрами.

`CachePadded` кладёт счётчики в разные строки кэша: без него соседи мешали бы друг другу (**ложное разделение**, false sharing).

Отсюда порядок решений: не делить → делить реже → `Mutex` на короткое время → готовая lock-free структура → своя.

## Когда использовать

| | `Mutex` | SPSC | Общая lock-free |
|---|---|---|---|
| простота | высокая | средняя | низкая |
| сон владельца | останавливает всех | не мешает | не мешает |
| много пишущих | да | нет | да |
| память | сразу | заранее выделена | освобождение сложно |

**Не подходит:** «Mutex медленный». Незанятый `Mutex` — два атомарных действия, десятки наносекунд. Медленно — ждать под ним, а это лечат короткой работой внутри.

## Попробуйте сами

<details>
<summary>Поменяйте `Release` у `written` на `Relaxed` и запустите Miri.</summary>


Гонка данных: читающий видит счётчик, но не содержимое ячейки.


</details>

<details>
<summary>Что будет, если `N` очереди — 1?</summary>


Работает: потоки передают по одному, по очереди.


</details>

## Ошибки новичка

- ❌ Освободить узел сразу после снятия → ✅ эпохи или готовый crate.
- ❌ Клонировать пишущего в SPSC → ✅ один владелец.
- ❌ Lock-free «для скорости» без измерения → ✅ часто проигрывает.
- ❌ Счётчики потоков в соседних ячейках → ✅ `CachePadded`.

## Итоги

- SPSC: два счётчика, у каждого один хозяин.
- В общих структурах нельзя освобождать сразу.
- Свои данные у каждого потока лучше любой общей структуры.

**Дальше:** почему строка кэша так важна и как мерить — [модуль 10](../10-simd-and-performance/overview.ru.md).

## Связанные материалы

- [Атомики](../06-atomics/overview.ru.md)
- [Производительность](../10-simd-and-performance/overview.ru.md)
- [Многоядерность и модели памяти](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)
- [Синхронизация в ОС](../../../operating-systems/modules/04-synchronization/overview.ru.md)

## Источники

- [crossbeam](https://docs.rs/crossbeam/latest/crossbeam/)
- [Rust Atomics and Locks](https://marabos.nl/atomics/)
- [CachePadded](https://docs.rs/crossbeam-utils/latest/crossbeam_utils/struct.CachePadded.html)
