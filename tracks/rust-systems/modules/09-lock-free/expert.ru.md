---
title: "09 · Lock-free структуры: экспертная теория"
lang: ru
track: rust-systems
kind: module
doc: expert
slug: 09-lock-free
part: 3
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# 09 · Lock-free структуры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## ABA

Если узлы не освобождать, а использовать снова, обращения к мёртвой памяти не будет. Зато `compare_exchange` можно обмануть. Пример идёт в одном потоке, чтобы порядок был виден:

```rust
use std::sync::atomic::{AtomicU32, AtomicU64, Ordering::SeqCst};

const END: u32 = u32::MAX;

fn main() {
    // A list of free cells: 0 → 1 → 2. `next[i]` is the cell after the i-th.
    let next = [AtomicU32::new(1), AtomicU32::new(2), AtomicU32::new(END)];
    let head = AtomicU32::new(0);

    // Thread A begins to take a cell and falls asleep before compare_exchange.
    let seen = head.load(SeqCst); // 0
    let after = next[seen as usize].load(SeqCst); // 1

    // Thread B takes cells 0 and 1, then returns 0.
    head.store(2, SeqCst);
    next[0].store(2, SeqCst);
    head.store(0, SeqCst); // now it is 0 → 2, and cell 1 is busy

    // Thread A wakes up: the head is 0 again, as if nothing had happened.
    let ok = head.compare_exchange(seen, after, SeqCst, SeqCst).is_ok();
    println!("exchanged: {ok}, the head is now the busy cell {}", head.load(SeqCst));

    // The cure: a counter of changes next to the number.
    let pack = |index: u32, version: u32| u64::from(version) << 32 | u64::from(index);
    let head = AtomicU64::new(pack(0, 0));
    let seen = head.load(SeqCst);
    head.store(pack(2, 1), SeqCst);
    head.store(pack(0, 2), SeqCst);
    println!("with a version: {}", head.compare_exchange(seen, pack(1, 1), SeqCst, SeqCst).is_ok());
}
```

```text
exchanged: true, the head is now the busy cell 1
with a version: false
```

Поток A проверил «голова всё ещё 0?» — да, 0. Но между проверками список изменился и вернулся к прежнему виду: A → B → A. Сравнение видит число, а не историю.

Лечат **версией** рядом с номером: она только растёт. Номер и версию меняют одной операцией, поэтому ячейки нумеруют `u32`, а пара помещается в `u64`. Для указателей нужна операция на 128 бит.

Эпохам ABA не грозит: адрес не используют снова, пока кто-то внутри.

## Гарантии продвижения

| Название | Что обещано |
|---|---|
| с замком (blocking) | уснул владелец — стоят все |
| obstruction-free | поток закончит, если ему не мешают |
| **lock-free** | кто-то один точно продвигается |
| **wait-free** | каждый закончит за ограниченное число шагов |

Очередь SPSC — wait-free: в ней нет кругов. Стек — lock-free: неудача одного означает успех другого, но невезучий может повторять долго. `fetch_add` на x86 — wait-free.

Lock-free **не значит «быстрее»**. Это значит «нельзя остановить всех, остановив одного». Важно обработчикам звука, прерываниям, разделяемой памяти между процессами.

## Линеаризуемость

Операция **линеаризуема**, если выглядит случившейся мгновенно в какой-то момент между началом и концом. У стека это удачный `compare_exchange`, у SPSC — `store` счётчика. Найти этот миг — первый шаг доказательства. Не нашёлся — структура, скорее всего, неверна.

## Проверка

Ошибку в порядке ловит loom на маленькой модели:

