---
title: "06 · Атомики: экспертная теория"
lang: ru
track: rust-systems
kind: module
doc: expert
slug: 06-atomics
part: 2
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# 06 · Атомики: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Когда нужен SeqCst

`Release` и `Acquire` связывают запись и чтение **одного** атомика. Но есть задача, где каждый пишет своё и читает чужое: «подниму флаг, посмотрю, поднял ли другой».

```rust
use std::{
    sync::{Barrier, atomic::{AtomicU32, Ordering::{self, Acquire, Release, SeqCst}}},
    thread,
};

/// Two threads: "raise my flag, then look at the flag of the other". Did both see nothing?
fn both_missed(write: Ordering, read: Ordering) -> u32 {
    let (a, b) = (AtomicU32::new(0), AtomicU32::new(0));
    let (ready, mut missed) = (Barrier::new(2), 0);
    for _ in 0..30_000 {
        a.store(0, SeqCst);
        b.store(0, SeqCst);
        let look = |mine: &AtomicU32, other: &AtomicU32| {
            ready.wait();
            mine.store(1, write);
            other.load(read)
        };
        let (x, y) = thread::scope(|s| {
            let first = s.spawn(|| look(&a, &b));
            (look(&b, &a), first.join().unwrap())
        });
        missed += u32::from(x == 0 && y == 0);
    }
    missed
}

fn main() {
    println!("Release + Acquire: it happens: {}", both_missed(Release, Acquire) > 0);
    println!("SeqCst: {}", both_missed(SeqCst, SeqCst));
}
```

```text
Release + Acquire: it happens: true
SeqCst: 0
```

С `Release` и `Acquire` оба иногда видят ноль: процессор отложил запись в буфер и прочитал раньше. Это бывает и на Intel. `SeqCst` требует единого порядка всех таких операций, и хотя бы один увидит другого.

Такая схема стоит в алгоритмах «проверь, не уснул ли получатель», в эпохах из [модуля 09](../09-lock-free/overview.ru.md).

## Что во что превращается

| Операция | x86-64 | ARM64 |
|---|---|---|
| `load(Relaxed)` | `mov` | `ldr` |
| `load(Acquire)` | `mov` | `ldar` / `ldapr` |
| `store(Release)` | `mov` | `stlr` |
| `store(SeqCst)` | `xchg` | `stlr` |
| `fetch_add` | `lock xadd` | `ldadd` |

На x86 `Acquire` и `Release` бесплатны: процессор сам почти не переставляет. Поэтому ошибка в порядке там не видна, но компилятор переставляет на любой платформе.

## Барьеры

`fence(Acquire)` связывает все предыдущие `Relaxed`-чтения с последующим. Пример — счётчик ссылок: каждому хватает `Release` при уменьшении, и только последнему нужен `Acquire`. Полностью — в [упражнении](exercises.ru.md).

## loom: все порядки

Miri пробует случайные порядки, **loom** перебирает все, какие допускает модель:

```rust
use loom::{
    sync::{Arc, atomic::{AtomicU32, Ordering::Relaxed}},
    thread,
};

fn main() {
    loom::model(|| { // runs the body for every possible order of steps
        let left = Arc::new(AtomicU32::new(1));
        let buyers: Vec<_> = (0..2)
            .map(|_| {
                let left = left.clone();
                thread::spawn(move || {
                    let seen = left.load(Relaxed);
                    if seen > 0 {
                        left.store(seen - 1, Relaxed); // someone may have been here in between
                        1
                    } else {
                        0
                    }
                })
            })
            .collect();
        let sold: u32 = buyers.into_iter().map(|b| b.join().unwrap()).sum();
        assert!(sold <= 1, "sold {sold} packs of 1");
    });
}
```

```text
thread 'main' (60491) panicked at src/main.rs:24:9:
sold 2 packs of 1
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

Для проверки тип собирают на атомиках из `loom` вместо `std` (через `cfg(loom)`). Перебор растёт очень быстро: два-три потока, несколько операций, без вращения.

## Справочник порядков

| | Что гарантировано |
|---|---|
| `Relaxed` | неделимость и единый порядок изменений **этого** атомика |
| `Release` / `Acquire` | плюс «произошло раньше» между увиденной записью и чтением |
| `AcqRel` | обе стороны у операции чтения-записи |
| `SeqCst` | плюс единый порядок всех `SeqCst`-операций |

`load` не бывает `Release`, `store` — `Acquire`: будет паника, а чаще ошибка проверки при компиляции.

## Подвохи

- **`Relaxed` — не «старое значение»:** операции чтения-записи всегда видят последнее.
- **Чтение `Acquire` не «ждёт» записи**, оно лишь упорядочивает, если увидело.
- **Смешивать** атомарное и обычное обращение одновременно — гонка, даже если обычное — чтение.
- **`compare_exchange_weak` без круга** иногда откажет без причины.
- **`AtomicU128`** есть не везде; два `AtomicU64` его не заменят.
- **Компилятор не выбрасывает круг ожидания**, но `while !flag {}` с обычной переменной — вправе.

## Вопросы с собеседований

<details>
<summary>Почему `load` и `store` вместо `fetch_add` теряют обновления?</summary>


Между ними другой поток успевает записать.


</details>

<details>
<summary>Что даёт пара `Release`/`Acquire`?</summary>


Увидевший запись видит всё, что было до неё.


</details>

<details>
<summary>Когда достаточно `Relaxed`?</summary>


Когда число ни о каких других данных не сообщает.


</details>

<details>
<summary>Когда нужен `SeqCst`?</summary>


Когда важен единый порядок операций над разными атомиками.


</details>

<details>
<summary>Что такое гонка данных?</summary>


Два неупорядоченных обращения, одно — запись, хотя бы одно не атомарно. UB.


</details>

<details>
<summary>Чем гонка данных отличается от состояния гонки?</summary>


Второе — ошибка логики порядка, возможна и без UB.


</details>

<details>
<summary>Зачем `weak`?</summary>


Разрешает ложный отказ, дешевле на ARM в круге.


</details>

<details>
<summary>Почему вращающийся замок плох в приложении?</summary>


Ждущие тратят процессор, а владелец может спать.


</details>

<details>
<summary>Почему в `Arc` увеличение — `Relaxed`?</summary>


У клонирующего уже есть ссылка: значение живо и видно.


</details>

<details>
<summary>Чем loom отличается от Miri?</summary>


Перебирает порядки полностью, но нужны его типы.


</details>

## Чек-лист code review

- У каждого порядка — пояснение, с какой операцией он в паре.
- Проверка и изменение — одна операция.
- Ожидание не вращается дольше микросекунд.
- `Sync` с условием на `T`.
- Есть проверка в Miri, для своих примитивов — loom.
- `Mutex` не подошёл по измерению, а не по ощущению.

## Связанные материалы

- [Алиасинг и Miri](../05-aliasing-and-miri/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Многоядерность и модели памяти](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)
- [Атомики в Go](../../../go-concurrency/modules/09-memory-model-and-atomics/overview.ru.md)

## Источники

- [Rust Atomics and Locks: Memory ordering](https://marabos.nl/atomics/memory-ordering.html)
- [C++ reference: std::memory_order](https://en.cppreference.com/w/cpp/atomic/memory_order)
- [loom](https://docs.rs/loom/latest/loom/)
