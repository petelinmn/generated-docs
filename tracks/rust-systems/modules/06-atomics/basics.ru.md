---
title: "06 · Атомики: базовая теория"
lang: ru
track: rust-systems
kind: module
doc: basics
slug: 06-atomics
part: 2
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# 06 · Атомики: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [потоки в Rust](../../../rust/modules/12-concurrency/overview.ru.md), [алиасинг](../05-aliasing-and-miri/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Хранилище считает проданные пачки в четырёх потоках. Каждый добавил миллион, а в сумме вышло меньше четырёх. К концу модуля читатель умеет:

- объяснить, куда делись продажи;
- выбрать неделимую операцию;
- передать данные другому потоку через флаг.

## Модель: доска на складе

На доске мелом написан остаток. Кладовщик смотрит «10», идёт к столу, считает «9», возвращается и пишет. За это время второй сделал то же самое. Продано две пачки, на доске 9. **Неделимая операция** — держать мел, пока не написал.

Второе: доска висит в коридоре, а товар лежит в комнате. Надпись «готово» должна появиться **после** того, как товар положен. Сами кладовщики это соблюдают, но процессор и компилятор переставляют действия, если их не попросить.

## Потерянные обновления

Пример — в [обзоре](overview.ru.md). В первом случае `load` и `store` неделимы каждый, но вместе — нет. `fetch_add` делает всё разом.

| Операция | Что делает |
|---|---|
| `load`, `store` | прочитать, записать |
| `fetch_add`, `fetch_sub`, `fetch_max`, `fetch_or` | изменить и вернуть прежнее |
| `swap` | положить новое, забрать старое |
| `compare_exchange(a, b)` | если там `a`, записать `b` |

Атомики есть для `bool`, целых и указателей.

## Передать данные

Один поток кладёт цену и поднимает флаг, другой ждёт флаг и читает цену:

```rust
use std::{
    cell::UnsafeCell,
    hint,
    sync::atomic::{AtomicBool, Ordering::{Acquire, Release}},
    thread,
};

struct Slot {
    price: UnsafeCell<u64>,
    ready: AtomicBool,
}

// SAFETY: `price` is written before `ready` becomes true and only read after that.
unsafe impl Sync for Slot {}

static SLOT: Slot = Slot { price: UnsafeCell::new(0), ready: AtomicBool::new(false) };

fn main() {
    thread::spawn(|| {
        unsafe { *SLOT.price.get() = 450 }; // 1. the data
        SLOT.ready.store(true, Release); // 2. the flag: everything above is visible…
    });
    while !SLOT.ready.load(Acquire) { // 3. …to the one who saw the flag
        hint::spin_loop();
    }
    println!("{}", unsafe { *SLOT.price.get() });
}
```

```text
450
```

- **`Release`** («отпустить») на записи: всё, что я сделал **до** неё, должно быть видно.
- **`Acquire`** («принять») на чтении: увидел флаг — вижу и всё, что было до него.

```mermaid
sequenceDiagram
  participant A as поток A
  participant F as флаг
  participant B as поток B
  A->>A: price = 450
  A->>F: store(true, Release)
  F->>B: load(Acquire) → true
  B->>B: читает 450
```

Эту связь называют **«произошло раньше»** (happens-before). Она возникает, только если читающий действительно увидел записанное.

## Что будет без неё

```rust
use std::{
    cell::UnsafeCell,
    hint,
    sync::atomic::{AtomicBool, Ordering::Relaxed},
    thread,
};

struct Slot {
    price: UnsafeCell<u64>,
    ready: AtomicBool,
}

unsafe impl Sync for Slot {}

static SLOT: Slot = Slot { price: UnsafeCell::new(0), ready: AtomicBool::new(false) };

fn main() {
    thread::spawn(|| {
        unsafe { *SLOT.price.get() = 450 };
        SLOT.ready.store(true, Relaxed); // says nothing about the data
    });
    while !SLOT.ready.load(Relaxed) {
        hint::spin_loop();
    }
    println!("{}", unsafe { *SLOT.price.get() });
}
```

```text
error: Undefined Behavior: Data race detected between (1) non-atomic write on thread `unnamed-1` and (2) non-atomic read on thread `main` at alloc1
  --> src/main.rs:25:29
   |
25 |     println!("{}", unsafe { *SLOT.price.get() });
   |                             ^^^^^^^^^^^^^^^^^ (2) just happened here
help: and (1) occurred earlier here
  --> src/main.rs:19:18
   |
19 |         unsafe { *SLOT.price.get() = 450 };
   |                  ^^^^^^^^^^^^^^^^^^^^^^^
```

Miri нашёл **гонку данных** (data race): обычная запись и обычное чтение не упорядочены. Это UB. На Intel такой код, скорее всего, сработает, на ARM — рано или поздно напечатает 0.

## Какой порядок брать

| Порядок | Когда |
|---|---|
| `Relaxed` | счётчик, который просто читают в конце |
| `Release` на записи, `Acquire` на чтении | флаг, открывающий данные |
| `AcqRel` | `swap`, `fetch_*`, которые и принимают, и отдают |
| `SeqCst` | нужен единый порядок для нескольких атомиков |

Счётчик из обзора верен с `Relaxed`: его читают после окончания потоков, и это уже упорядочено.

## Когда использовать

| | Атомик | `Mutex` | Канал |
|---|---|---|---|
| защищает | одно число | любые данные | передачу |
| ожидание | нет или вращение | поток спит | поток спит |
| ошибиться | легко | трудно | трудно |

**Не подходит:** два связанных атомика («остаток» и «сумма»): между записями увидят половину. Нужен `Mutex`.

## Попробуйте сами

<details>
<summary>Уберите `hint::spin_loop()`.</summary>


Ответ тот же. Подсказка экономит энергию и уступает соседнему потоку ядра.


</details>

<details>
<summary>Почему в `publish` нельзя обойтись `static mut` и `Relaxed`, «ведь на моём компьютере работает»?</summary>


Компилятор вправе переставить две записи ещё до того, как дело дойдёт до процессора.


</details>

## Ошибки новичка

- ❌ `load` + `store` вместо `fetch_add` → ✅ одна операция.
- ❌ `SeqCst` везде «для надёжности» → ✅ он не чинит логику.
- ❌ Ждать флаг в пустом цикле секунды → ✅ `Condvar`, `park`, канал.
- ❌ `Relaxed` у флага с данными → ✅ `Release` и `Acquire`.

## Итоги

- Неделимость спасает число, порядок — всё остальное.
- `Release` отдаёт, `Acquire` принимает.
- Гонка данных — UB, Miri её видит.

**Дальше:** откуда берётся память, когда её просит `Box`, — [модуль 07](../07-allocators/overview.ru.md).

## Связанные материалы

- [Алиасинг и Miri](../05-aliasing-and-miri/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Многоядерность и модели памяти](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)
- [Атомики в Go](../../../go-concurrency/modules/09-memory-model-and-atomics/overview.ru.md)

## Источники

- [std::sync::atomic](https://doc.rust-lang.org/std/sync/atomic/)
- [Mara Bos: Rust Atomics and Locks](https://marabos.nl/atomics/)
- [Rustonomicon: Atomics](https://doc.rust-lang.org/nomicon/atomics.html)
