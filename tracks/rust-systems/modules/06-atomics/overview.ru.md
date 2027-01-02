---
title: "06 · Атомики"
lang: ru
track: rust-systems
kind: module
doc: overview
slug: 06-atomics
part: 2
levels: [1, 2, 3, 4]
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# 06 · Атомики

🌐 **Русский** · [English](overview.en.md)

> Атомик — число, которое несколько потоков меняют без замка. Сложность не в числе, а в том, что видно вокруг него.

## Коротко

Модуль о неделимых операциях, о том, как одним флагом передать данные другому потоку, и о своём замке и канале.

## Ключевые идеи

- «Прочитать, прибавить, записать» — три действия, между ними вклинятся.
- `fetch_add`, `swap`, `compare_exchange` неделимы.
- `Release` при записи флага и `Acquire` при чтении передают данные.
- `Relaxed` — только про само число.
- Сначала `Mutex`, атомики — когда измерено.

## Минимальный пример

```rust
use std::{
    sync::atomic::{AtomicU64, Ordering::Relaxed},
    thread,
};

fn run(add: fn(&AtomicU64)) -> u64 {
    let sold = AtomicU64::new(0);
    thread::scope(|s| {
        for _ in 0..4 {
            s.spawn(|| for _ in 0..1_000_000 { add(&sold); });
        }
    });
    sold.into_inner()
}

fn main() {
    let separate = run(|n| n.store(n.load(Relaxed) + 1, Relaxed)); // read, then write
    let together = run(|n| { n.fetch_add(1, Relaxed); }); // one indivisible action
    println!("lost some: {}", separate < 4_000_000);
    println!("fetch_add: {together}");
}
```

```text
lost some: true
fetch_add: 4000000
```

## Когда применять и когда нет

| Задача | Чем |
|---|---|
| счётчик, флаг остановки | атомик |
| несколько связанных полей | `Mutex` |
| передать задание | канал |
| заполнить один раз | `OnceLock` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | счётчик, гонка, публикация данных |
| [2. Продвинутая теория](advanced.ru.md) | compare_exchange, свой замок и канал |
| [3. Экспертная теория](expert.ru.md) | порядки, SeqCst, loom, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-systems 06-atomics level 5` |
| 6. Тесты | пока не создан — `/learn rust-systems 06-atomics level 6` |

## Связанные материалы

- [Алиасинг и Miri](../05-aliasing-and-miri/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Многоядерность и модели памяти](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)
- [Атомики в Go](../../../go-concurrency/modules/09-memory-model-and-atomics/overview.ru.md)
- [11 · Потоки и ограничения (Rust Wasm)](../../../rust-wasm/modules/11-threads-and-limits/overview.ru.md)
- [05 · Прерывания (Rust embedded)](../../../rust-embedded/modules/05-interrupts/overview.ru.md)