```rust
use loom::{
    cell::UnsafeCell,
    sync::{Arc, atomic::{AtomicBool, Ordering::{Acquire, Relaxed}}},
    thread,
};

struct Mailbox { value: UnsafeCell<u32>, full: AtomicBool }
unsafe impl Sync for Mailbox {}

fn main() {
    loom::model(|| {
        let mailbox = Arc::new(Mailbox { value: UnsafeCell::new(0), full: AtomicBool::new(false) });
        let writer = mailbox.clone();
        thread::spawn(move || {
            writer.value.with_mut(|v| unsafe { *v = 1001 });
            writer.full.store(true, Relaxed); // must be Release
        });
        if mailbox.full.load(Acquire) {
            mailbox.value.with(|v| assert_eq!(unsafe { *v }, 1001));
        }
    });
}
```

```text
thread 'main' (584) panicked at ~/.cargo/registry/loom-0.7.3/src/rt/location.rs:115:9:
Causality violation: Concurrent read and write accesses.

note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

| Средство | Что ловит |
|---|---|
| loom | все порядки на 2–3 потоках и нескольких шагах |
| Miri с `many-seeds` | UB, гонки, освобождённая память |
| ThreadSanitizer | гонки на настоящей нагрузке |
| нагрузочный тест | потери и повторы; отсутствие ошибок ничего не доказывает |

## Подвохи

- **Паника внутри `push`** не должна оставить ячейку полузанятой: сначала пишут, потом объявляют.
- **Индексы переполняются**: размер — степень двойки, иначе `%` собьётся при переходе через `usize::MAX`.
- **Деструктор значения** может снова войти в структуру: вызывать его вне круга.
- **`Arc` — не средство** спасти узел: между чтением указателя и увеличением счётчика его уже освободят.
- **Один поток с `Guard` уснул** — память растёт без предела.

## Вопросы с собеседований

<details>
<summary>Что значит lock-free?</summary>


В любой момент хотя бы один поток продвигается.


</details>

<details>
<summary>Почему SPSC обходится без `compare_exchange`?</summary>


У каждого счётчика один пишущий.


</details>

<details>
<summary>Почему нельзя освободить снятый узел сразу?</summary>


Другой поток мог прочитать указатель раньше.


</details>

<details>
<summary>Как работают эпохи?</summary>


Читающие отмечаются; мусор освобождают, когда вышли все, кто мог его видеть.


</details>

<details>
<summary>Что такое ABA?</summary>


Значение вернулось к прежнему, и сравнение не заметило перемен.


</details>

<details>
<summary>Как от неё защититься?</summary>


Версия рядом, эпохи, hazard pointers.


</details>

<details>
<summary>Что такое ложное разделение?</summary>


Разные данные в одной строке кэша: ядра мешают друг другу.


</details>

<details>
<summary>Чем wait-free строже?</summary>


Ограничено число шагов каждого потока.


</details>

<details>
<summary>Что быстрее: общий атомик или свои счётчики?</summary>


Свои: строка кэша не переезжает.


</details>

<details>
<summary>Что взять для прайс-листа, который редко меняется?</summary>


`arc-swap` или `RwLock<Arc<T>>`.


</details>

## Чек-лист code review

- Показано измерение, что `Mutex` мешает.
- Готовый crate рассмотрен и отвергнут с причиной.
- Для каждой операции назван миг, когда она «случилась».
- Кто и когда освобождает память — написано.
- Есть тесты loom и Miri.
- Счётчики разных потоков в разных строках кэша.

## Связанные материалы

- [Атомики](../06-atomics/overview.ru.md)
- [Производительность](../10-simd-and-performance/overview.ru.md)
- [Многоядерность и модели памяти](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)
- [Синхронизация в ОС](../../../operating-systems/modules/04-synchronization/overview.ru.md)

## Источники

- [Jon Gjengset: Crust of Rust, atomics and memory ordering](https://www.youtube.com/watch?v=rMGWeSjctlY)
- [loom](https://docs.rs/loom/latest/loom/)
- [crossbeam-epoch: Guard](https://docs.rs/crossbeam-epoch/latest/crossbeam_epoch/struct.Guard.html)
